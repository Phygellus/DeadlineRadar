using Tesseract;
using System.Text.RegularExpressions;

namespace DeadlineRadar.Services;

public class OcrService
{
    // Reads bytes from the image and returns the raw text
    public string ExtractText(byte[] imageBytes)
    {
        // Path.Combine ensures it finds the tessdata folder in the output directory
        var tessdataPath = Path.Combine(AppContext.BaseDirectory, "tessdata");
        
        using var engine = new TesseractEngine(tessdataPath, "eng", EngineMode.Default);
        using var img = Pix.LoadFromMemory(imageBytes);
        using var page = engine.Process(img);
        
        return page.GetText();
    }

    // Parses the raw text into a list of Courses using Regex
    public List<Models.Course> ParseSchedule(string rawText)
    {
        var list = new List<Models.Course>();
        if (string.IsNullOrWhiteSpace(rawText)) return list;

        // Look for CIT-style course codes: 
        // Matches 2-4 letters followed by 2-4 numbers (e.g., CSMR321, CSMA77, ES038, S8345, RIZAL101, S349)
        // It ignores spaces and common OCR typos like 'O' instead of '0'
        var codeRegex = new Regex(@"(?<code>[A-Z]{2,5}\s?[0-9O]{2,4})", RegexOptions.IgnoreCase);

        // We only want to look at the top section where the subjects are listed
        var lines = rawText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Take(20);
        
        var foundCodes = new HashSet<string>(); // Prevent duplicates

        foreach (var line in lines)
        {
            // Skip lines that are clearly not subjects
            if (line.Contains("SECTION") || line.Contains("TITLE") || line.Contains("UNITS") || line.Contains("SCHEDULE"))
                continue;

            var matches = codeRegex.Matches(line);
            foreach (Match match in matches)
            {
                var code = match.Groups["code"].Value.Trim().ToUpper();
                
                // Fix common OCR mistakes (O -> 0)
                code = code.Replace("O", "0"); 

                // Ensure it's not a duplicate and is a valid length
                if (!foundCodes.Contains(code) && code.Length >= 4)
                {
                    foundCodes.Add(code);
                    list.Add(new Models.Course
                    {
                        CourseCode = code,
                        CourseName = "Click to edit title", // Default placeholder
                        Room = "TBA",
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }

        return list;
    }
}