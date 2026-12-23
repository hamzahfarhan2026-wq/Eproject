namespace WebApplication1.Models.Enums
{
    /// <summary>
    /// Represents the status of a technical work order.
    /// </summary>
    public enum WorkOrderStatus : byte
    {
        Pending = 1,
        Assigned = 2,
        InProgress = 3,
        Completed = 4,
        Cancelled = 5
    }
}
