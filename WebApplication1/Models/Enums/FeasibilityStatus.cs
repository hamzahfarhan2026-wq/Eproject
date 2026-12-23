namespace WebApplication1.Models.Enums
{
    /// <summary>
    /// Represents the result of a feasibility assessment.
    /// </summary>
    public enum FeasibilityStatus : byte
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        NotFeasible = 4
    }
}
