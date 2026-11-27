var t1 = GaussAmountAsync(500);
var t2 = GaussAmountAsync(500);

Console.WriteLine("Calc started");

int result1 = await t1;
int result2 = await t2;

Console.WriteLine(result1);
Console.WriteLine(result2);



async Task<int> GaussAmountAsync(int n)
{
    int result = 0;
    for (int i = 1; i <= n; i++)
    {
        result += i;
        await Task.Delay(1);
    }
    return result;
}