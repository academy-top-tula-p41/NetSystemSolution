using NetSystemReflectionApp;
using System.Reflection;
using Spectre.Console;

Type type = typeof(Employee);

foreach(MethodInfo method in type.GetMethods())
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