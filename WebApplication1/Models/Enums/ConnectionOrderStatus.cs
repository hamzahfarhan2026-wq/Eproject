namespace WebApplication1.Models.Enums
{
    /// <summary>
    /// Represents the status of a connection order.
    /// </summary>
    public enum ConnectionOrderStatus : byte
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        Completed = 4,
        Cancelled = 5
    }
}
