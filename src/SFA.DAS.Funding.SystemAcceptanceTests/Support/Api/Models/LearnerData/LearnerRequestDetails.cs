namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class LearnerRequestDetails
{
    public long Uln { get; set; }
    public string LearnerRef { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Email { get; set; }
    public DateTime Dob { get; set; }
    public bool HasEhcp { get; set; }
}
