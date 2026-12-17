namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

public class Episode
{
    public Guid Key { get; set; }
    public Guid LearningKey { get; set; }
    public long ApprovalsApprenticeshipId { get; set; }
    public bool IsDeleted { get; set; }
    public long Ukprn { get; set; }
    public long EmployerAccountId { get; set; }
    public long? FundingEmployerAccountId { get; set; }
    public string LegalEntityName { get; set; }
    public long? AccountLegalEntityId { get; set; }
    public bool PaymentsFrozen { get; set; }
    public List<EpisodePrice> Prices { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public DateTime? PauseDate { get; set; }
    public bool isApproved { get; set; }
    public List<EpisodeBreakInLearning> EpisodeBreakInLearning { get; set; }
    public DateTime? CompletionDate { get; set; } = null;
    public DateTime? AchievementDate { get; set; } = null;
}
