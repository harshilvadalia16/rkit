using LibraryCheckIn.Domain;

namespace LibraryCheckIn.IO
{
    /// <summary>
    /// Interface for file parsing strategies
    /// Part of the strategy pattern implementation for multiple file formats
    /// </summary>
    public interface IBookFileParser
    {
        List<Book> ParseFile(string filePath);
        bool CanParse(string filePath);
    }

    /// <summary>
    /// CSV file parsing strategy
    /// </summary>
    public class CsvParsingStrategy : IBookFileParser
    {
        public List<Book> ParseFile(string filePath)
        {
            return CsvBookParser.ParseCsvFile(filePath);
        }

        public bool CanParse(string filePath)
        {
            return filePath.EndsWith(".csv", StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <summary>
    /// JSON file parsing strategy
    /// </summary>
    public class JsonParsingStrategy : IBookFileParser
    {
        public List<Book> ParseFile(string filePath)
        {
            return JsonBookParser.ParseJsonFile(filePath);
        }

        public bool CanParse(string filePath)
        {
            return filePath.EndsWith(".json", StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <summary>
    /// Context class for the strategy pattern
    /// Automatically detects file format and uses appropriate parser
    /// </summary>
    public class BookFileParser
    {
        private readonly List<IBookFileParser> _parsers;

        public BookFileParser()
        {
            _parsers = new List<IBookFileParser>
            {
                new CsvParsingStrategy(),
                new JsonParsingStrategy()
            };
        }

        /// <summary>
        /// Parses a file using the appropriate strategy based on file extension
        /// Public method to provide unified access to different file formats
        /// </summary>
        public List<Book> ParseFile(string filePath)
        {
            var parser = _parsers.FirstOrDefault(p => p.CanParse(filePath));
            
            if (parser == null)
            {
                string supportedFormats = string.Join(", ", _parsers.SelectMany(p => GetSupportedExtensions(p)));
                throw new NotSupportedException($"Unsupported file format. Supported formats: {supportedFormats}");
            }

            return parser.ParseFile(filePath);
        }

        /// <summary>
        /// Gets supported file extensions for display purposes
        /// Private helper method for internal use
        /// </summary>
        private static IEnumerable<string> GetSupportedExtensions(IBookFileParser parser)
        {
            return parser switch
            {
                CsvParsingStrategy => new[] { ".csv" },
                JsonParsingStrategy => new[] { ".json" },
                _ => new[] { "unknown" }
            };
        }

        /// <summary>
        /// Gets all supported file extensions
        /// </summary>
        public List<string> GetSupportedFormats()
        {
            return _parsers.SelectMany(p => GetSupportedExtensions(p)).ToList();
            FileStream fileStream = new FileStream();
            MemoryStream memoryStream = new MemoryStream();
        }
    }
}
