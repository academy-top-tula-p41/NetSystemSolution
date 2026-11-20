using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace NetSystemReflectionApp
{
    public static class Examples
    {
        public static void BaseReflectionType()
        {
            Type employeeType = typeof(Employee);
            //Employee bob = new("Bobby", new(2001, 10, 20), 120000M);
            //Type employeeType = bob.GetType();
            //Type employeeType = Type.GetType(nameof(Employee), false, true);

            var employeeTypeTable = new Table().AddColumns("Property", "Value");

            employeeTypeTable.AddRow("Name", $"{employeeType.Name}");
            employeeTypeTable.AddRow("Full Name", $"{employeeType.FullName}");
            employeeTypeTable.AddRow("Namespace", $"{employeeType.Namespace}");
            employeeTypeTable.AddRow("Is Struct", $"{employeeType.IsValueType}");
            employeeTypeTable.AddRow("Is Class", $"{employeeType.IsClass}");
            employeeTypeTable.AddEmptyRow();

            foreach (Type inter in employeeType.GetInterfaces())
                employeeTypeTable.AddRow("Interface", $"{inter.Name}");

            AnsiConsole.Write(employeeTypeTable);


            employeeTypeTable = new Table()
                                .Caption("Members Of Type")
                                .AddColumns("Declare Type", "Member Type", "Name");

            var members = employeeType.GetMembers(
                BindingFlags.DeclaredOnly |
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic);


            foreach (MemberInfo member in members)
                employeeTypeTable.AddRow($"{member.DeclaringType}", $"{member.MemberType}", $"{member.Name}");
            AnsiConsole.Write(employeeTypeTable);
        }

        public static void MethodsInfo()
        {
            Type employeeType = typeof(Employee);

            var employeeTypeTable = new Table()
                                .Title($"Methods Of Type {employeeType.Name}")
                                .AddColumns("Modificator", "Return Type", "Name");

            foreach (MethodInfo method in employeeType.GetMethods())
            {
                string modificator = "";

                if (method.IsPublic)
                    modificator += "public ";
                if (method.IsStatic)
                    modificator += "static ";
                if (method.IsVirtual)
                    modificator += "virtual ";


                employeeTypeTable.AddRow($"{modificator}", $"{method.ReturnType.Name}", $"{method.Name}");
            }

            AnsiConsole.Write(employeeTypeTable);
        }
    }
}
