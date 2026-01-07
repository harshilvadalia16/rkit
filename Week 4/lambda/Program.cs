using System;
using System.Collections.Generic;
using System.Linq;

namespace Lambda_Expressions {
class Program {
    static void Main(string[] args)
    {
        // List to store numbers
        List<int> numbers = new List<int>() {36, 71, 12, 
                             15, 29, 18, 27, 17, 9, 34};

        // foreach loop to display the list
        Console.Write("The list : ");
        foreach(var value in numbers)
        {
            Console.Write("{0} ", value);
        }
        Console.WriteLine();

        // each value in the list
        var square = numbers.Select(x => x * x);

        Console.Write("Squares : ");
        foreach(var value in square)
        {
            Console.Write("{0} ", value);
        }
        Console.WriteLine();

        List<int> divBy3 = numbers.FindAll(x => (x % 3) == 0);

        Console.Write("Numbers Divisible by 3 : ");
        foreach(var value in divBy3)
        {
            Console.Write("{0} ", value);
        }
        Console.WriteLine();
    }
}
}