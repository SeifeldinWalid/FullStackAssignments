using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount[] accounts = new BankAccount[2];
            accounts[0] = new BankAccount();
            accounts[1] = new SavingsAccount();
            accounts[0].Owner = "Seif";
            accounts[1].Owner = "Alice";
            Console.WriteLine($"Account 1 Type: {accounts[0].GetAccountType()}");
            Console.WriteLine($"Account 2 Type: {accounts[1].GetAccountType()}");
            accounts[1].Deposit(100);
            Console.WriteLine($"Balance 1: {accounts[0].Balance}");
            Console.WriteLine($"Balance 2: {accounts[1].Balance}");
            //accounts[0].Balance = 1000;
            //accounts[1].Balance = 2000;
        }
    }
}
