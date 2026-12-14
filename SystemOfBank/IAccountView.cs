interface IAccountView
{
    void ShowBalance(IAccount account);

    void ShowTransferSuccess(decimal amount, IAccount account);

    void ShowTransferFailed(decimal amount, IAccount account);
}
