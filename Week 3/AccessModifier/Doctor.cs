namespace HospitalSystem
{
    public class Doctor
    {
        public string Name { get; set; }
        private decimal _salary = 100000m;
        protected void PerformDiagnosis()
        {
            Console.WriteLine($"Dr. {Name} is performing a general diagnosis.");
        }
        internal string EmployeeId { get; set; }

        public Doctor(string name, string employeeId)
        {
            Name = name;
            EmployeeId = employeeId;
        }

        // A public method to demonstrate using a private field.
        public void PrintSalaryStatement()
        {
            // We can access the private _salary field here.
            Console.WriteLine($"Salary statement for Dr. {Name}: {_salary:C}");
        }
    }
}
