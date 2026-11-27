using System;
using System.Collections.Generic;
using System.Text;

namespace NetSystemAsyncsApp
{
    public static class Examples
    {
        public static async Task AsyncWelcome()
        {
            //var task1 = PrintLoopAsync();
            //var task2 = PrintLoopAsync();

            //await task1;
            //await task2;

            var w1 = Work("Message 1");
            var w2 = Work("Message 2");
            var w3 = Work("Message 3");

            await w1;
            await w2;
            await w3;

            void PrintLoop()
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} {i}");
                    Thread.Sleep(200);
                }
            }

            async Task PrintLoopAsync()
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"{Thread.CurrentThread.ManagedThreadId} {i}");
                    await Task.Delay(200);
                }
            }

            async Task Work(string message)
            {
                await Task.Delay(5000);
                Console.WriteLine(message);
            }
        }

        public static async Task VoidAsyncExample()
        {
            BankAccount account = new(5000);
            account.PutHandler += PrintAsync;

            account.Put(2000);

            await Task.Delay(4000);

            async void PrintAsync(object? sender, string message)
            {
                await Task.Delay(2000);
                Console.WriteLine(message);
            }
        }
    }

    class BankAccount
    {
        int amount = 0;

        public BankAccount(int amount)
        {
            this.amount = amount;
        }

        public void Put(int addAmount)
        {
            this.amount += addAmount;
            PutHandler?.Invoke(this, $"On account addeded sum {addAmount}");
        }

        public event EventHandler<string>? PutHandler;
    }
}
