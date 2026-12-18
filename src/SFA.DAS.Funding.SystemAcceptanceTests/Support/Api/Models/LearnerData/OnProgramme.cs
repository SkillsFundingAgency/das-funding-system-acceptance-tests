namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class OnProgramme
{
    public int StandardCode { get; set; }
    public bool IsFlexiJob { get; set; } = false;
    public string AgreementId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpectedEndDate { get; set; }
    public List<CostDetails> Costs { get; set; } = new List<CostDetails>();
    public DateTime? CompletionDate { get; set; }
    public DateTime? AchievementDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public short? WithdrawalReasonCode { get; set; }
    public DateTime? PauseDate { get; set; }
    public List<LearningSupport> LearningSupport { get; set; } = new List<LearningSupport>();
    public Care Care { get; set; }
    public int? AimSequenceNumber { get; set; } = 1;
    public string LearnAimRef { get; set; }
}
