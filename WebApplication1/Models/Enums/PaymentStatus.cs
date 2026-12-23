namespace WebApplication1.Models.Enums
{
    /// <summary>
    /// Represents the status of a payment.
    /// </summary>
    public enum PaymentStatus : byte
    {
        Pending = 1,
        Completed = 2,
        Failed = 3,
        Refunded = 4
    }
}
