using ASSIGN.Domain;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace ASSIGN.IO.Loaders
{
    public class JsonBookLoader : IBookLoader
    {
        /// <summary>
        /// Loads books from a JSON file.
        /// </summary>
        public List<Book> LoadBooks(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Error: The file was not found at '{filePath}'.");
            }

            string jsonContent = File.ReadAllText(filePath);

            List<Book> books = JsonConvert.DeserializeObject<List<Book>>(jsonContent);

            return books ?? new List<Book>();  //handles null if file is empty
        }
    }
}