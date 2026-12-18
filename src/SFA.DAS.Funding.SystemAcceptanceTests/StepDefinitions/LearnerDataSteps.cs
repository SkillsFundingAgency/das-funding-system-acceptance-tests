using SFA.DAS.CommitmentsV2.Messages.Events;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Builders;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Extensions;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Tokenisation;

namespace SFA.DAS.Funding.SystemAcceptanceTests.StepDefinitions;

[Binding]
public class LearnerDataSteps(ScenarioContext context, LearnerDataOuterApiHelper learnerDataOuterApiHelper, LearnerDataSqlClient learnerDataSqlClient, LearningSqlClient learningSqlClient)
{

    [Then("only inform Approvals of the course with the earliest start date")]
    public async Task ThenOnlyInformApprovalsOfTheCourseWithTheEarliestStartDate()
    {
        var testData = context.Get<TestData>();
        var expectedStandardCode = testData.LearnerData!.Delivery.OnProgramme
            .OrderBy(x => x.StartDate)
            .First().StandardCode;

        SFA.DAS.LearnerData.Events.LearnerDataEvent? publishedEvent = null;
        await WaitHelper.WaitForIt(() =>
        {
            publishedEvent = LearnerDataEventHandler.GetMessage(x => x.ULN == long.Parse(testData.Uln));
            return publishedEvent != null;
        }, "Failed to find published LearnerDataEvent for the learner.");

        testData.PublishedLearnerDataEvent = publishedEvent;

        Assert.AreEqual(expectedStandardCode, publishedEvent!.StandardCode,
            $"Expected StandardCode {expectedStandardCode} from earliest start date delivery but found {publishedEvent.StandardCode}");
    }

    [Then("Approvals are informed the learner is paid via our earnings calc")]
    public void ThenApprovalsAreInformedTheLearnerIsPaidViaOurEarningsCalc()
    {
        var testData = context.Get<TestData>();
        var publishedEvent = testData.PublishedLearnerDataEvent;

        Assert.IsNotNull(publishedEvent, "No LearnerDataEvent has been captured - an earlier step must find the published event first.");
        Assert.IsTrue(publishedEvent!.OnServicePayments,
            $"Expected LearnerDataEvent for ULN {publishedEvent.ULN} to have OnServicePayments set to true (paid via our earnings calc), but it was false");
    }

    [Then("Approvals are informed the learner has withdrawn on (.*)")]
    public async Task ThenApprovalsAreInformedTheLearnerHasWithdrawnOn(TokenisableDateTime expectedWithdrawalDate)
    {
        var testData = context.Get<TestData>();
        var uln = long.Parse(testData.Uln);

        // the draft submission also publishes a LearnerDataEvent (without a withdrawal date), so only match the one carrying the withdrawal
        SFA.DAS.LearnerData.Events.LearnerDataEvent? publishedEvent = null;
        await WaitHelper.WaitForIt(() =>
        {
            publishedEvent = LearnerDataEventHandler.GetMessage(x => x.ULN == uln && x.WithdrawalDate.HasValue);
            return publishedEvent != null;
        }, $"Failed to find a published LearnerDataEvent with a withdrawal date for ULN {uln}.");

        testData.PublishedLearnerDataEvent = publishedEvent;

        Assert.IsTrue(publishedEvent!.OnServicePayments,
            $"Expected LearnerDataEvent for ULN {uln} to have OnServicePayments set to true (paid via our earnings calc), but it was false");
        Assert.AreEqual(expectedWithdrawalDate.Value.Date, publishedEvent.WithdrawalDate!.Value.Date,
            $"Expected LearnerDataEvent for ULN {uln} to have withdrawal date {expectedWithdrawalDate.Value:yyyy-MM-dd} but found {publishedEvent.WithdrawalDate:yyyy-MM-dd}");
    }

    [Then("Approvals are informed the learner has completed on (.*)")]
    public async Task ThenApprovalsAreInformedTheLearnerHasCompletedOn(TokenisableDateTime expectedCompletionDate)
    {
        var testData = context.Get<TestData>();
        var uln = long.Parse(testData.Uln);

        // the draft submission also publishes a LearnerDataEvent (without a completion date), so only match the one carrying the completion
        SFA.DAS.LearnerData.Events.LearnerDataEvent? publishedEvent = null;
        await WaitHelper.WaitForIt(() =>
        {
            publishedEvent = LearnerDataEventHandler.GetMessage(x => x.ULN == uln && x.CompletionDate.HasValue);
            return publishedEvent != null;
        }, $"Failed to find a published LearnerDataEvent with a completion date for ULN {uln}.");

        testData.PublishedLearnerDataEvent = publishedEvent;

        Assert.IsTrue(publishedEvent!.OnServicePayments,
            $"Expected LearnerDataEvent for ULN {uln} to have OnServicePayments set to true (paid via our earnings calc), but it was false");
        Assert.AreEqual(expectedCompletionDate.Value.Date, publishedEvent.CompletionDate!.Value.Date,
            $"Expected LearnerDataEvent for ULN {uln} to have completion date {expectedCompletionDate.Value:yyyy-MM-dd} but found {publishedEvent.CompletionDate:yyyy-MM-dd}");
    }

