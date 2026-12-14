interface IAccount
{
    string AccountType { get; }

    decimal CheckBalance();

    bool Transfer(decimal amount);
}
