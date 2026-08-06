using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class SavingsAccount: BankAccount
    {
        public decimal interestRate { get; set; }
        public virtual decimal ApplyInterest()
        {
            decimal b = interestRate * Balance;
            Deposit(b);
            return b;
        }
        public override string GetAccountType()
        {
            return "Savings"; 
        }
    }
}
