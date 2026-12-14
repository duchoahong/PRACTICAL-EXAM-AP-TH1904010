class FixedRateProvider : IExchangeRateProvider
{
    public decimal GetUsdToVnd()
    {
        return 25000m;
    }
}