    [Then("the progression learning with training code (.*) and start date (.*) is added to Learner Data db")]
    public async Task ProgressionLearningIsAddedToLearnerDataDb(int trainingCode, TokenisableDateTime startDate)
    {
        var testData = context.Get<TestData>();
        var uln = testData.Uln;

        LearnerDataSqlClient.LearnerData? data = null;
        await WaitHelper.WaitForIt(() =>
        {
            data = learnerDataSqlClient.GetLearnerData(Convert.ToInt64(uln), trainingCode);
            return data != null;
        }, $"Unable to find LearnerData for Uln {uln} with training code {trainingCode}");

        data!.StartDate.Date.Should().Be(startDate.Value.Date);
    }

    [Then(@"we have stored the learningType of ""(.*)"" for that learning")]
    public async Task ThenWeHaveStoredTheLearningTypeForThatLearning(string expectedLearningType)
    {
        var testData = context.Get<TestData>();
        var expected = LearningTypeMapper.Parse(expectedLearningType);

        await WaitHelper.WaitForIt(
            () => learningSqlClient.GetApprenticeshipByUln(testData.Uln) != null,
            $"Unable to find apprenticeship learning for ULN {testData.Uln}");

        var actualLearningType = learningSqlClient.GetApprenticeshipLearningTypeByUln(testData.Uln);

        Assert.AreEqual((byte)expected, actualLearningType,
            $"Expected learningType {expected} but got {(LearningType)actualLearningType}");
    }

    [When("SLD want to know the learners already on Apprenticeship service for a provider")]
    public async Task SLDWantToKnowTheLearnersAlreadyOnApprenticeshipServiceForAProvider()
    {
        var testData = context.Get<TestData>();
        var learnerData = await learnerDataOuterApiHelper.GetLearnersForProvider(testData.Ukprn, Convert.ToInt32(TableExtensions.CalculateAcademicYear("0")));

        testData.LearnersOnService = learnerData;
        context.Set(testData);
    }

    [When("SLD want to know the provider reference data for a provider")]
    public async Task SLDWantToKnowTheProviderReferenceDataForAProvider()
    {
        var testData = context.Get<TestData>();
        var Ukprn = 10000028;
        var providerRefData = await learnerDataOuterApiHelper.GetProviderRefData(Ukprn);

        testData.ProviderRefData = providerRefData;
        context.Set(testData);
    }

    [Then(@"the learner's details are added to Learner Data db")]
    public async Task ThenTheLearnerIsAddedToLearnerData()
    {
        var testData = context.Get<TestData>();
        var uln = testData.Uln;

        await WaitHelper.WaitForIt(() => learnerDataSqlClient.GetLearnerData(Convert.ToInt64(uln)) != null, "Unable to find LearnerData for Uln");

        var data = learnerDataSqlClient.GetLearnerData(Convert.ToInt64(uln));

        Assert.IsNotNull(data);

        data.Email.Should().Be(testData.LearnerData!.Learner.Email);
        data.DoB.Date.Should().Be(testData.LearnerData.Learner.Dob!.Value.Date);
        data.StartDate.Date.Should().Be(testData.LearnerData.Delivery.OnProgramme.First().StartDate!.Value.Date);
        data.PlannedEndDate.Date.Should().Be(testData.LearnerData.Delivery.OnProgramme.First().ExpectedEndDate!.Value.Date);
    }

    [Then("treat Training price as (.*), EPAO price as (.*) and fromDate as Start Date")]
    public async Task TreatTrainingPriceAsEPAOPriceAsAndFromDateAs(int? trainingPrice, int? epaoPrice)
    {
        var testData = context.Get<TestData>();
        var uln = testData.Uln;

        await WaitHelper.WaitForIt(() => learnerDataSqlClient.GetLearnerData(Convert.ToInt64(uln)) != null, "Unable to find LearnerData for Uln");

        var data = learnerDataSqlClient.GetLearnerData(Convert.ToInt64(uln));

        Assert.IsNotNull(data);

        data.StartDate.Should().Be(testData.LearnerData.Delivery.OnProgramme.First().StartDate!.Value.Date);
        data.TrainingPrice.Should().Be(trainingPrice);
        data.EpaoPrice.Should().Be(epaoPrice);
    }

}