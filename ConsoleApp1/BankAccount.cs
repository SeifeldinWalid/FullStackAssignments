using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class BankAccount
    {
        private decimal _balance;
        public decimal Balance => _balance;

        public string Owner { get; set; }
        public decimal Deposit(decimal amount)
        {
            if (amount > 0)
            {
                _balance += amount;
            }
            return _balance;
        }
        public decimal Withdraw(decimal amount)
        {
            if (amount < _balance && amount > 0)
            {
                _balance -= amount;
            }
            return _balance;
        }

        public virtual string GetAccountType()
        {
            return "Standard";
        }
    }
}
