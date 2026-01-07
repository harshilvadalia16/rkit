using System;
using System.IO;
using System.Text.Json;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}
class Student
{
    public string Name { get; set; }
    public int RollNo { get; set; }
}


class Program
{
    static void Main()
    {
        Person p = new Person { Name = "Harshil", Age = 22 };

        // Object → JSON (Serialization)
        string jsonString = JsonSerializer.Serialize(p);
        Console.WriteLine(jsonString);

        // JSON → Object (Deserialization)
        Person newP = JsonSerializer.Deserialize<Person>(jsonString);
        Console.WriteLine($"{newP.Name}, {newP.Age}");



        Student s = new Student { Name = "Esha", RollNo = 20 };

        // Serialize object → JSON
        string jsonString1 = JsonSerializer.Serialize(s);

        // Write JSON to file
        File.WriteAllText("student.json", jsonString1);
        Console.WriteLine("JSON data written to file.");

        // Read JSON from file
        string readJson = File.ReadAllText("student.json");

        // Convert JSON → object
        Student readStudent = JsonSerializer.Deserialize<Student>(readJson);
        Console.WriteLine($"Read from file: {readStudent.Name}, {readStudent.RollNo}");
    }
}
