using System;
using System.Collections.Generic;

namespace FileExtensionInfoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Initialize dictionary with file extensions
            Dictionary<string, string> fileExtensions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { ".mp4", "MP4 video file" },
                { ".mov", "QuickTime movie" },
                { ".avi", "Audio Video Interleave file" },
                { ".mkv", "Matroska video file" },
                { ".webm", "WebM video file" },
                { ".jpg", "JPEG image file" },
                { ".png", "Portable Network Graphics image" },
                { ".gif", "Graphics Interchange Format image" },
                { ".bmp", "Bitmap image file" },
                { ".txt", "Text file" },
                { ".pdf", "Portable Document Format" },
                { ".docx", "Microsoft Word document" },
                { ".xlsx", "Microsoft Excel spreadsheet" },
                { ".pptx", "Microsoft PowerPoint presentation" },
                { ".mp3", "MP3 audio file" },
                { ".wav", "WAV audio file" },
                { ".flac", "FLAC audio file" },
                { ".zip", "Compressed archive file" },
                { ".rar", "RAR archive file" },
                { ".exe", "Executable program file" }
            };

            Console.WriteLine("Welcome to the File Extension Information System!");
            Console.WriteLine("Type a file extension (like .mp4) to get information, or type 'exit' to quit.");

            while (true)
            {
                Console.Write("\nEnter file extension: ");
                string input = Console.ReadLine().Trim();

                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }

                if (fileExtensions.TryGetValue(input, out string description))
                {
                    Console.WriteLine($"Extension {input}: {description}");
                }
                else
                {
                    Console.WriteLine($"Sorry, the extension '{input}' is not in our database.");
                }
            }
        }
    }
}
