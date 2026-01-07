using System.Data;
using System.Globalization;
using LibraryCheckIn.Domain;

namespace LibraryCheckIn.IO
{
    /// <summary>
    /// Handles CSV file parsing and Book object creation
    /// </summary>
    public class CsvBookParser
    {
        /// <summary>
        /// Parses a CSV file into a collection of Book objects
        /// Method is public and static for easy access from main program
        /// </summary>
        public static List<Book> ParseCsvFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"CSV file not found: {filePath}");

            var books = new List<Book>();
            
            using (var reader = new StreamReader(filePath))
            {
                string? headerLine = reader.ReadLine();
                if (headerLine == null)
                    throw new InvalidOperationException("CSV file is empty");

                // Validate header format
                var expectedHeaders = new[] { "Id", "Title", "Author", "Condition" };
                var actualHeaders = headerLine.Split(',').Select(h => h.Trim()).ToArray();
                
                if (!expectedHeaders.SequenceEqual(actualHeaders))
                    throw new InvalidOperationException($"Invalid CSV header. Expected: {string.Join(",", expectedHeaders)}, Got: {string.Join(",", actualHeaders)}");

                string? line;
                int lineNumber = 2; // Start from line 2 (after header)
                
                while ((line = reader.ReadLine()) != null)
                {
                    try
                    {
                        var book = ParseCsvLine(line);
                        books.Add(book);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException($"Error parsing line {lineNumber}: {ex.Message}", ex);
                    }
                    lineNumber++;
                }
            }

            return books;
        }

        /// <summary>
        /// Parses a single CSV line into a Book object
        /// Private method as it's an internal implementation detail
        /// </summary>
        private static Book ParseCsvLine(string line)
        {
            var parts = line.Split(',').Select(p => p.Trim()).ToArray();
            
            if (parts.Length != 4)
                throw new ArgumentException($"Expected 4 columns, got {parts.Length}");

            // Parse ID
            if (!int.TryParse(parts[0], out int id))
                throw new ArgumentException($"Invalid ID: {parts[0]}");

            // Get title and author
            string title = parts[1];
            string author = parts[2];

            // Parse condition
            if (!Enum.TryParse<BookCondition>(parts[3], true, out BookCondition condition))
                throw new ArgumentException($"Invalid book condition: {parts[3]}. Valid values: {string.Join(", ", Enum.GetNames<BookCondition>())}");

            return new Book(id, title, author, condition);
        }

        /// <summary>
        /// Converts a list of books to a DataTable for processing
        /// </summary>
        public static DataTable ConvertToDataTable(List<Book> books)
        {
            var dataTable = new DataTable();
            dataTable.Columns.Add("Id", typeof(int));
            dataTable.Columns.Add("Title", typeof(string));
            dataTable.Columns.Add("Author", typeof(string));
            dataTable.Columns.Add("Condition", typeof(string));
            dataTable.Columns.Add("PenaltyScore", typeof(int));

            foreach (var book in books)
            {
                dataTable.Rows.Add(book.Id, book.Title, book.Author, book.Condition.ToString(), book.CalculatePenaltyScore());
            }

            return dataTable;
        }
    }
}
