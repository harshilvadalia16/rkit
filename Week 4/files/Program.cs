using System;
using System.IO;
using System.Collections.Generic;

class FileSystemDemo
{
    static void Main()
    {
        string baseDir = "DemoFolder";
        string filePath = Path.Combine(baseDir, "data.txt");
        string copyPath = Path.Combine(baseDir, "copy_data.txt");
        string movedPath = Path.Combine(baseDir, "moved_data.txt");

        Console.WriteLine("=== FILE SYSTEM OPERATIONS IN C# ===\n");

        // Create directory if it doesn't exist
        if (!Directory.Exists(baseDir))
        {
            Directory.CreateDirectory(baseDir);
            Console.WriteLine($"Created Directory: {baseDir}");
        }

        // Create and write to file
        File.WriteAllText(filePath, "Hello! This is a C# file system demo.\n");
        File.AppendAllText(filePath, "Appending new line to the file.\n");
        Console.WriteLine($"\nCreated and wrote to file: {filePath}");

        // Read file content
        string content = File.ReadAllText(filePath);
        Console.WriteLine("\nFile Content:");
        Console.WriteLine(content);

        // Copy and move files
        File.Copy(filePath, copyPath, true);
        Console.WriteLine($"\nCopied file to: {copyPath}");

        File.Move(copyPath, movedPath, true);
        Console.WriteLine($"Moved file to: {movedPath}");

        // Get file information and properties
        FileInfo info = new FileInfo(filePath);
        Console.WriteLine("\nFile Info:");
        Console.WriteLine($"Name: {info.Name}");
        Console.WriteLine($"Size: {info.Length} bytes");
        Console.WriteLine($"Created: {info.CreationTime}");
        Console.WriteLine($"Full Path: {info.FullName}");

        // List all files in directory
        Console.WriteLine("\nDirectory Info:");
        string[] files = Directory.GetFiles(baseDir);
        foreach (string file in files)
            Console.WriteLine($"Found: {Path.GetFileName(file)}");

        // Demonstrate path utility methods
        Console.WriteLine("\nPath Operations:");
        Console.WriteLine("File Name: " + Path.GetFileName(filePath));
        Console.WriteLine("Extension: " + Path.GetExtension(filePath));
        Console.WriteLine("Directory Name: " + Path.GetDirectoryName(filePath));
        Console.WriteLine("Changed Extension: " + Path.ChangeExtension(filePath, ".log"));

        // Write text file using StreamWriter
        string streamFile = Path.Combine(baseDir, "stream.txt");
        using (StreamWriter sw = new StreamWriter(streamFile))
        {
            sw.WriteLine("Line 1 from StreamWriter");
            sw.WriteLine("Line 2 from StreamWriter");
        }
        Console.WriteLine($"\nWritten text file using StreamWriter: {streamFile}");

        // Read text file using StreamReader
        using (StreamReader sr = new StreamReader(streamFile))
        {
            Console.WriteLine("\nReading file using StreamReader:");
            string line;
            while ((line = sr.ReadLine()) != null)
                Console.WriteLine(line);
        }

        // Write binary data using FileStream
        string binaryPath = Path.Combine(baseDir, "binary.dat");
        using (FileStream fs = new FileStream(binaryPath, FileMode.Create))
        {
            byte[] data = { 65, 66, 67, 68 }; // ABCD
            fs.Position
            fs.Write(data, 0, data.Length);
        }
        Console.WriteLine($"\nWritten binary file: {binaryPath}");

        // Read binary data using FileStream
        using (FileStream fs = new FileStream(binaryPath, FileMode.Open))
        {
            Console.Write("Reading binary file: ");
            int b;
            while ((b = fs.ReadByte()) != -1)
                Console.Write((char)b);
            Console.WriteLine();
        }

        // Write structured binary data using BinaryWriter
        string empFile = Path.Combine(baseDir, "employee.dat");
        using (BinaryWriter bw = new BinaryWriter(File.Open(empFile, FileMode.Create)))
        {
            bw.Write("Harshil");
            bw.Write(22);
            bw.Write(60000.50);
        }

        // Read structured binary data using BinaryReader
        using (BinaryReader br = new BinaryReader(File.Open(empFile, FileMode.Open)))
        {
            Console.WriteLine("\nReading structured binary data:");
            Console.WriteLine($"Name: {br.ReadString()}");
            Console.WriteLine($"Age: {br.ReadInt32()}");
            Console.WriteLine($"Salary: {br.ReadDouble()}");
        }

        // Modify file attributes
        info.Attributes = FileAttributes.ReadOnly;
        Console.WriteLine($"\nFile Attributes: {info.Attributes}");
        info.Attributes = FileAttributes.Normal; // reset

        // Clean up: delete all created files and directory
        File.Delete(binaryPath);
        File.Delete(empFile);
        File.Delete(streamFile);
        File.Delete(filePath);
        File.Delete(movedPath);

        Directory.Delete(baseDir, true);
        Console.WriteLine($"\nDeleted all demo files and directory: {baseDir}");

        Console.WriteLine("\n=== END OF FILE SYSTEM DEMO ===");
    }
}
