namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

public class LearningHistoryModel
{
    public Guid LearningKey { get; set; }
    public DateTime CreatedOn { get; set; }
    public string State { get; set; }
    public string Operation { get; set; }
    public int AcademicYear { get; set; }
    public string? Changes { get; set; }
}
