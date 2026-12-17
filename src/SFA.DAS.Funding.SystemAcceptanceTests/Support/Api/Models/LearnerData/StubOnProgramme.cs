namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class StubOnProgramme
{
    public Care Care { get; set; }
    public int? StandardCode { get; set; }
    public string? AgreementId { get; set; }
    public string LearnAimRef { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? ExpectedEndDate { get; set; }
    public int? OffTheJobHours { get; set; }
    public int? PercentageOfTrainingLeft { get; set; }
    public List<CostDetails> Costs { get; set; }
    public DateTime? CompletionDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public DateTime? AchievementDate { get; set; }
    public List<LearningSupport> LearningSupport { get; set; }
    public bool? IsFlexiJob { get; set; }
}
