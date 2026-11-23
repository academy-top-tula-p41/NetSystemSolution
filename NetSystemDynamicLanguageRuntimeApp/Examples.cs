using System;
using System.Collections.Generic;
using System.Text;

namespace NetSystemDynamicLanguageRuntimeApp
{
    public class Examples
    {
        public static void DynamicTypeExample()
        {
            dynamic obj;

            obj = 123;
            obj += 100;
            Console.WriteLine(obj);

            obj = false;
            obj = "Hello";
            obj += "world";
            Console.WriteLine(obj);

            Employee bob = new() { Name = "Bobby" };
            Console.WriteLine(bob.GetSalary(100000, "string").GetType().Name);
            Console.WriteLine(bob.GetSalary(100000, "int").GetType().Name);
            Console.WriteLine(bob.GetSalary(100000, "other").GetType().Name);


        }
    }

    class Employee
    {
        public string Name { get; set; }
        public dynamic GetSalary(dynamic value, string format)
        {
            if (format == "string")
                return $"{value} Rub";
            else if (format == "int")
                return value;
            return (decimal)value;
        }
    }
}
