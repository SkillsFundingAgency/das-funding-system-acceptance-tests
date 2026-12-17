using NUnit.Framework.Interfaces;
using SFA.DAS.CommitmentsV2.Messages.Events;
using SFA.DAS.CommitmentsV2.Types;
using SFA.DAS.Funding.SystemAcceptanceTests.Hooks;
using SFA.DAS.Funding.SystemAcceptanceTests.Support;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.EarningsDb;

namespace SFA.DAS.Funding.SystemAcceptanceTests.StepDefinitions.ShortCourse;

[Binding]
public class ShortCourseApprovalSteps(ScenarioContext context, EarningsSqlClient earningsSqlClient, LearningSqlClient learningSqlClient)
{
    private Fixture _fixture = new Fixture();

    [Given(@"the short course is approved")]
    [When(@"the short course is approved")]
    public Task WhenTheShortCourseIsApproved()
    {
        return ApproveShortCourse(_fixture.Create<ApprenticeshipEmployerType>());
    }

    [When(@"the new short course is approved")]
    public async Task ShortCourseIsApproved()
    {
        var testData = context.Get<TestData>();

        var secondCourseOnProgramme = testData.ShortCourseCreateUpdateRequests[testData.Ukprn].Delivery.OnProgramme.MaxBy(x => x.StartDate);

        var secondApprenticeshipCreatedEvent = CreateApprenticeshipCreatedEvent(testData, secondCourseOnProgramme, "XYZ987");
        await TestServiceBus.Das.SendApprenticeshipApprovedMessage(secondApprenticeshipCreatedEvent);

        await Task.Delay(TimeSpan.FromSeconds(5));
    }

    [Given(@"the short course is approved with employer type (.*)")]
    public Task WhenTheShortCourseIsApprovedWithEmployerType(ApprenticeshipEmployerType employerType)
    {
        return ApproveShortCourse(employerType);
    }

    [Given(@"the short course is approved through a transfer with employer type (.*)")]
    [When(@"the short course is approved through a transfer with employer type (.*)")]
    public Task ShortCourseIsApprovedThroughATransferWithEmployerType(ApprenticeshipEmployerType employerType)
    {
        return ApproveShortCourse(employerType, true);
    }

    [Given("the employer (.*) approved the Provider (.*) short course")]
    [When("the employer (.*) approved the Provider (.*) short course")]
    public async Task WhenTheEmployerHasNotApprovedTheProviderBRecord(string action, string provider)
    {

        if (action == "has not")
            return;

        if (action != "has")
            throw new Exception($"Invalid action - {action}");

        long ukPrn = UkprnProvider.GetUkprnForProvider(provider);

        await ApproveShortCourse(ApprenticeshipEmployerType.Levy, ukprnOverride: ukPrn);
    }

