namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class ShortCourseEarningsCourse
{
    public int AimSequenceNumber { get; set; }
    public string FundingLineType { get; set; }
    public decimal CoursePrice { get; set; }
    public bool Approved { get; set; }
    public List<ShortCourseEarningsEarning> Earnings { get; set; }
}
