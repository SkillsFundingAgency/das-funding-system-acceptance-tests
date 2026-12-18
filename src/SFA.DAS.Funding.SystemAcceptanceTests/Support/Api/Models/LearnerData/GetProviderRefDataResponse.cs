namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class GetProviderRefDataResponse
{
    public int Ukprn { get; set; }
    public string Type { get; set; } = "";
    public string Status { get; set; } = "";
    public List<Employers>? Employers { get; set; } = [];
    public List<SupportedCourses>? SupportedCourses { get; set; } = [];
}
