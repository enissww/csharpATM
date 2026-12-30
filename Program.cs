using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ATM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================\r\n       ATM SYSTEM\r\n========================\r\n");
            string accHolder = "John";
            int CorrectPin = 1234;
            decimal balance = 1500.00m;
            decimal amount;

            int enteredPin;
            int LoginAttempts = 0;
            bool isLoggedIn = false;

            int MenuChoose;
            int atmMenuChoose;

            string transaction1 = "";
            string transaction2 = "";
            int transactionCount = 0;

            while (true)
            {
                Console.WriteLine("========================");
                Console.WriteLine("       ATM SYSTEM");
                Console.WriteLine("========================");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Exit");

                Console.Write("Choose an option: ");
                MenuChoose = int.Parse(Console.ReadLine());


                switch (MenuChoose)
                {
                    case 1:
                        Console.Write("Enter your PIN: ");
                        enteredPin = int.Parse(Console.ReadLine());
                        if (enteredPin == CorrectPin)
                        {
                            Console.WriteLine("Your succesfully logged in");
                            isLoggedIn = true;
                        }
                        else
                        {
                            Console.WriteLine("Incorrect PIN");
                            LoginAttempts++;
                        }
                        if (LoginAttempts >= 3)
                        {
                            Console.WriteLine("Too many failed attempts" +

                                "Acces Denied");
                            break;
                        }
                        break;
                    case 2:
                        Console.WriteLine("Have a nice day");
                        return;
                }

                while (isLoggedIn)
                {
                    Console.WriteLine("========================\r\n       ATM SYSTEM\r\n========================\r\n");

                    Console.WriteLine("1. Check Balance");
                    Console.WriteLine("2. Deposit Money");
                    Console.WriteLine("3. Withdraw Money");
                    Console.WriteLine("4. Transaction History");
                    Console.WriteLine("5. Logout");

                    Console.Write("Choose an option: ");
                    atmMenuChoose = int.Parse(Console.ReadLine());

                    switch (atmMenuChoose)
                    {
                        case 1:
                            Console.WriteLine($"Your current balance is {balance}.");
                            break;
                        case 2:
                            Console.WriteLine("Your balance: "+balance);
                            Console.WriteLine("Enter amount for deposit");
                            amount = int.Parse(Console.ReadLine());
                            
                            if (amount > 0)
                            {
                                balance += amount;

                                transaction1 = transaction2;
                                transaction2 = $"Deposit: +{amount:F2} BGN | Balance: {balance:F2} BGN";

                                if (transactionCount < 2)
                                {
                                    transactionCount++;
                                }

                                Console.WriteLine("Deposit successful!");
                                Console.WriteLine($"New balance: {balance:F2}");
                            }
                            else
                            {
                                Console.WriteLine("Invalid amount");
                            }
                            break;
                        case 3:
                            Console.WriteLine("Enter amount for withdraw");
                            amount = int.Parse(Console.ReadLine());

                            if (amount > 0 && amount < balance)
                            {
                                balance -= amount;
                                transaction1 = transaction2;
                                transaction2 = $"Withdraw: -{amount:F2} BGN | Balance: {balance:F2} BGN";

                                if (transactionCount < 2)
                                {
                                    transactionCount++;
                                }
                                Console.WriteLine("Withdrawal succesful!");
                                Console.WriteLine($"New balance {balance:F2}");
                            }
                            else
                            {
                                Console.WriteLine("Invalid amount or insufficient funds!");
                            }
                            break;
                        case 4:
                            Console.WriteLine("===== TRANSACTION HISTORY =====");

                            if (transactionCount == 0)
                            {
                                Console.WriteLine("No transactions yet.");
                            }
                            else if (transactionCount == 1 )
                            {
                                Console.WriteLine($"1. {transaction2}");
                            }
                            else
                            {
                                Console.WriteLine("1. " + transaction1);
                                Console.WriteLine("2. " + transaction2);
                            }
                            break;
                        case 5:
                            isLoggedIn = false;
                            Console.WriteLine("Logged out successfully!");
                            break;

                        default:
                            Console.WriteLine("Invalid option!");
                            break;
                    }
                }
            }
        }
    }
}
