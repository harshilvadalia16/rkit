using System;
using System.IO;
using System.Xml.Serialization;

public class Student
{
    public string Name { get; set; }
    public int RollNo { get; set; }
    public string Course { get; set; }
}

class Program
{
    static void Main()
    {
        Student s = new Student { Name = "Esha", RollNo = 5, Course = "Computer Science" };

        XmlSerializer serializer = new XmlSerializer(typeof(Student));

        // Serialize (Object to XML)
        using (FileStream fs = new FileStream("student.xml", FileMode.Create))
        {
            serializer.Serialize(fs, s);
        }

        Console.WriteLine("Serialized to XML (student.xml)");

        // Deserialize (XML to Object)
        using (FileStream fs = new FileStream("student.xml", FileMode.Open))
        {
            Student newStudent = (Student)serializer.Deserialize(fs);
            Console.WriteLine($"Deserialized Object: {newStudent.Name}, {newStudent.RollNo}, {newStudent.Course}");
        }
    }
}
