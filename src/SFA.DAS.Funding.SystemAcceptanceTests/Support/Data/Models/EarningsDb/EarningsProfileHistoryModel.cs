namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.EarningsDb;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

public class EarningsProfileHistoryModel
{
    public Guid EarningsProfileId { get; set; }
    public Guid Version { get; set; }
    public DateTime CreatedOn { get; set; }
    public string State { get; set; }
}

#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
