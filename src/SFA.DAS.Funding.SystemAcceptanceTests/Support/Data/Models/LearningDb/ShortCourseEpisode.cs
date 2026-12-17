namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

public class ShortCourseEpisode
{
    public Guid Key { get; set; }
    public Guid LearningKey { get; set; }
    public long Ukprn { get; set; }
    public long EmployerAccountId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpectedEndDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public long ApprovalsApprenticeshipId { get; set; }
    public string LearnerRef { get; set; } = null!;
    public bool IsApproved { get; set; }
    public byte EmployerType { get; set; }
    public long? TransferSenderId { get; set; }
    public bool IsRemoved { get; set; }
    public List<ShortCourseLearningSupport> LearningSupport { get; set; }
    public List<ShortCourseMilestone> Milestones { get; set; }
}
