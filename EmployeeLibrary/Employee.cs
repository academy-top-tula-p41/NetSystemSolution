namespace EmployeeLibrary
{
    public class Employee
    {
        public string Name { get; set; } = null!;
        public DateOnly BirthDate { get; set; }
        public decimal Salary { get; set; }

        public Employee(string name, DateOnly birthDate, decimal salary)
        {
            Name = name;
            BirthDate = birthDate;
            Salary = salary;
        }

        public int GetAge()
        {
            return DateTime.Now.Year - BirthDate.Year;
        }

        public decimal Prize(int percent)
        {
            return Salary * percent / 100;
        }
    }
}
