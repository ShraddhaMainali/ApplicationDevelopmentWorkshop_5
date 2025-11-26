using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop_5
{
    public class BankAccount
    {
        // Private fields
        private string _accountNumber;
        private double _balance;

        // Property for Account Number
        public string AccountNumber
        {
            get { return _accountNumber; }
        }

        // Property for Balance
        public double Balance
        {
            get { return _balance; }
            private set
            {
                if (value >= 0)
                    _balance = value;
                else
                    Console.WriteLine("Balance cannot be negative.");
            }
        }

        // Constructor
        public BankAccount(string accNumber, double initialBalance)
        {
            _accountNumber = accNumber;
            Balance = initialBalance;   // uses setter validation
        }

        // Deposit Method
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                _balance += amount;
                Console.WriteLine($"Deposited: {amount}. New Balance: {_balance}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be greater than zero.");
            }
        }

        // Withdraw Method
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be greater than zero.");
            }
            else if (amount > _balance)
            {
                Console.WriteLine("Insufficient balance for this withdrawal.");
            }
            else
            {
                _balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}. New Balance: {_balance}");
            }
        }
    }
}
