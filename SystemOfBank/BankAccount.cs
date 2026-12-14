abstract class BankAccount : IAccount
{
    private decimal balance;

    protected BankAccount(decimal initialBalance)
    {
        balance = initialBalance;
    }

    public abstract string AccountType { get; }

    public decimal CheckBalance()
    {
        return balance;
    }

    public bool Transfer(decimal amount)
    {
        if (amount <= 0 || amount > balance)
        {
            return false;
        }

        balance -= amount;
        return true;
    }
}
