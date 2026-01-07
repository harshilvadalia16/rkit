namespace HospitalSystem
{
        public class Surgeon : Doctor
    {
        public string Specialization { get; set; }

        public Surgeon(string name, string employeeId, string specialization)
            : base(name, employeeId)
        {
            Specialization = specialization;
        }

        public void PerformSurgery()
        {
            Console.WriteLine($"Surgeon {Name} is preparing for a {Specialization} surgery.");

            // Accessing the 'protected' method from the base 'Doctor' class.
            // This is allowed because Surgeon inherits from Doctor.
            PerformDiagnosis();

            Console.WriteLine("Surgery was successful!");
        }

        public void TryAccessingPrivateMember()
        {
            // The following line would cause a compilation error because _salary is private to Doctor.
            // Console.WriteLine(base._salary); // Error: '_salary' is inaccessible due to its protection level.
        }
    }
}