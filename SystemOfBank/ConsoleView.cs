using System;
using System.Globalization;

class ConsoleView : IAccountView
{
    private static readonly NumberFormatInfo VndFormat = new NumberFormatInfo
    {
        NumberGroupSeparator = ".",
        NumberDecimalSeparator = ","
    };

    private static string Format(decimal value)
    {
        return value.ToString("N0", VndFormat) + " đ";
    }

    public void ShowBalance(IAccount account)
    {
        Console.WriteLine("Your balancer: " + Format(account.CheckBalance()));
    }

    public void ShowTransferSuccess(decimal amount, IAccount account)
    {
        Console.WriteLine("Your transferred " + Format(amount) + ", Your balancer : " + Format(account.CheckBalance()));
    }

    public void ShowTransferFailed(decimal amount, IAccount account)
    {
        Console.WriteLine("Transfer of " + Format(amount) + " failed. Your balancer : " + Format(account.CheckBalance()));
    }
}
