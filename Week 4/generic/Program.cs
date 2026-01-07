using System;

// Generic class with two type parameters
class Pair<T1, T2>
{
    public T1 First { get; set; }
    public T2 Second { get; set; }

    public Pair(T1 first, T2 second)
    {
        First = first;
        Second = second;
    }

    // Method to display values
    public void Display()
    {
        Console.WriteLine($"First: {First}, Second: {Second}");
    }
}

class Program
{
    static void Main()
    {
        // Creating Pair with int and string
        Pair<int, string> pair = new Pair<int, string>(1, "One");
        pair.Display();
    }
}