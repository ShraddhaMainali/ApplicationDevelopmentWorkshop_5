using System;

namespace Workshop_5
{
    internal class Program
    {
        static void Main(string [] args)
        {
            // Create BankAccount object
            BankAccount myAccount = new("ACC12345", 7500.00);

            // Display account number and initial balance
            Console.WriteLine("Account Number: " + myAccount.AccountNumber);
            Console.WriteLine("Initial Balance: " + myAccount.Balance);
          

            // Deposit money
            Console.WriteLine("Depositing 2000...");
            myAccount.Deposit(2000);
            

            // Withdraw money
            Console.WriteLine("Withdrawing 1050...");
            myAccount.Withdraw(1050);
            

            // Display final balance
            Console.WriteLine("Remaining Balance: " + myAccount.Balance);
        }
    }
}
