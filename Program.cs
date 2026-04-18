using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String[] correctaccountnumber = {"12345" , "34567" , "56789"};
            String[] correctpin = { "1111", "2222", "3333" };
            Double[] balance = { 20000 , 20000 , 20000 };
            int userindex = -1;

            Console.WriteLine("Enter your account number: ");
            String accountnumber = Console.ReadLine();

            Console.WriteLine("Enter your pin: ");
            String pin = Console.ReadLine();


            for (int i= 0; i< correctaccountnumber.Length; i++)
            {
                if(accountnumber == correctaccountnumber[i] && pin == correctpin[i])
                {
                    Console.WriteLine("Login Sucessfull");
                    userindex = i;
                    break;
                }
                else
                {
                    Console.WriteLine("Login Failed");
                    userindex = -1;
                    break;
                }
            }
            Console.WriteLine("Select your transaction: ");
            Console.WriteLine(" 1. Check Balance");
            Console.WriteLine(" 2. Withdraw");
            Console.WriteLine(" 3. Deposit"); 

            int choice = Convert.ToInt32(Console.ReadLine());

            switch(choice)
            {
                case 1:
                    Console.WriteLine("Your balance is " + balance[userindex]);
                    break;

                case 2:
                    Console.WriteLine("Enter amount you want to withdraw");
                    String withdrawamount = Console.ReadLine();
                    Double withdraw;
                    
                    if ( !Double.TryParse(withdrawamount , out withdraw))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");
                    }

                    else if (withdraw <= 0)
                    {
                        Console.WriteLine("Invalid input. Please enter a positive number.");
                    }
                  
                    else if (withdraw> balance[userindex])
                    {
                        Console.WriteLine("Insufficient balance");
                    }
                    else
                    {
                        balance[userindex] -= withdraw;
                        Console.WriteLine("Withdraw successful. Your new balance is " + balance[userindex]);
                    }
                    break;

                case 3:
                    Console.WriteLine("Enter the amount you want to deposit ");
                    String depositamount = Console.ReadLine();
                    Double deposit;
                    if (!Double.TryParse(depositamount, out deposit))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");

                    }
                    else if (deposit <= 0)
                    {
                        Console.WriteLine("Invalid input. Please enter a positive number.");
                    }
                    balance[userindex] += deposit;
                    Console.WriteLine("Deposit successful. Your new balance is " + balance[userindex]);
                    break;
            }
        }
    }
}
