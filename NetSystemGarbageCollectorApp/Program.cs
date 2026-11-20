
Employee bob = new("Bobby", 28, 120000M);
Console.WriteLine(bob);

var totalMemory = GC.GetTotalMemory(false);
Console.WriteLine($"Memory for Heap: {totalMemory}");

GC.Collect();
GC.WaitForPendingFinalizers();

using(FileStream fs = new("file.txt", FileMode.Create))
{

}

record class Employee(string Name, int Age, decimal Salary);
