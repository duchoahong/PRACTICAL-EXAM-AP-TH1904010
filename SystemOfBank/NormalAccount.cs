class NormalAccount : BankAccount
{
    public NormalAccount(decimal amountVnd) : base(amountVnd)
    {
    }

    public override string AccountType
    {
        get { return "Normal Account"; }
    }
}
