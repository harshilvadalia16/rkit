using System;
using System.Data;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== DataTable Demonstration ===\n");

        // 1. Creating a DataTable
        DataTable studentTable = new DataTable("Students");
        Console.WriteLine("1. Created DataTable: " + studentTable.TableName);

        // 2. Adding Columns
        studentTable.Columns.Add("ID", typeof(int));
        studentTable.Columns.Add("Name", typeof(string));
        studentTable.Columns.Add("Age", typeof(int));
        studentTable.Columns.Add("Grade", typeof(string));
        Console.WriteLine("2. Added columns to DataTable");

        // 3. Adding Rows (Method 1 - using Add with values)
        studentTable.Rows.Add(1, "Alice", 20, "A");
        studentTable.Rows.Add(2, "Bob", 19, "B");
        studentTable.Rows.Add(3, "Charlie", 21, "A");

        // 4. Adding Rows (Method 2 - using NewRow) //a new method to add rows
        DataRow newRow = studentTable.NewRow();
        newRow["ID"] = 4;
        newRow["Name"] = "Diana";
        newRow["Age"] = 18;
        newRow["Grade"] = "SEXY";
        studentTable.Rows.Add(newRow);

        Console.WriteLine("3. Added rows to DataTable\n");

        // 5. Displaying all data
        Console.WriteLine("=== All Students ===");
        DisplayDataTable(studentTable);

        // 6. Accessing specific data
        Console.WriteLine("\n=== Accessing Data ===");
        Console.WriteLine($"First student: {studentTable.Rows[0]["Name"]}");
        Console.WriteLine($"Total students: {studentTable.Rows.Count}");

        // 7. Filtering data
        Console.WriteLine("\n=== Filtering (Grade = 'A') ===");
        DataRow[] gradeAStudents = studentTable.Select("Grade = 'A'");
        foreach (DataRow row in gradeAStudents)
        {
            Console.WriteLine($"{row["Name"]} - Age: {row["Age"]}");
        }

        // 8. Sorting data
        Console.WriteLine("\n=== Sorting by Age ===");
        DataView sortedView = studentTable.DefaultView;
        sortedView.Sort = "Age ASC";
        foreach (DataRowView rowView in sortedView)
        {
            Console.WriteLine($"{rowView["Name"]} - Age: {rowView["Age"]}");
        }
        // make 2 tables  and copy data from one table to another
        // 9. Updating data
        Console.WriteLine("\n=== Updating Data ===");
        studentTable.Rows[0]["Age"] = 22; // Update Alice's age
        Console.WriteLine($"Updated Alice's age to: {studentTable.Rows[0]["Age"]}");

        // 10. Deleting a row
        Console.WriteLine("\n=== Deleting Data ===");
        studentTable.Rows[1].Delete(); // Delete Bob's record
        studentTable.AcceptChanges(); // Commit the delete
        Console.WriteLine("Deleted Bob's record");

        // 11. Final table display
        Console.WriteLine("\n=== Final Table ===");
        DisplayDataTable(studentTable);

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    // Helper method to display DataTable contents
    static void DisplayDataTable(DataTable table)
    {
        // Display column headers
        foreach (DataColumn column in table.Columns)
        {
            Console.Write($"{column.ColumnName}\t");
        }
        Console.WriteLine();
        Console.WriteLine(new string('-', 40));

        // Display rows
        foreach (DataRow row in table.Rows)
        {
            foreach (var item in row.ItemArray)
            {
                Console.Write($"{item}\t");
            }
            Console.WriteLine();
        }
    }
}

//summary comments..