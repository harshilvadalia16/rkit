using LibraryCheckIn.Domain;
using LibraryCheckIn.IO;

namespace LibraryCheckIn.Tests
{
    /// <summary>
    /// Unit tests for the LibraryCheckIn system
    /// Note: This is a simple test class. In a real project, you'd use a testing framework like xUnit or NUnit
    /// </summary>
    public static class UnitTests
    {
        public static void RunAllTests()
        {
            Console.WriteLine("Running Unit Tests...");
            Console.WriteLine("====================");

            TestBookCreation();
            TestPenaltyCalculation();
            TestPenaltyClamping();
            TestCsvParsingEdgeCases();
            TestInvalidEnumString();
            TestJsonParsing();
            TestUnifiedFileParser();
            TestConfiguration();

            Console.WriteLine();
            Console.WriteLine("All tests completed!");
        }

        private static void TestBookCreation()
        {
            Console.WriteLine("Testing Book Creation...");
            
            try
            {
                var book = new Book(1, "Test Title", "Test Author", BookCondition.Good);
                Assert(book.Id == 1, "Book ID should be 1");
                Assert(book.Title == "Test Title", "Book title should match");
                Assert(book.Author == "Test Author", "Book author should match");
                Assert(book.Condition == BookCondition.Good, "Book condition should match");
                Console.WriteLine("✓ Book creation test passed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Book creation test failed: {ex.Message}");
            }

            // Test invalid book creation
            try
            {
                var invalidBook = new Book(1, "", "Author", BookCondition.Good);
                Console.WriteLine("✗ Should have thrown exception for empty title");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("✓ Correctly rejected empty title");
            }
        }

        private static void TestPenaltyCalculation()
        {
            Console.WriteLine("Testing Penalty Calculation...");
            
            var newBook = new Book(1, "Title", "Author", BookCondition.New);
            var goodBook = new Book(2, "Title", "Author", BookCondition.Good);
            var wornBook = new Book(3, "Title", "Author", BookCondition.Worn);
            var damagedBook = new Book(4, "Title", "Author", BookCondition.Damaged);

            Assert(newBook.CalculatePenaltyScore() == 0, "New book penalty should be clamped to 0 (from -1)");
            Assert(goodBook.CalculatePenaltyScore() == 0, "Good book penalty should be 0");
            Assert(wornBook.CalculatePenaltyScore() == 3, "Worn book penalty should be 3");
            Assert(damagedBook.CalculatePenaltyScore() == 10, "Damaged book penalty should be 10");

            Console.WriteLine("✓ Penalty calculation tests passed");
        }

        private static void TestPenaltyClamping()
        {
            Console.WriteLine("Testing Penalty Clamping...");
            
            // Test that penalties are properly clamped to [0, 100]
            var newBook = new Book(1, "Title", "Author", BookCondition.New);
            Assert(newBook.CalculatePenaltyScore() >= 0, "Penalty should not be negative");
            Assert(newBook.CalculatePenaltyScore() <= 100, "Penalty should not exceed 100");

            Console.WriteLine("✓ Penalty clamping tests passed");
        }

        private static void TestCsvParsingEdgeCases()
        {
            Console.WriteLine("Testing CSV Parsing Edge Cases...");
            
            // Create a temporary CSV file with missing columns
            string tempFile = Path.GetTempFileName();
            try
            {
                File.WriteAllText(tempFile, "Id,Title,Author\n1,Test Book,Test Author");
                
                try
                {
                    CsvBookParser.ParseCsvFile(tempFile);
                    Console.WriteLine("✗ Should have thrown exception for missing columns");
                }
                catch (InvalidOperationException)
                {
                    Console.WriteLine("✓ Correctly handled missing columns");
                }
            }
            finally
            {
                File.Delete(tempFile);
            }
        }

        private static void TestInvalidEnumString()
        {
            Console.WriteLine("Testing Invalid Enum String...");
            
            string tempFile = Path.GetTempFileName();
            try
            {
                File.WriteAllText(tempFile, "Id,Title,Author,Condition\n1,Test Book,Test Author,InvalidCondition");
                
                try
                {
                    CsvBookParser.ParseCsvFile(tempFile);
                    Console.WriteLine("✗ Should have thrown exception for invalid enum");
                }
                catch (InvalidOperationException ex) when (ex.InnerException is ArgumentException)
                {
                    Console.WriteLine("✓ Correctly handled invalid enum string");
                }
            }
            finally
            {
                File.Delete(tempFile);
            }
        }

        private static void TestJsonParsing()
        {
            Console.WriteLine("Testing JSON Parsing...");
            
            string tempFile = Path.GetTempFileName();
            try
            {
                string jsonContent = """
                {
                  "books": [
                    {
                      "id": 1,
                      "title": "Test Book",
                      "author": "Test Author",
                      "condition": "Good"
                    }
                  ]
                }
                """;
                
                File.WriteAllText(tempFile, jsonContent);
                
                var books = JsonBookParser.ParseJsonFile(tempFile);
                Assert(books.Count == 1, "Should parse one book");
                Assert(books[0].Title == "Test Book", "Title should match");
                Assert(books[0].Condition == BookCondition.Good, "Condition should match");
                
                Console.WriteLine("✓ JSON parsing test passed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ JSON parsing test failed: {ex.Message}");
            }
            finally
            {
                File.Delete(tempFile);
            }
        }

        private static void TestUnifiedFileParser()
        {
            Console.WriteLine("Testing Unified File Parser...");
            
            var parser = new BookFileParser();
            var formats = parser.GetSupportedFormats();
            
            Assert(formats.Contains(".csv"), "Should support CSV format");
            Assert(formats.Contains(".json"), "Should support JSON format");
            
            Console.WriteLine("✓ Unified file parser test passed");
        }

        private static void TestConfiguration()
        {
            Console.WriteLine("Testing Configuration...");
            
            try
            {
                var config = new AppConfiguration();
                Assert(!string.IsNullOrEmpty(config.OutputDirectory), "Output directory should have default value");
                Assert(config.MaxPenaltyScore == 100, "Max penalty should be 100");
                Assert(config.MinPenaltyScore == 0, "Min penalty should be 0");
                
                Console.WriteLine("✓ Configuration test passed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Configuration test failed: {ex.Message}");
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception($"Assertion failed: {message}");
            }
        }
    }
}
