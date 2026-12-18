namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.EarningsDb;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

public class ShortCourseEarningsProfileModel
{
    public Guid EarningsProfileId { get; set; }
    public Guid EpisodeKey { get; set; }
    public decimal OnProgramTotal { get; set; }
    public decimal? CompletionPayment { get; set; }
    public Guid? Version { get; set; }
    public bool IsApproved { get; set; }
    public List<ShortCourseInstalmentModel> Instalments { get; set; }
}

#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
