using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace NetSystemProcessDomenAssamblyApp
{
    public static class Examples
    {
        public static void CurrentProcessInfo()
        {
            Process currentProcess = Process.GetCurrentProcess();
            Console.WriteLine($"Handle: {currentProcess.Handle}");
            Console.WriteLine($"Id: {currentProcess.Id}");
            Console.WriteLine($"Name: {currentProcess.ProcessName}");
            Console.WriteLine($"Total Memory: {currentProcess.PagedMemorySize64}");
            Console.WriteLine($"Virtual Memory: {currentProcess.VirtualMemorySize64}");
            Console.WriteLine();

            Table currentProcessTable = new Table()
                .AddColumns("Title", "Value")
                .AddRow("Handle", $"{currentProcess.Handle}")
                .AddRow("Id", $"{currentProcess.Id}")
                .AddRow("Name", $"{currentProcess.ProcessName}")
                .AddRow("Total Memory", $"{currentProcess.PagedMemorySize64}")
                .AddRow("Virtual Memory", $"{currentProcess.VirtualMemorySize64}");

            AnsiConsole.Write(currentProcessTable);
        }
        public static void GetAllProcesses()
        {
            var processesTable = new Table()
                .AddColumns("Process Id", "Process Name");

            foreach (var process in Process.GetProcesses())
                processesTable.AddRow($"[green]{process.Id}[/]", $"[red]{process.ProcessName}[/]");

            AnsiConsole.Write(processesTable);
        }
        public static void GetThreadsOfProcess()
        {
            AnsiConsole.MarkupLine($"Threads of [blue]Visual Studio[/]");

            Process visualStudioProcess = Process.GetProcessesByName("devenv")[0];
            ProcessThreadCollection processThreads = visualStudioProcess.Threads;

            var threadsTable = new Table().AddColumn("Thread Id");
            threadsTable.Caption($"{visualStudioProcess.Threads.Count}");

            foreach (ProcessThread thread in processThreads)
                threadsTable.AddRow($"{thread.Id}");

            AnsiConsole.Write(threadsTable);
        }
        public static void GetModulesOfProcess()
        {
            //Process process = Process.GetCurrentProcess();
            Process process = Process.GetProcessesByName("devenv")[0];
            ProcessModuleCollection modules = process.Modules;

            var modulesTable = new Table().AddColumns("Name", "File Name");

            foreach (ProcessModule module in modules)
                modulesTable.AddRow($"{module.ModuleName}", $"{module.FileName}");

            AnsiConsole.Write(modulesTable);
        }
        public static void StartProcess()
        {
            var processName = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title("[red]Choise app for run[/]")
                .AddChoices("notepad", "calc"));

            Process.Start(processName);
        }

        public static void AppDomainInfo()
        {
            AppDomain currentDomain = AppDomain.CurrentDomain;

            AnsiConsole.MarkupLine($"[blue]Name:[/] {currentDomain.FriendlyName}");
            AnsiConsole.MarkupLine($"[red]Directory:[/] {currentDomain.BaseDirectory}");

            var assamliesTable = new Table().AddColumn("Assambly Name");

            foreach (var assambly in currentDomain.GetAssemblies())
                assamliesTable.AddRow(assambly.GetName().Name!);

            AnsiConsole.Write(assamliesTable);
        }

        public static void LateBinding()
        {
            Assembly employeeLibraryAssembly = Assembly.LoadFrom("EmployeeLibrary");
            AnsiConsole.MarkupLine($"Assambly Name: [green]{employeeLibraryAssembly.FullName}[/]");

            Type[] types = employeeLibraryAssembly.GetTypes();
            var typesTable = new Table().AddColumn("Type Name");

            foreach (Type type in types)
                typesTable.AddRow(type.Name);

            AnsiConsole.Write(typesTable);

            string typeName = "employee";
            Type? employeeType = null; //employeeLibraryAssembly.GetTypes()[0];
            foreach (Type type in types)
                if (type.Name.ToLower() == typeName.ToLower())
                {
                    employeeType = type;
                    break;
                }
                    

            ConstructorInfo constructor = employeeType.GetConstructors()[0];

            var employee = constructor.Invoke(new object[] { "Bobby", new DateOnly(1998, 10, 23), 120000M });
        }
    }
}
