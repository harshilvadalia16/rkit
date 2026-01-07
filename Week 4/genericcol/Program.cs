using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> fruits = new List<string>() { "Apple", "Banana", "Mango" };
        fruits.Add("Orange");

        Console.WriteLine("List Example:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        Dictionary<int, string> students = new Dictionary<int, string>();
        students.Add(1, "Harshil");
        students.Add(2, "Devisha");
        students.Add(3, "Saksham");

        Console.WriteLine("\nDictionary Example:");
        foreach (var pair in students)
        {
            Console.WriteLine($"ID: {pair.Key}, Name: {pair.Value}");
        }

        Queue<int> numbers = new Queue<int>();
        numbers.Enqueue(10);
        numbers.Enqueue(20);
        numbers.Enqueue(30);

        Console.WriteLine("\nQueue Example:");
        while (numbers.Count > 0)
        {
            Console.WriteLine($"Dequeued: {numbers.Dequeue()}");
        }

        Stack<string> books = new Stack<string>();
        books.Push("C# Basics");
        books.Push("OOP Concepts");
        books.Push("Advanced C#");

        Console.WriteLine("\nStack Example:");
        while (books.Count > 0)
        {
            Console.WriteLine($"Popped: {books.Pop()}");
        }

        HashSet<int> uniqueNumbers = new HashSet<int>() { 1, 2, 3, 3, 4, 5 };
        uniqueNumbers.Add(5); // Duplicate, ignored automatically

        Console.WriteLine("\nHashSet Example (No Duplicates):");
        foreach (int num in uniqueNumbers)
        {
            Console.WriteLine(num);
        }

        SortedList<int, string> employees = new SortedList<int, string>();
        employees.Add(102, "John");
        employees.Add(101, "Alice");
        employees.Add(103, "Bob");

        Console.WriteLine("\nSortedList Example (Sorted by Key):");
        foreach (var emp in employees)
        {
            Console.WriteLine($"ID: {emp.Key}, Name: {emp.Value}");
        }
    }
}


//linkedlist, sortedset, concurrentcollection can also be used similarly