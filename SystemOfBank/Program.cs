using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        IAccountView view = new ConsoleView();
        IExchangeRateProvider rateProvider = new FixedRateProvider();

        Console.WriteLine("1. Normal Account");
        Console.WriteLine("2. Exchange Account (amount in USD)");
        int choice = ReadChoice();

        IAccount account;
        if (choice == 1)
        {
            decimal amount = ReadAmount("Enter amount (VND): ");
            account = new NormalAccount(amount);
        }
        else
        {
            decimal amount = ReadAmount("Enter amount (USD): ");
            account = new ExchangeAccount(amount, rateProvider);
        }

        Console.WriteLine();
        Console.WriteLine("Account type: " + account.AccountType);
        view.ShowBalance(account);

        Console.WriteLine();
        decimal transferAmount = ReadAmount("Enter transfer amount (VND): ");
        if (account.Transfer(transferAmount))
        {
            view.ShowTransferSuccess(transferAmount, account);
        }
        else
        {
            view.ShowTransferFailed(transferAmount, account);
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static int ReadChoice()
    {
        while (true)
        {
            Console.Write("Choose account type (1 or 2): ");
            string input = Console.ReadLine();
            if (input == "1")
            {
                return 1;
            }
            if (input == "2")
            {
                return 2;
            }
            Console.WriteLine("Invalid choice.");
        }
    }

    static decimal ReadAmount(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            decimal value;
            if (decimal.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out value) && value > 0)
            {
                return value;
            }
            Console.WriteLine("Invalid amount. Enter a positive whole number, digits only (for example 1000000).");
        }
    }
}
