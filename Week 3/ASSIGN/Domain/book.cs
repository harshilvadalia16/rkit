namespace ASSIGN.Domain
{
    /// <summary>
    /// It gives a book returned to the library and also contains logic.
    /// </summary>
    public class Book
    {
        public int Id {get; set;}
        public string Title {get; set;}
        public string Author {get; set;}
        public Bookcondition Condition {get; set;}

        public Book(int id, string title, string author, Bookcondition condition)
        {
            Id = id;
            Title = title;
            Author = author;
            Condition = condition;
        }
        public string Summary
        {
            get
            {
                return $"{Title} by {Author}";
            }
        }

        /// <summary>
        /// Calculates the penalty score for a book based on its condition.
        /// </summary>
        public int CalculatePenalty()
        {
            switch (Condition)
            {
                case Bookcondition.Damaged:
                    return 10;
                case Bookcondition.Worn:
                    return 3;
                case Bookcondition.Good:
                    return 0;
                case Bookcondition.New:
                    return -1; 
                default:
                    return 0; 
            }
        }
    }
}