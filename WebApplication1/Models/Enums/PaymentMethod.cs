namespace WebApplication1.Models.Enums
{
    /// <summary>
    /// Represents the method used to make a payment.
    /// </summary>
    public enum PaymentMethod : byte
    {
        Cash = 1,
        CreditCard = 2,
        BankTransfer = 3,
        MobileMoney = 4,
        Cheque = 5
    }
}
