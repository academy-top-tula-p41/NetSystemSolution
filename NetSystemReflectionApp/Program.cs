using NetSystemReflectionApp;
using Spectre.Console;
using System.Reflection;
using System.Reflection.Metadata;

class Company
{
    public bool IsValid(Employee employee)
    {
        Type type = employee.GetType();
        object[] attributes = type.GetCustomAttributes(false);

        foreach(object attribute in attributes)
        {
            if(attribute is AgeValidationAttribute ageAttribute)
            {
                int age = DateTime.Now.Year - employee.BirthDate.Year;
                return age >= ageAttribute.LowBound && age <= ageAttribute.HighBound;
            }
        }
        return true;
    }
}
