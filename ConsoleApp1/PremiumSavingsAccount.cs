using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class PremiumSavingsAccount : SavingsAccount
    {
        public override decimal ApplyInterest()
        {
            decimal b = (interestRate * 2) * Balance;
            Deposit(b);
            return b;   
        }

        public override string GetAccountType()
        {
            return "Premium Savings";
        }
    }
}
