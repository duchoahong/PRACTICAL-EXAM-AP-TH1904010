class ExchangeAccount : BankAccount
{
    public ExchangeAccount(decimal amountUsd, IExchangeRateProvider rateProvider)
        : base(amountUsd * rateProvider.GetUsdToVnd())
    {
    }

    public override string AccountType
    {
        get { return "Exchange Account"; }
    }
}
