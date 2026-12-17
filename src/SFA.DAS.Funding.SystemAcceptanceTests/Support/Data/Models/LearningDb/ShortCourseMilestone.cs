namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

public class ShortCourseMilestone
{
    public Guid Key { get; set; }
    public Guid EpisodeKey { get; set; }
    public string Milestone { get; set; } = null!;
}
