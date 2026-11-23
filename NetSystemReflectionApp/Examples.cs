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
        public static void MethodsParametersInfo()
        {
            Type type = typeof(Employee);

            foreach (MethodInfo method in type.GetMethods())
            {
                string methodStr = $"[red]{method.ReturnType.Name}[/] [green]{method.Name}[/] (";

                ParameterInfo[] parameters = method.GetParameters();
                string parametersStr = "";
                for (int i = 0; i < parameters.Length; i++)
                {
                    ParameterInfo parameter = parameters[i];


                    string modificator = "";
                    if (parameter.IsIn)
                        modificator += "in";
                    if (parameter.IsOut)
                        modificator += "out";

                    parametersStr = $"[blue]{modificator} {parameter.ParameterType.Name}[/] {parameter.Name}";

                    if (parameter.HasDefaultValue)
                        parametersStr += $" = {parameter.DefaultValue}";

                    if (i < parameters.Length - 1)
                        parametersStr += ", ";
                }
                methodStr += $"{parametersStr})";

                AnsiConsole.MarkupLine(methodStr);
            }

            Employee bob = new("Bobby", new(1998, 10, 23), 120000M);

            var workMethod = bob.GetType()
                                .GetMethod("Work", BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);

            workMethod?.Invoke(bob, null);

            var prizeMethod = bob.GetType()
                                 .GetMethod("Prize", BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);

            decimal salary = (decimal)prizeMethod?.Invoke(bob, new object[] { 20 });
            Console.WriteLine(salary);

            var printDocMethod = bob.GetType()
                                    .GetMethod("PrintDocument", BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);

            var printDocStringMethod = printDocMethod.MakeGenericMethod(typeof(string));
            printDocStringMethod?.Invoke(bob, new object[] { "123456" });

            var printDocIntMethod = printDocMethod.MakeGenericMethod(typeof(int));
            printDocIntMethod?.Invoke(bob, new object[] { 654321 });
        }
        public static void ConstructorsInfo()
        {
            Type type = typeof(Employee);

            foreach (ConstructorInfo ctor in type.GetConstructors(
                BindingFlags.Instance | BindingFlags.Public))
            {
                string modificator = "";
                if (ctor.IsPublic)
                    modificator += "public";
                else if (ctor.IsPrivate)
                    modificator += "private";
                else if (ctor.IsAssembly)
                    modificator += "internal";
                else if (ctor.IsFamily)
                    modificator += "protected";
                else if (ctor.IsFamilyAndAssembly)
                    modificator += "private protected";
                else if (ctor.IsFamilyOrAssembly)
                    modificator += "protected internal";

                string parametersStr = "";
                ParameterInfo[] parameters = ctor.GetParameters();
                for (int i = 0; i < parameters.Length; i++)
                {
                    var param = parameters[i];
                    parametersStr += $"[blue]{param.ParameterType.Name}[/] [darkblue]{param.Name}[/]";
                    if (i < parameters.Length - 1) parametersStr += ", ";
                }

                AnsiConsole.MarkupLine($"[blue]{modificator} [/] [yellow]{type.Name}[/]({parametersStr})");

                object? instance = Activator.CreateInstance(type, new object[] { "Sammy", new DateOnly(1998, 9, 21), 100000M });
                var workMethod = type.GetMethod("Work");

                workMethod?.Invoke(instance, null);
            }
        }
    }
}
