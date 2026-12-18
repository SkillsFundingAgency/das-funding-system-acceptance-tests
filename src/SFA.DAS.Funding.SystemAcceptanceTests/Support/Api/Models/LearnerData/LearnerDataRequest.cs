namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class LearnerDataRequest
{
    public string ConsumerReference { get; set; }
    public StubLearner Learner { get; set; }
    public StubDelivery Delivery { get; set; }
}
