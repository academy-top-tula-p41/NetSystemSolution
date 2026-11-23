using System.Dynamic;

dynamic employee = new ExpandoObject();

employee.Name = "Bobby";
employee.Age = 26;
employee.Salary = 123000;
employee.Skills = new List<string>() { "C++", "C#", "Java" };
employee.AgeInc = (Action<int>)((int inc = 1) => employee.Age += inc);

//Console.WriteLine($"{employee.Name} {employee.Age} {employee.Salary}");
//foreach(var skill in employee.Skills)
//    Console.WriteLine($"\t{skill}");
//employee.AgeInc(5);
//Console.WriteLine($"{employee.Name} {employee.Age} {employee.Salary}");


dynamic tom = new Person();
tom.Name = "Tommy";
tom.Age = 26;
tom.AgeInc = (Action<int>)((inc) => employee.Age += inc);
tom.AgeInc(2);
Console.WriteLine(tom.Age);

class Person : DynamicObject
{
    Dictionary<string, object> members = new Dictionary<string, object>();

    public override bool TrySetMember(SetMemberBinder binder, object? value)
    {
        if(value is not null)
        {
            members[binder.Name] = value;
            return true;
        }
        return false;
    }

    public override bool TryGetMember(GetMemberBinder binder, out object? result)
    {
        result = null;
        if(members.ContainsKey(binder.Name))
        {
            result = members[binder.Name];
            return true;
        }
        return false;
    }

    public override bool TryInvokeMember(InvokeMemberBinder binder, object?[]? args, out object? result)
    {
        result = null;
        
        if (!members.ContainsKey(binder.Name))
            return false;

        dynamic method = members[binder.Name];

        if(args.Length == 0)
            result = method.Invoke(null);
        else if(args.Length == 1)
            result = method.Invoke(args[0]);
        else if (args.Length == 2)
            result = method.Invoke(args[0], args[1]);

        return result is not null;
    }
}
