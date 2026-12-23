namespace WebApplication1.Models.Enums
{
    /// <summary>
    /// Represents the status of a customer connection.
    /// </summary>
    public enum ConnectionStatus : byte
    {
        Pending = 1,
        Active = 2,
        Suspended = 3,
        Disconnected = 4,
        Terminated = 5
    }
}
