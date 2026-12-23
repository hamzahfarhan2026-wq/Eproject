namespace WebApplication1.Models.Enums
{
    /// <summary>
    /// Represents the status of a bill.
    /// </summary>
    public enum BillStatus : byte
    {
        Draft = 1,
        Issued = 2,
        Paid = 3,
        Overdue = 4,
        Cancelled = 5
    }
}
