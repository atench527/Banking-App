/*
Class Name: Banking APP
Version 1
Author: Aajon Tench

1. USER SHOULD BE PRESENTED WITH DROP DOWN MENU
2. SHOULD ALLOW THE USER TO WITHDRAW MONEY FROM THEIR CURRENT ACCOUNT 
3. SHOULD ALLOW THE USER TO SEE HOW MUCH FUNDS THEY HAVE IN THEIR ACCOUNT
4. If the user selects to deposit or withdraw funds then a submenu SHOULD APPEAR to either deposit or withdraw money
5. If the user chooses to display their account balance, we will show this amount on-screen along with helpful descriptive information
 */



BuildBankingApp();
void BuildBankingApp()
{
    int choice;
    double depositAmount;
    double accountBalance = 1000.0;
  

    Console.WriteLine("Please Choose one of the following options");
    Console.WriteLine("===========================================");
    Console.WriteLine("1 - Deposit or Withdraw Funds");
    Console.WriteLine("2 - View Current Account Information");
    Console.WriteLine("Please Choose an Option 1-2");

    choice = Convert.ToInt32(Console.ReadLine());


    if (choice == 1|| choice == 2)
    {


               if (choice == 1)
               {
                Console.WriteLine("You have chosen to deposit or withdraw Funds");
                Console.WriteLine("How much would you like to deposit?");
                Console.WriteLine("Enter an amount using pence using decimal point");

                depositAmount = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine($"Your original balance was {accountBalance}");

                accountBalance += depositAmount;
                Console.WriteLine($"Your new account balance is {accountBalance}");
                

               }

               if (choice == 2)
               {
               Console.WriteLine("You have chosen to view current account balance");
               Console.WriteLine($"Your current balance is {accountBalance}");
               }

               else
               {
                Console.WriteLine("You have chosen to view current account Information");
               }

    }
    else
    {
        Console.WriteLine("Invalid choice choose either 1 or 2");
    }

          
}