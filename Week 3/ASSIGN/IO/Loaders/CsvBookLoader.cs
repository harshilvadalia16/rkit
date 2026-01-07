using ASSIGN.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace ASSIGN.IO.Loaders
{
    public class CsvBookLoader : IBookLoader 
    {
        /// <summary>
        /// Loads books from a CSV file 
        /// </summary>
        public List<Book> LoadBooks(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Error: file not found at '{filePath}'.");
            }

            DataTable bookData = ReadCsvToDataTable(filePath);
            List<Book> books = MapDataTableToBooks(bookData);

            return books;
        }

        /// <summary>
        /// Reads the CSV file into a DataTable.
        /// </summary>
        private DataTable ReadCsvToDataTable(string filePath)
        {
            var table = new DataTable();

            using (var reader = new StreamReader(filePath))
            {
                string headerLine = reader.ReadLine();

                foreach (string header in headerLine.Split(','))
                {
                    table.Columns.Add(header);
                }

                while (!reader.EndOfStream)
                {
                    string dataLine = reader.ReadLine();
                    var values = dataLine.Split(',');

                    table.Rows.Add(values);
                }
            }

            return table;
        }

        /// <summary>
        ///Maps the DataTable into a List of Book objects.
        /// </summary>
        private List<Book> MapDataTableToBooks(DataTable table)
        {
            var books = new List<Book>();

            foreach (DataRow row in table.Rows)
            {
                // Initialize a new Book object
                try
                {
                    int id = Convert.ToInt32(row["Id"]);
                    string title = row["Title"].ToString();
                    string author = row["Author"].ToString();

                    // 'true' = ignore case 
                    // 'out condition' = a default val
                    Bookcondition condition;
                    Enum.TryParse(row["Condition"].ToString(), true, out condition);
                    
                    books.Add(new Book(id, title, author, condition));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Skipping bad data row. Error: {ex.Message}");
                }
            }

            return books;
        }
    }
}