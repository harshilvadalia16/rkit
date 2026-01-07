using ASSIGN.Domain;
using System.Collections.Generic;

namespace ASSIGN.IO.Loaders
{
    /// <summary>
    /// This is our "contract" or "blueprint".
    /// It defines what *any* book loader must be able to do.
    /// In this case, it MUST have a LoadBooks method.
    /// </summary>
    public interface IBookLoader
    {
        List<Book> LoadBooks(string filePath);
    }
}