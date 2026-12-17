namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class ShortCourseOnProgramme
{
    public string CourseCode { get; set; }
    public string? AgreementId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpectedEndDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public short? WithdrawalReasonCode { get; set; }
    public List<LearningSupportRequestDetails> LearningSupport { get; set; } = [];
    public DateTime? PauseDate { get; set; }
    public int? AimSequenceNumber { get; set; } = 1;
    public DateTime? ActualEndDate { get; set; }
    public List<Milestone> Milestones { get; set; } = [];
}
