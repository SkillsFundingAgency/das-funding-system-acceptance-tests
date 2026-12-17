namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class GetLearnerResponse
{
    public List<Learning> Learners { get; set; } = [];
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
