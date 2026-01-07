namespace HospitalSystem
{
    public class Patient
    {
        public string Name { get; set; }

        public void SeeDoctor(Doctor doctor)
        {
            Console.WriteLine($"\n--- Patient {Name}'s Interaction ---");

            // 'public' member is accessible.
            Console.WriteLine($"Patient is seeing Dr. {doctor.Name}.");

            // 'internal' member is accessible because Patient and Doctor are in the same project.
            Console.WriteLine($"Patient sees the doctor's ID badge: {doctor.EmployeeId}.");

            // The following lines would cause compilation errors:
            
            // Error: 'PerformDiagnosis' is inaccessible due to its protection level ('protected').
            // A patient cannot ask a doctor to perform their own diagnosis procedure.
            // doctor.PerformDiagnosis(); 

            // Error: '_salary' is inaccessible due to its protection level ('private').
            // A patient certainly cannot see a doctor's salary.
            // decimal salary = doctor._salary; 
        }
    }
}
