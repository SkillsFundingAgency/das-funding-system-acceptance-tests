namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class ShortCourseEarningsLearner
{
    public string Key { get; set; }
    public string LearningKey { get; set; }
    public string LearnerRef { get; set; } = "";
    public List<ShortCourseEarningsCourse> Courses { get; set; }
}
