namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class UpdateLearnerRequest
{
    public string ConsumerReference { get; set; } = "AcceptanceTests";
    public Delivery Delivery { get; set; } = new();
    public LearnerRequestDetails Learner { get; set; }
}
