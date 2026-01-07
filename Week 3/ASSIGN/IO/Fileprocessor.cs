using ASSIGN.IO.Loaders;
using ASSIGN.Domain;
using System.Collections.Generic;
using System.IO; 
using System;     

namespace ASSIGN.IO
{
    /// <summary>
    /// It decides which loader to use based on the file type.
    /// </summary>
    public class FileProcessor
    {
        public List<Book> LoadBooks(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLower();

            IBookLoader loader;

            if (extension == ".csv")
            {
                loader = new CsvBookLoader();
            }
            else if (extension == ".json")
            {
                loader = new JsonBookLoader(); 
            }
            else
            {
                throw new Exception($"Error: Unknown file type '{extension}'.");
            }
            return loader.LoadBooks(filePath);
        }
    }
}