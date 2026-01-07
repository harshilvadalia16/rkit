using System.Text.Json;
using LibraryCheckIn.Domain;

namespace LibraryCheckIn.IO
{
    /// <summary>
    /// Handles JSON file parsing and Book object creation
    /// Stretch goal implementation for multiple input formats
    /// </summary>
    public class JsonBookParser
    {
        /// <summary>
        /// Data structure for JSON deserialization
        /// </summary>
        public class JsonBookData
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Author { get; set; } = string.Empty;
            public string Condition { get; set; } = string.Empty;
        }

        /// <summary>
        /// Root object for JSON file structure
        /// </summary>
        public class JsonBooksContainer
        {
            public List<JsonBookData> Books { get; set; } = new List<JsonBookData>();
        }

        /// <summary>
        /// Parses a JSON file into a collection of Book objects
        /// </summary>
        public static List<Book> ParseJsonFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"JSON file not found: {filePath}");

            string jsonContent;
            using (var reader = new StreamReader(filePath))
            {
                jsonContent = reader.ReadToEnd();
            }

            if (string.IsNullOrWhiteSpace(jsonContent))
                throw new InvalidOperationException("JSON file is empty");

            JsonBooksContainer? container;
            try
            {
                container = JsonSerializer.Deserialize<JsonBooksContainer>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Invalid JSON format: {ex.Message}", ex);
            }

            if (container?.Books == null)
                throw new InvalidOperationException("JSON file must contain a 'Books' array");

            var books = new List<Book>();
            for (int i = 0; i < container.Books.Count; i++)
            {
                try
                {
                    var jsonBook = container.Books[i];
                    var book = ParseJsonBook(jsonBook);
                    books.Add(book);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Error parsing book at index {i}: {ex.Message}", ex);
                }
            }

            return books;
        }

        /// <summary>
        /// Converts a JsonBookData object to a Book object
        /// </summary>
        private static Book ParseJsonBook(JsonBookData jsonBook)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(jsonBook.Title))
                throw new ArgumentException("Book title cannot be null or empty");
            
            if (string.IsNullOrWhiteSpace(jsonBook.Author))
                throw new ArgumentException("Book author cannot be null or empty");

            if (string.IsNullOrWhiteSpace(jsonBook.Condition))
                throw new ArgumentException("Book condition cannot be null or empty");

            // Parse condition
            if (!Enum.TryParse<BookCondition>(jsonBook.Condition, true, out BookCondition condition))
                throw new ArgumentException($"Invalid book condition: {jsonBook.Condition}. Valid values: {string.Join(", ", Enum.GetNames<BookCondition>())}");

            return new Book(jsonBook.Id, jsonBook.Title, jsonBook.Author, condition);
        }
    }
}
