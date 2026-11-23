using System;
using System.Collections.Generic;
using System.Text;

namespace NetSystemReflectionApp
{
    [AgeValidation(18, 65)]
    public class Employee : IWorker, IMovable
    {
        static int identity = 0;
        decimal salary;
        DateOnly birthDate;
        public string? Name { get; set; }

        public static int Identity
        {
            get => identity;
        }

        public decimal Salary
        {
            get => salary;
            set
            {
                if(value < 0)
                    throw new ArgumentOutOfRangeException("Salary");
                salary = value;
            }
        }

        public DateOnly BirthDate
        {
            get => birthDate;
            set
            {
                if(value > DateOnly.FromDateTime(DateTime.Now) ||
                    (DateOnly.FromDateTime(DateTime.Now).Year - value.Year > 100))
                    throw new ArgumentOutOfRangeException("BirthDate");

            }
        }

        public Employee(string name, DateOnly birthDate, decimal salary)
        {
            Name = name;
            BirthDate = birthDate;
            Salary = salary;
        }

        public Employee() 
            : this("Anonim", DateOnly.FromDateTime(DateTime.Now), 0M) { }

        public Employee(string name)
            : this(name, DateOnly.FromDateTime(DateTime.Now), 0M) { }


        public decimal Prize(in int ratio = 10)
        {
            salary += salary * ratio / 100;
            return salary;
        }

        public void Move()
        {
            Console.WriteLine($"Employee {Name} moving");
        }

        public void Work()
        {
            Console.WriteLine($"Employee {Name} working");
        }

        public void PrintDocument<T>(T number)
        {
            Console.WriteLine($"Document number { number }");
        }

    }

    public interface IWorker
    {
        void Work();
    }

    public interface IMovable
    {
        void Move();
    }
}
