namespace HospitalSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("--- Hospital Staff Management ---");
            var generalDoctor = new Doctor("Alice", "DOC123");
            var surgeon = new Surgeon("Bob", "SUR456", "Cardiothoracic");

            // --- Demonstrating access from an unrelated class ---
            var patient = new Patient { Name = "Charlie" };
            patient.SeeDoctor(generalDoctor);
            patient.SeeDoctor(surgeon); // Can interact with a surgeon as a Doctor

            Console.WriteLine("\n--- Doctor and Surgeon Actions ---");

            // Accessing public member of Doctor
            Console.WriteLine($"Doctor's name is {generalDoctor.Name}.");

            // Accessing internal member of Doctor (allowed in the same project)
            Console.WriteLine($"Doctor's employee ID is {generalDoctor.EmployeeId}.");
            generalDoctor.PrintSalaryStatement(); // Public method accesses private field

            Console.WriteLine();

            // The Surgeon can perform their specialized public method
            surgeon.PerformSurgery();

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
}
