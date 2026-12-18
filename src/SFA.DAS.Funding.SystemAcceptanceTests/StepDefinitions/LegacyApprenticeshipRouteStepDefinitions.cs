using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

namespace SFA.DAS.Funding.SystemAcceptanceTests.StepDefinitions;

[Binding]
public class LegacyApprenticeshipRouteStepDefinitions(ScenarioContext context, LearningSqlClient learningSqlClient, EarningsSqlClient earningsSqlClient)
{
    [Then(@"the learning is created")]
    public void ThenTheLearningIsCreated()
    {
        var testData = context.Get<TestData>();
        var apprenticeshipCreatedEvent = testData.CommitmentsApprenticeshipCreatedEvent;

        var learning = learningSqlClient.GetApprenticeshipByUln(apprenticeshipCreatedEvent.Uln);

        Assert.IsNotNull(learning, "Expected a Learning record to be present in the database");
        Assert.IsTrue(learning.TrainingCode.Trim() == apprenticeshipCreatedEvent.TrainingCode &&
                learning.Episodes.Any(e => e.Ukprn == apprenticeshipCreatedEvent.ProviderId),
            "Expected a matching episode to be present on the Learning record");

        testData.LearningKey = learning.Key;
    }

    [Then(@"no earnings are generated for the apprenticeship")]
    public void ThenNoEarningsAreGeneratedForTheApprenticeship()
    {
        var testData = context.Get<TestData>();

        var earnings = earningsSqlClient.GetApprenticeshipEarningsEntityModel(testData.LearningKey);

        Assert.IsNull(earnings, "Expected no Earnings record to exist for this Learning, but one was found");
    }

    [Then(@"the learning is stored in earnings without on-programme earnings")]
    public void ThenTheLearningIsStoredInEarningsWithoutOnProgrammeEarnings()
    {
        var testData = context.Get<TestData>();

        var earnings = earningsSqlClient.GetApprenticeshipEarningsEntityModel(testData.LearningKey);

        earnings.Should().NotBeNull("legacy learnings are stored in Earnings");

        // Legacy learnings get a blank earnings profile; any employer hiring grant is held in AdditionalPayments and is not checked here
        earnings!.Episodes.Should().NotBeEmpty("the legacy learning should have an episode in Earnings");
        earnings!.Episodes.Should().AllSatisfy(episode =>
        {
            episode.EarningsProfile.Should().NotBeNull("each legacy episode should have a blank earnings profile");
            episode.EarningsProfile.OnProgramTotal.Should().Be(0);
            episode.EarningsProfile.CompletionPayment.Should().Be(0);
            episode.EarningsProfile.Instalments.Should().BeEmpty("legacy learnings should have no on-programme instalments");
        });
    }
}
