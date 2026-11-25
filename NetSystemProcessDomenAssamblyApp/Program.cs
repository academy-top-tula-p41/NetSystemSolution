using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;
using NetSystemProcessDomenAssamblyApp;
using Spectre.Console;

Examples.GetThreadsOfProcess();

//UseGaussAmount(1000);

//GC.Collect();
//GC.WaitForPendingFinalizers();

//Console.WriteLine("\n\nAfter GC working");

//AssampliesPrint();


void AssampliesPrint()
{
    foreach(Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        Console.WriteLine(assembly.GetName().Name);
}

void UseGaussAmount(int bound)
{
    var context = new AssemblyLoadContext("GaussAmount", true);
    context.Unloading += ContextUnloadingHendler;

    var libraryPath = Path.Combine(Directory.GetCurrentDirectory(), "EmployeeLibrary.dll");
    
    Assembly libraryAssembly = context.LoadFromAssemblyPath(libraryPath);

    Type? servicesType = libraryAssembly.GetType("EmployeeLibrary.Services");

    if(servicesType is not null)
    {
        MethodInfo? gaussAmountMethod = servicesType.GetMethod(
            "GaussAmount", 
            BindingFlags.NonPublic | 
            BindingFlags.Public | 
            BindingFlags.Static);
        if(gaussAmountMethod is not null )
        {
            var result = gaussAmountMethod.Invoke(null, new object[] { bound });
            if(result is ulong)
                Console.WriteLine($"Gauss Amount for { bound } = {result}");
            else
                Console.WriteLine("Non correct type for result");
        }
        else
            Console.WriteLine("Not Found Method");
    }
    else
        Console.WriteLine("Not Found Type");

    AssampliesPrint();

    context.Unload();
}


void ContextUnloadingHendler(AssemblyLoadContext context)
{
    Console.WriteLine($"Assemply Library unloaded");
}