using System.Data;
using LibraryCheckIn.Domain;
using LibraryCheckIn.IO;
using LibraryCheckIn.Tests;

namespace LibraryCheckIn
{
    class Program
    {
        private static AppConfiguration _config = new AppConfiguration();

        static void Main(string[] args)
        {
            Console.WriteLine("Library Check-In System");
            Console.WriteLine("============================");
            Console.WriteLine();

            // Load configuration
            _config = AppConfiguration.LoadConfiguration();
            Console.WriteLine($"Using output directory: {_config.OutputDirectory}");
            Console.WriteLine();

            // Check if running in test mode
            if (args.Length > 0 && args[0].ToLower() == "--test")
            {
                UnitTests.RunAllTests();
                return;
            }

            try
            {
                // Get input file path
                string inputFile = GetInputFilePath(args);
                
                Console.WriteLine($"Processing file: {inputFile}");
                Console.WriteLine();

                // Parse file using unified parser (supports CSV and JSON)
                var fileParser = new BookFileParser();
                Console.WriteLine($"Supported formats: {string.Join(", ", fileParser.GetSupportedFormats())}");
                
                List<Book> books = fileParser.ParseFile(inputFile);
                Console.WriteLine($"Successfully parsed {books.Count} book(s) from file.");

                // Convert to DataTable for processing demonstration
                DataTable booksDataTable = CsvBookParser.ConvertToDataTable(books);
                Console.WriteLine($"Converted to DataTable with {booksDataTable.Rows.Count} rows.");

                // Display processing summary
                DisplayProcessingSummary(books);

                // Generate daily summary report using configured output directory
                ReportGenerator.GenerateDailySummary(books, _config.OutputDirectory);

                Console.WriteLine();
                Console.WriteLine("Processing completed successfully!");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine("Please ensure the input file exists and try again.");
            }
            catch (NotSupportedException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error processing file: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                Console.WriteLine("Please check your input file and try again.");
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// Gets the input file path from command line arguments or prompts user
        /// Private method as it's an internal implementation detail
        /// </summary>
        private static string GetInputFilePath(string[] args)
        {
            if (args.Length > 0)
            {
                return args[0];
            }

            // Try both CSV and JSON formats for today's date
            string dateStr = DateTime.Now.ToString("yyyyMMdd");
            string csvFile = Path.Combine(_config.DefaultInputDirectory, $"returns_{dateStr}.csv");
            string jsonFile = Path.Combine(_config.DefaultInputDirectory, $"returns_{dateStr}.json");

            // Check which file exists
            if (File.Exists(csvFile))
            {
                Console.WriteLine($"Found CSV file: {csvFile}");
                return csvFile;
            }
            else if (File.Exists(jsonFile))
            {
                Console.WriteLine($"Found JSON file: {jsonFile}");
                return jsonFile;
            }
            else
            {
                Console.WriteLine($"No input file specified. Looking for:");
                Console.WriteLine($"  CSV: {csvFile}");
                Console.WriteLine($"  JSON: {jsonFile}");
                Console.WriteLine();
                Console.WriteLine("Usage:");
                Console.WriteLine("  dotnet run <filepath>           - Process specific file");
                Console.WriteLine("  dotnet run --test              - Run unit tests");
                Console.WriteLine();
                
                return csvFile; // Return default even if it doesn't exist for proper error handling
            }
        }

        /// <summary>
        /// Displays a summary of the processing results
        /// Private method for internal use only
        /// </summary>
        private static void DisplayProcessingSummary(List<Book> books)
        {
            Console.WriteLine();
            Console.WriteLine("Processing Summary:");
            Console.WriteLine("------------------");

            // Count by condition
            var conditionCounts = books.GroupBy(b => b.Condition)
                                      .ToDictionary(g => g.Key, g => g.Count());

            foreach (BookCondition condition in Enum.GetValues<BookCondition>())
            {
                int count = conditionCounts.GetValueOrDefault(condition, 0);
                Console.WriteLine($"{condition}: {count} book(s)");
            }

            // Show penalty statistics
            var penalties = books.Select(b => b.CalculatePenaltyScore()).ToList();
            if (penalties.Any())
            {
                Console.WriteLine($"Average penalty score: {penalties.Average():F1}");
                Console.WriteLine($"Total penalty points: {penalties.Sum()}");
                Console.WriteLine($"Penalty range: [{_config.MinPenaltyScore}, {_config.MaxPenaltyScore}]");
            }

            Console.WriteLine();
        }
    }
}
