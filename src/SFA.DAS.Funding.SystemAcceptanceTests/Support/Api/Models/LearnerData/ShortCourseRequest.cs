namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;

public class ShortCourseRequest
{
    public ShortCourseLearnerRequestDetails Learner { get; set; } = new();
    public ShortCourseDelivery Delivery { get; set; } = new();
    public string ConsumerReference => "AcceptanceTests";
}
