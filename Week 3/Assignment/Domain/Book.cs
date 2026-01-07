namespace LibraryCheckIn.Domain
{
    /// <summary>
    /// Represents a library book with its properties and condition
    /// </summary>
    public class Book
    {
        // Properties are made public with private setters to allow controlled access
        // This follows encapsulation principles while enabling object initialization
        public int Id { get; private set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public BookCondition Condition { get; private set; }

        /// <summary>
        /// Constructor is public to allow creation from external assemblies (like IO layer)
        /// All parameters are required to ensure valid book objects are created
        /// </summary>
        public Book(int id, string title, string author, BookCondition condition)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be null or empty", nameof(title));
            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("Author cannot be null or empty", nameof(author));

            Id = id;
            Title = title;
            Author = author;
            Condition = condition;
        }

        /// <summary>
        /// Calculates penalty score based on book condition
        /// Method is public to allow external penalty calculations
        /// </summary>
        public int CalculatePenaltyScore()
        {
            int penalty = Condition switch
            {
                BookCondition.New => -1,
                BookCondition.Good => 0,
                BookCondition.Worn => 3,
                BookCondition.Damaged => 10,
                _ => 0
            };

            // Clamp to [0, 100] range
            return Math.Max(0, Math.Min(100, penalty));
        }

        /// <summary>
        /// Returns a formatted summary string for the book
        /// </summary>
        public string GetSummary()
        {
            return $"{Title} by {Author}";
        }

        public override string ToString()
        {
            return $"Book {Id}: {GetSummary()} - {Condition}";
        }
    }
}
