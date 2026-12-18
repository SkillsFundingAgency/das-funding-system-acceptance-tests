namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

public class EnglishAndMaths
{
    public Guid Key { get; set; }
    public Guid LearningKey { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime PlannedEndDate { get; set; }
    public string Course { get; set; }
    public DateTime? CompletionDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public DateTime? PauseDate { get; set; }
    public decimal Amount { get; set; }
    public string LearnerRef { get; set; }
}
