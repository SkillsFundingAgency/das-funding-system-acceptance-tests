using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Builders;
using Milestone = SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData.Milestone;

namespace SFA.DAS.Funding.SystemAcceptanceTests.StepDefinitions.ShortCourse;

[Binding]
public class ShortCourseChangeOfProviderSteps(ScenarioContext context, LearnerDataOuterApiClient learnerDataOuterApiHelper)
{
    [Given("that a “short course” learner has been created by Provider (.*)")]
    [When("that a “short course” learner has been created by Provider (.*)")]
    public async Task GivenThatAShortCourseLearnerHasBeenCreatedByProvider(string trainingProvider)
    {
        var testData = context.Get<TestData>();
        long ukPrn = UkprnProvider.GetUkprnForProvider(trainingProvider);

        testData.ShortCourseCreateUpdateRequests.TryGetValue(
        ukPrn,
        out var createShortCourseRequest);

        if (createShortCourseRequest == null)
        {
            createShortCourseRequest = ShortCourseLearnerDataBuilder.CreateNew(testData)
                .WithStartDate(DateTime.Now.AddMonths(-2))
                .WithEndDate(DateTime.Now.AddMonths(2))
                .Build();
        }
        else
        {
            createShortCourseRequest.Delivery.OnProgramme.Single().StartDate = DateTime.Now;
        }

        await learnerDataOuterApiHelper.AddShortCourseLearnerData(ukPrn, createShortCourseRequest);

        testData.ShortCourseCreateUpdateRequests[ukPrn] = createShortCourseRequest;
    }

    [Given("that a “short course” learner has been created with 30% milestone by Provider (.*)")]
    [When("that a “short course” learner has been created with 30% milestone by Provider (.*)")]
    public async Task ShortCourseLearnerHasBeenCreatedByProviderWithThirtyPercentMilestone(string trainingProvider)
    {
        var testData = context.Get<TestData>();
        long ukPrn = UkprnProvider.GetUkprnForProvider(trainingProvider);

        testData.ShortCourseCreateUpdateRequests.TryGetValue(
        ukPrn,
        out var createShortCourseRequest);

        if (createShortCourseRequest == null)
        {
            createShortCourseRequest = ShortCourseLearnerDataBuilder.CreateNew(testData)
                .WithStartDate(DateTime.Now.AddMonths(-2))
                .WithEndDate(DateTime.Now.AddMonths(2))
                .WithMilestone(Milestone.ThirtyPercentLearningComplete)
                .Build();
        }
        else
        {
            createShortCourseRequest.Delivery.OnProgramme.Single().StartDate = DateTime.Now;
        }

        await learnerDataOuterApiHelper.AddShortCourseLearnerData(ukPrn, createShortCourseRequest);

        testData.ShortCourseCreateUpdateRequests[ukPrn] = createShortCourseRequest;
    }

    [Given("the learner has not completed the course with Provider (.*)")]
    public void GivenTheLearnerHasNotCompletedTheCourseWithProvider(string trainingProvider)
    {
        // Do nothing
    }

}