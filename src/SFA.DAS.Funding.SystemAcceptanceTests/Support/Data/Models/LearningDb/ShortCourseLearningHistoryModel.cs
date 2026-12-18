namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

public class ShortCourseLearningHistoryModel
{
    public Guid Key { get; set; }
    public Guid LearningKey { get; set; }
    public int? AcademicYear { get; set; }
    public string Operation { get; set; }
    public string? Changes { get; set; }
    public DateTime CreatedOn { get; set; }
    public string State { get; set; }
}
