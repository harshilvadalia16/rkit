using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Date, String & Math Manipulation Demo ===\n");

        Console.WriteLine("=== DATE MANIPULATION ===");

        DateTime now = DateTime.Now;
        DateTime specificDate = new DateTime(2025, 12, 25);
        Console.WriteLine($"Current date: {now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"Christmas 2025: {specificDate:yyyy-MM-dd}");

        // Date arithmetic
        DateTime futureDate = now.AddDays(30);
        DateTime pastDate = now.AddMonths(-6);
        Console.WriteLine($"30 days from now: {futureDate:yyyy-MM-dd}");
        Console.WriteLine($"6 months ago: {pastDate:yyyy-MM-dd}");

        // Date comparison
        TimeSpan difference = specificDate - now;
        Console.WriteLine($"Days until Christmas: {difference.Days}");

        // Date formatting
        Console.WriteLine($"Today formatted: {now:dddd, MMMM dd, yyyy}");
        Console.WriteLine($"Time only: {now:HH:mm:ss}");

        Console.WriteLine();

        Console.WriteLine("=== STRING MANIPULATION ===");

        string text = "  Hello World Programming  ";
        Console.WriteLine($"Original: '{text}'");

        // Basic string methods
        Console.WriteLine($"Length: {text.Length}");
        Console.WriteLine($"Uppercase: {text.ToUpper()}");
        Console.WriteLine($"Lowercase: {text.ToLower()}");
        Console.WriteLine($"Trimmed: '{text.Trim()}'");

        // String searching
        Console.WriteLine($"Contains 'World': {text.Contains("World")}");
        Console.WriteLine($"Index of 'World': {text.IndexOf("World")}");
        Console.WriteLine($"Starts with 'Hello': {text.Trim().StartsWith("Hello")}");

        // String manipulation
        string replaced = text.Replace("World", "Universe");
        Console.WriteLine($"Replaced: '{replaced.Trim()}'");

        string[] words = text.Trim().Split(' ');
        Console.WriteLine($"Split into words: [{string.Join(", ", words)}]");

        // String concatenation
        string firstName = "John";
        string lastName = "Doe";
        string fullName = string.Concat(firstName, " ", lastName);
        Console.WriteLine($"Concatenated: {fullName}");

        Console.WriteLine("=== MATH OPERATIONS ===");

        double num1 = 25.7;
        double num2 = 4.3;

        // Basic math operations
        Console.WriteLine($"Numbers: {num1} and {num2}");
        Console.WriteLine($"Addition: {num1 + num2}");
        Console.WriteLine($"Subtraction: {num1 - num2}");
        Console.WriteLine($"Multiplication: {num1 * num2}");
        Console.WriteLine($"Division: {num1 / num2:F2}");

        // Math class methods
        Console.WriteLine($"Power (25.7^2): {Math.Pow(num1, 2):F2}");
        Console.WriteLine($"Square root of 25.7: {Math.Sqrt(num1):F2}");
        Console.WriteLine($"Absolute value of -15: {Math.Abs(-15)}");

        // Rounding methods
        double decimal_num = 15.789;
        Console.WriteLine($"Original: {decimal_num}");
        Console.WriteLine($"Round: {Math.Round(decimal_num)}");
        Console.WriteLine($"Round to 1 decimal: {Math.Round(decimal_num, 1)}");
        Console.WriteLine($"Ceiling: {Math.Ceiling(decimal_num)}");
        Console.WriteLine($"Floor: {Math.Floor(decimal_num)}");

        // Min/Max
        Console.WriteLine($"Min of {num1} and {num2}: {Math.Min(num1, num2)}");
        Console.WriteLine($"Max of {num1} and {num2}: {Math.Max(num1, num2)}");

        // Trigonometry (angles in radians)
        double angle = Math.PI / 4; // 45 degrees
        Console.WriteLine($"Sin(45°): {Math.Sin(angle):F3}");
        Console.WriteLine($"Cos(45°): {Math.Cos(angle):F3}");

        // Random numbers
        Random random = new Random();
        Console.WriteLine($"Random number (1-100): {random.Next(1, 101)}");
        Console.WriteLine($"Random decimal (0-1): {random.NextDouble():F3}");

        
    }
        
}