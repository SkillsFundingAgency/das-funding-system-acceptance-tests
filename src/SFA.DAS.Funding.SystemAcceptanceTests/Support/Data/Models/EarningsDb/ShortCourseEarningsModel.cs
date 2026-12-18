namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.EarningsDb;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

public class ShortCourseEarningsModel
{
    public Guid LearningKey { get; set; }
    public long ApprovalsApprenticeshipId { get; set; }
    public string Uln { get; set; }
    public List<ShortCourseEpisodeModel> Episodes { get; set; }
    public string TrainingCode { get; set; } = null!;
}

#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