    private async Task ApproveShortCourse(ApprenticeshipEmployerType employerType, bool withTransfer = false, long? ukprnOverride = null)
    {
        var testData = context.Get<TestData>();
        var ukprn = ukprnOverride ?? testData.Ukprn;
        testData.IsShortCourseApproved = true;
        var shortCourseOnProgramme = testData.ShortCourseCreateUpdateRequests[ukprn].Delivery.OnProgramme.Single();

        var apprenticeshipCreatedEvent = CreateApprenticeshipCreatedEvent(testData, shortCourseOnProgramme, "ABC123", employerType, withTransfer, ukprn);

        testData.CommitmentsApprenticeshipCreatedEvent = apprenticeshipCreatedEvent;

        await TestServiceBus.Das.SendApprenticeshipApprovedMessage(apprenticeshipCreatedEvent);

        await WaitHelper.WaitForIt(() =>
        {
            var earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln.ToString());

            if ((earningsModel?.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)?.EarningsProfile.IsApproved).GetValueOrDefault())
            {
                testData.ShortCourseLearnerKey = learningSqlClient.GetShortCourseLearning(testData.Uln).FirstOrDefault().LearnerKey;
                return true;
            }

            return false;
        }, "Failed to find approved short course earnings entity.");
    }

    [Given(@"the short course is not approved")]
    [When(@"the short course is not approved")]
    public async Task WhenTheShortCourseIsNotApproved()
    {
        var testData = context.Get<TestData>();
        
        await WaitHelper.WaitForIt(() =>
        {
            var earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln.ToString());

            if (earningsModel != null)
            {
                // Cache the learning key without approving so it's available in the assertions
                testData.ShortCourseLearnerKey = learningSqlClient.GetShortCourseLearning(testData.Uln).FirstOrDefault().LearnerKey;
                return true;
            }

            return false;
        }, "Failed to find short course earnings entity.");
    }

    [When(@"both short courses are approved")]
    public async Task WhenBothShortCoursesAreApproved()
    {
        var testData = context.Get<TestData>();
        testData.IsShortCourseApproved = true;
        var ukprn = testData.Ukprn;
        var shortCourseRequest = testData.ShortCourseCreateUpdateRequests[ukprn];
        var courseCode = shortCourseRequest.Delivery.OnProgramme.Single().CourseCode;

        var firstCourseOnProgramme = shortCourseRequest.Delivery.OnProgramme.Single();
        var firstApprenticeshipCreatedEvent = CreateApprenticeshipCreatedEvent(testData, firstCourseOnProgramme, "ABC123");
        await TestServiceBus.Das.SendApprenticeshipApprovedMessage(firstApprenticeshipCreatedEvent);

        var secondCourseRequest = context.Get<ShortCourseRequest>("SecondaryShortCourseRequest");
        var secondCourseOnProgramme = secondCourseRequest.Delivery.OnProgramme.Single();
        var secondApprenticeshipCreatedEvent = CreateApprenticeshipCreatedEvent(testData, secondCourseOnProgramme, "XYZ987");
        await TestServiceBus.Das.SendApprenticeshipApprovedMessage(secondApprenticeshipCreatedEvent);

        await WaitHelper.WaitForIt(() =>
        {
            var earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln.ToString());

            if ((earningsModel?.GetEpisode(ukprn, courseCode)?.EarningsProfile.IsApproved).GetValueOrDefault())
            {
                testData.ShortCourseLearnerKey = learningSqlClient.GetShortCourseLearning(testData.Uln).FirstOrDefault().LearnerKey;
                return true;
            }

            return false;
        }, "Failed to find approved short course earnings entity.");
    }

    private ApprenticeshipCreatedEvent CreateApprenticeshipCreatedEvent(
        TestData testData, 
        ShortCourseOnProgramme shortCourseOnProgramme, 
        string apprenticshipHashedId, 
        ApprenticeshipEmployerType employerType = ApprenticeshipEmployerType.Levy, 
        bool isTransfer = false,
        long? ukprnOverride = null)
    {
        var ukprn = ukprnOverride ?? testData.Ukprn;

        return new CommitmentsV2.Messages.Events.ApprenticeshipCreatedEvent
        {
            ApprenticeshipId = TestIdentifierProvider.GetNextApprovalsApprenticeshipId(),
            TrainingCode = shortCourseOnProgramme.CourseCode,
            ActualStartDate = shortCourseOnProgramme.StartDate,
            StartDate = shortCourseOnProgramme.StartDate,
            EndDate = shortCourseOnProgramme.ExpectedEndDate,
            PriceEpisodes = new[]
            {
                new CommitmentsV2.Messages.Events.PriceEpisode
                {
                    FromDate = shortCourseOnProgramme.StartDate,
                    Cost = 2000,
                    TrainingPrice = 2000,
                    EndPointAssessmentPrice = 0
                }
            },
            AccountId = 112,
            Uln = testData.Uln,
            FirstName = "Short",
            LastName = "CourseLearner",
            DateOfBirth = new DateTime(2000, 1, 1),
            ProviderId = ukprn,
            LegalEntityName = "Test Legal Entity",
            IsOnFlexiPaymentPilot = true,
            LearningType = LearningType.ApprenticeshipUnit,
            TrainingCourseVersion = "1.0",
            ApprenticeshipHashedId = apprenticshipHashedId,
            AccountLegalEntityId = 12345,
            TransferSenderId = isTransfer ? 824 : null,
            ApprenticeshipEmployerTypeOnApproval = employerType
        };
    }
}
