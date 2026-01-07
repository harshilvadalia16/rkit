using ASSIGN.Domain; 
using ASSIGN.IO;     
using System;               
using System.IO;            
using System.Collections.Generic; 
using System.Linq;

namespace LibraryCheckIn
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Library Check-In Tool started...");

            try
            {
                // Defined the file names and paths here
                
                string dateTag = DateTime.Now.ToString("yyyyMMdd");
                string inputFile = $"/Users/harshilvadalia/Desktop/RKIT/Week 3/ASSIGN/returns_20251112.csv";
                //string inputFile = "/Users/harshilvadalia/Desktop/RKIT/Week 3/ASSIGN/returns_20251112.json";
                string outputDir = "./out";
                string outputFile = Path.Combine(outputDir, $"daily_summary_{dateTag}.txt");

                var processor = new FileProcessor();
                List<Book> books = processor.LoadBooks(inputFile);
                Console.WriteLine($"Successfully loaded {books.Count} books from {inputFile}.");
                Console.WriteLine("Processing returns...");
                
                ///<summary>
                /// Groups the books by their condition and counts them.
                ///</summary>
                var countsByCondition = books
                    .GroupBy(book => book.Condition)
                    .ToDictionary(group => group.Key, group => group.Count());

                int totalReturns = books.Count;

                // Top 5 titles by penalty (desc)
                var penalties = books.Select(book => new
                {
                    Summary = book.Summary, 
                    damagedScore = Math.Clamp(book.CalculatePenalty(), 0, 100)
                })
                .OrderByDescending(item => item.damagedScore)
                .Take(5) 
                .ToList(); 

                // Adding a DateTime stamp for processing time
                string processedTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                Console.WriteLine($"Writing report to {outputFile}...");

                Directory.CreateDirectory(outputDir);

                /// <summary>
                /// Writes the summary report to the output file.
                /// </summary>
                using (var writer = new StreamWriter(outputFile))
                {
                    writer.WriteLine("--- Daily Check-In Summary ---");
                    writer.WriteLine($"Processed at: {processedTime}");
                    writer.WriteLine("---");
                    writer.WriteLine($"Total Books Returned: {totalReturns}");
                    writer.WriteLine();
                    writer.WriteLine("Totals by Condition:");
                    
                    countsByCondition.TryGetValue(Bookcondition.New, out int newCount);
                    writer.WriteLine($"- New:     {newCount}");
                    
                    countsByCondition.TryGetValue(Bookcondition.Good, out int goodCount);
                    writer.WriteLine($"- Good:    {goodCount}");
                    
                    countsByCondition.TryGetValue(Bookcondition.Worn, out int wornCount);
                    writer.WriteLine($"- Worn:    {wornCount}");

                    countsByCondition.TryGetValue(Bookcondition.Damaged, out int damagedCount);
                    writer.WriteLine($"- Damaged: {damagedCount}");
                    
                    writer.WriteLine();
                    writer.WriteLine("Top 5 Books by Penalty Score:");
                    foreach (var item in penalties)
                    {
                        writer.WriteLine($"- {item.Summary} (Score: {item.Score})");
                    }
                }
                
                Console.WriteLine("Report successfully generated!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("--- A FATAL ERROR OCCURRED ---");
                Console.WriteLine(ex.Message); 
            }
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}