using System;
using System.Globalization;
using System.Linq;

public static class StringExtensions
{
    // 1. WordCount — count number of words
    public static int WordCount(this string str)
    {
        return str.Split(new char[] { ' ', '.', '?' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    // 2. ToTitleCase — capitalize first letter of each word
    public static string ToTitleCase(this string str)
    {
        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
        return textInfo.ToTitleCase(str.ToLower());
    }

    // 3. ReverseWords — reverse the order of words
    public static string ReverseWords(this string str)
    {
        return string.Join(" ", str.Split(' ').Reverse());
    }

    // 4. IsPalindrome — check if string reads the same backward
    public static bool IsPalindrome(this string str)
    {
        string cleaned = new string(str.Where(char.IsLetterOrDigit).ToArray()).ToLower();
        return cleaned.SequenceEqual(cleaned.Reverse());
    }
}

class Program
{
    static void Main()
    {
        string sentence = "C# extension methods are powerful";
        string title = "hello world from c#";
        string palindromeWord = "Madam";

        Console.WriteLine("Original Sentence: " + sentence);
        Console.WriteLine("Word Count: " + sentence.WordCount());
        Console.WriteLine("Title Case: " + title.ToTitleCase());
        Console.WriteLine("Reversed Words: " + sentence.ReverseWords());
        Console.WriteLine($"Is \"{palindromeWord}\" a palindrome? " + palindromeWord.IsPalindrome());
    }
}
