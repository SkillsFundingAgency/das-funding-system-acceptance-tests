namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class EnglishAndMaths
{
    public string LearnAimRef { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public DateTime? PauseDate { get; set; }
    public int? PriorLearningAdjustment { get; set; }
    public int? OtherFundingAdjustment { get; set; }
    public List<LearningSupport> LearningSupport { get; set; } = new List<LearningSupport>();
    public int? AimSequenceNumber { get; set; } = 1;
}
