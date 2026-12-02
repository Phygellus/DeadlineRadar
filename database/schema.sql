-- ─── 1. USERS ────────────────────────────────────────────────
create table if not exists users (
  id SERIAL primary key,
  full_name VARCHAR(100) not null,
  email VARCHAR(200) not null unique,
  password_hash VARCHAR(300),
  school VARCHAR(200),
  program VARCHAR(100),
  created_at TIMESTAMPTZ not null default NOW()
);

-- ─── 2. COURSES ──────────────────────────────────────────────
create table if not exists courses (
  id SERIAL primary key,
  course_code VARCHAR(100) not null,
  course_name VARCHAR(200),
  instructor VARCHAR(200),
  room VARCHAR(50),
  schedule_json JSONB,
  user_id INT references users (id) on delete CASCADE,
  created_at TIMESTAMPTZ not null default NOW()
);

create index IF not exists idx_courses_user on courses (user_id);

-- ─── 3. DEADLINE ITEMS ───────────────────────────────────────
create table if not exists deadline_items (
  id SERIAL primary key,
  title VARCHAR(200) not null,
  description TEXT,
  type INT not null, -- 0 Assignment, 1 Quiz, 2 Exam, 3 Project
  due_date TIMESTAMPTZ not null,
  priority INT not null default 3 check (priority between 1 and 5),
  status INT not null default 0, -- 0 NotStarted, 1 InProgress, 2 Completed, 3 Overdue
  course_id INT references courses (id) on delete set null,
  user_id INT references users (id) on delete CASCADE,
  is_reminder_enabled BOOLEAN not null default true,
  last_reminder_sent TIMESTAMPTZ,
  created_at TIMESTAMPTZ not null default NOW(),
  updated_at TIMESTAMPTZ not null default NOW()
);

create index IF not exists idx_deadline_due_date on deadline_items (due_date);

create index IF not exists idx_deadline_priority on deadline_items (priority);

create index IF not exists idx_deadline_status on deadline_items (status);

create index IF not exists idx_deadline_user on deadline_items (user_id);

-- ─── 4. REMINDER LOGS ────────────────────────────────────────
create table if not exists reminder_logs (
  id SERIAL primary key,
  deadline_item_id INT not null references deadline_items (id) on delete CASCADE,
  user_id INT not null references users (id) on delete CASCADE,
  scheduled_for TIMESTAMPTZ not null,
  sent_at TIMESTAMPTZ,
  offset_hours INT not null,
  channel INT not null default 0, -- 0 Browser, 1 Email, 2 SMS, 3 Push
  status INT not null default 0, -- 0 Pending, 1 Sent, 2 Failed, 3 Cancelled
  error_message VARCHAR(500),
  created_at TIMESTAMPTZ not null default NOW()
);

create index IF not exists idx_reminder_pending on reminder_logs (scheduled_for)
where
  status = 0;

create unique INDEX IF not exists uq_reminder_per_offset on reminder_logs (deadline_item_id, offset_hours);

create index IF not exists idx_reminder_user on reminder_logs (user_id);

-- ─── 5. AUTO-UPDATE updated_at ON deadline_items ─────────────
create or replace function update_modified_column () RETURNS TRIGGER as $$
BEGIN
    NEW.updated_at = NOW();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

drop trigger IF exists update_deadline_items_modtime on deadline_items;

create trigger update_deadline_items_modtime BEFORE
update on deadline_items for EACH row
execute FUNCTION update_modified_column ();

GRANT SELECT, INSERT, UPDATE, DELETE ON public.users TO anon, authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.courses TO anon, authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.deadline_items TO anon, authenticated;
GRANT SELECT, INSERT, UPDATE, DELETE ON public.reminder_logs TO anon, authenticated;