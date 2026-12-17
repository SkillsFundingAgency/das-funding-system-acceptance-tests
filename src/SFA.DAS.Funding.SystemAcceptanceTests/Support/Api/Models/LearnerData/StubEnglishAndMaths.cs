namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class StubEnglishAndMaths
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? CourseCode { get; set; }
    public string LearnAimRef { get; set; }
    public int? PriorLearningPercentage { get; set; }
    public DateTime? CompletionDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public List<LearningSupport> LearningSupport { get; set; }
    public int? AimSequenceNumber { get; set; } = 2;
}
