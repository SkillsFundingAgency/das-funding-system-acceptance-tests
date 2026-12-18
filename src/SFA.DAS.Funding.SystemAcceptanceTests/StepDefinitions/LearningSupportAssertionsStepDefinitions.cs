using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.EarningsDb;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Dates;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Extensions;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Tokenisation;

namespace SFA.DAS.Funding.SystemAcceptanceTests.StepDefinitions;

[Binding]
public class LearningSupportAssertionsStepDefinitions(ScenarioContext context, EarningsSqlClient earningsEntitySqlClient)
{
    [Given(@"learning support is recorded from (.*) to (.*)")]
    [When(@"learning support is recorded from (.*) to (.*)")]
    public void AddLearningSupport(TokenisableDateTime learningSupportStart, TokenisableDateTime learningSupportEnd)
    {
        var testData = context.Get<TestData>();

        var learnerDataBuilder = testData.GetLearnerDataBuilder();
        learnerDataBuilder.WithOnProgrammeLearningSupport(learningSupportStart.Value, learningSupportEnd.Value);
        
        testData.IsLearningSupportAdded = true;
    }

    [When(@"learning support is removed")]
    public void WhenLearningSupportIsRemoved()
    {
        var testData = context.Get<TestData>();
        var learnerDataBuilder = testData.GetLearnerDataBuilder();
        learnerDataBuilder.WithNoOnProgrammeLearningSupport();
    }

    [Given("learning support continues to be paid from periods (.*) to (.*)")]
    [Given(@"learning support earnings are generated from periods (.*) to (.*)")]
    [Then("learning support continues to be paid from periods (.*) to (.*)")]
    [Then(@"learning support earnings are generated from periods (.*) to (.*)")]
    public async Task VerifyLearningSupportEarnings(TokenisablePeriod learningSupportStart, TokenisablePeriod learningSupportEnd)
    {
        var testData = context.Get<TestData>();
        EarningsApprenticeshipModel? earningsApprenticeshipModel = null;

        await WaitHelper.WaitForIt(() =>
        {
            earningsApprenticeshipModel = earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(context);
            return !testData.IsLearningSupportAdded || earningsApprenticeshipModel.Episodes.GetEpisode(testData).EarningsProfileHistory.Any();
        }, "Failed to find updated earnings entity.");

        var episode = earningsApprenticeshipModel.Episodes.GetEpisode(testData);

        var additionalPayments = episode?.AdditionalPayments;

        testData.EarningsProfileId = episode.EarningsProfile.EarningsProfileId;

        AssertLearningSupportEarnings(additionalPayments, learningSupportStart, learningSupportEnd);
    }

    [Then(@"combined learning support earnings are generated from periods (.*) to (.*)")]
    public async Task VerifyCombinedLearningSupportEarnings(TokenisablePeriod learningSupportStart, TokenisablePeriod learningSupportEnd)
    {
        var testData = context.Get<TestData>();
        EarningsApprenticeshipModel? earningsApprenticeshipModel = null;

        await WaitHelper.WaitForIt(() =>
        {
            earningsApprenticeshipModel = earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(context);
            return !testData.IsLearningSupportAdded || earningsApprenticeshipModel.Episodes.GetEpisode(testData).EarningsProfileHistory.Any();
        }, "Failed to find updated earnings entity.");

        var episode = earningsApprenticeshipModel.Episodes.GetEpisode(testData);

        var onProgrammePayments = episode?.AdditionalPayments?
            .Where(x => x.AdditionalPaymentType == AdditionalPaymentType.LearningSupport)
            .Select(x => new LearningSupportPayment(x.AcademicYear, x.DeliveryPeriod, x.Amount, x.AdditionalPaymentType))
            .ToList() ?? [];

        var mathsAndEnglishPayments = episode?.MathsAndEnglishAdditionalPayments?
            .Where(x => x.AdditionalPaymentType == AdditionalPaymentType.LearningSupport)
            .Select(x => new LearningSupportPayment(x.AcademicYear, x.DeliveryPeriod, x.Amount, x.AdditionalPaymentType))
            .ToList() ?? [];

        var combinedPayments = onProgrammePayments.Concat(mathsAndEnglishPayments).ToList();

        testData.EarningsProfileId = episode.EarningsProfile.EarningsProfileId;

        AssertLearningSupportEarnings(combinedPayments, learningSupportStart, learningSupportEnd);
    }

    [Given(@"maths and english learning support earnings are generated from periods (.*) to (.*)")]
    [Then(@"maths and english learning support earnings are generated from periods (.*) to (.*)")]
    public async Task VerifyMathsAndEnglishLearningSupportEarnings(TokenisablePeriod learningSupportStart, TokenisablePeriod learningSupportEnd)
    {
        var testData = context.Get<TestData>();
        EarningsApprenticeshipModel? earningsApprenticeshipModel = null;

        await WaitHelper.WaitForIt(() =>
        {
            earningsApprenticeshipModel = earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(context);
            return !testData.IsLearningSupportAdded || earningsApprenticeshipModel.Episodes.GetEpisode(testData).EarningsProfileHistory.Any();
        }, "Failed to find updated earnings entity.");

        var episode = earningsApprenticeshipModel.Episodes.GetEpisode(testData);

        var additionalPayments = episode?.MathsAndEnglishAdditionalPayments;

        testData.EarningsProfileId = episode.EarningsProfile.EarningsProfileId;

        AssertLearningSupportEarnings(additionalPayments, learningSupportStart, learningSupportEnd);
    }

    [Then(@"no maths and english learning support earnings are generated")]
    public async Task ThenNoMathsAndEnglishLearningSupportEarningsAreGenerated()
    {
        var testData = context.Get<TestData>();
        EarningsApprenticeshipModel? earningsApprenticeshipModel = null;

        await WaitHelper.WaitForIt(() =>
        {
            earningsApprenticeshipModel = earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(context);
            return earningsApprenticeshipModel.Episodes.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent).EarningsProfileHistory.Any();
        }, "Failed to find updated earnings entity.");

        var additionalPayments = earningsApprenticeshipModel
            .Episodes
            .GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)
            ?.MathsAndEnglishAdditionalPayments;

        additionalPayments.Should().NotContain(x => x.AdditionalPaymentType == AdditionalPaymentType.LearningSupport);
    }

    private static void AssertLearningSupportEarnings(List<AdditionalPaymentsModel>? additionalPayments,
        TokenisablePeriod learningSupportStart,
        TokenisablePeriod learningSupportEnd)
    {
        additionalPayments.Should().NotBeNull("No episode found on earnings apprenticeship model");

        var learningSupportPayments = additionalPayments!
            .Where(x => x.AdditionalPaymentType == AdditionalPaymentType.LearningSupport)
            .ToList();

        learningSupportPayments.Should().NotContain(x =>
                new Period(x.AcademicYear, x.DeliveryPeriod).IsBefore(learningSupportStart.Value),
            $"Expected no Learning Support earnings before {learningSupportStart.Value.ToCollectionPeriodString()}");

        learningSupportPayments.Should().NotContain(x =>
                learningSupportEnd.Value.IsBefore(new Period(x.AcademicYear, x.DeliveryPeriod)),
            $"Expected no Learning Support earnings after {learningSupportEnd.Value.ToCollectionPeriodString()}");

        while (learningSupportStart.Value.IsBefore(learningSupportEnd.Value.GetNextPeriod()))
        {
            learningSupportPayments.Should().Contain(x =>
                    x.Amount == 150
                    && x.AcademicYear == learningSupportStart.Value.AcademicYear
                    && x.DeliveryPeriod == learningSupportStart.Value.PeriodValue, $"Expected learning support earning for {learningSupportStart.Value.ToCollectionPeriodString()}");

            learningSupportStart.Value = learningSupportStart.Value.GetNextPeriod();
        }
    }

    private static void AssertLearningSupportEarnings(List<LearningSupportPayment> additionalPayments,
        TokenisablePeriod learningSupportStart,
        TokenisablePeriod learningSupportEnd)
    {
        additionalPayments.Should().NotBeNull("No episode found on earnings apprenticeship model");

        additionalPayments.Should().NotContain(x =>
                new Period(x.AcademicYear, x.DeliveryPeriod).IsBefore(learningSupportStart.Value),
            $"Expected no Learning Support earnings before {learningSupportStart.Value.ToCollectionPeriodString()}");

        additionalPayments.Should().NotContain(x =>
                learningSupportEnd.Value.IsBefore(new Period(x.AcademicYear, x.DeliveryPeriod)),
            $"Expected no Learning Support earnings after {learningSupportEnd.Value.ToCollectionPeriodString()}");

        while (learningSupportStart.Value.IsBefore(learningSupportEnd.Value.GetNextPeriod()))
        {
            additionalPayments.Should().ContainSingle(x =>
                    x.AdditionalPaymentType == AdditionalPaymentType.LearningSupport
                    && x.Amount == 150
                    && x.AcademicYear == learningSupportStart.Value.AcademicYear
                    && x.DeliveryPeriod == learningSupportStart.Value.PeriodValue,
                $"Expected learning support earning for {learningSupportStart.Value.ToCollectionPeriodString()}");

            learningSupportStart.Value = learningSupportStart.Value.GetNextPeriod();
        }
    }

    private record LearningSupportPayment(short AcademicYear, byte DeliveryPeriod, decimal Amount,
        AdditionalPaymentType AdditionalPaymentType);

    private static void AssertLearningSupportEarnings(List<EnglishAndMathsAdditionalPaymentEntity>? additionalPayments,
        TokenisablePeriod learningSupportStart,
        TokenisablePeriod learningSupportEnd)
    {
        additionalPayments.Should().NotBeNull("No episode found on earnings apprenticeship model");

        var learningSupportPayments = additionalPayments!
            .Where(x => x.AdditionalPaymentType == AdditionalPaymentType.LearningSupport)
            .ToList();

        learningSupportPayments.Should().NotContain(x =>
                new Period(x.AcademicYear, x.DeliveryPeriod).IsBefore(learningSupportStart.Value),
            $"Expected no Learning Support earnings before {learningSupportStart.Value.ToCollectionPeriodString()}");

        learningSupportPayments.Should().NotContain(x =>
                learningSupportEnd.Value.IsBefore(new Period(x.AcademicYear, x.DeliveryPeriod)),
            $"Expected no Learning Support earnings after {learningSupportEnd.Value.ToCollectionPeriodString()}");

        while (learningSupportStart.Value.IsBefore(learningSupportEnd.Value.GetNextPeriod()))
        {
            learningSupportPayments.Should().ContainSingle(x =>
                    x.Amount == 150
                    && x.AcademicYear == learningSupportStart.Value.AcademicYear
                    && x.DeliveryPeriod == learningSupportStart.Value.PeriodValue, $"Expected learning support earning for {learningSupportStart.Value.ToCollectionPeriodString()}");

            learningSupportStart.Value = learningSupportStart.Value.GetNextPeriod();
        }
    }

    [Then(@"no learning support earnings are generated")]
    public async Task ThenNoLearningSupportEarningsAreGenerated()
    {
        var testData = context.Get<TestData>();
        EarningsApprenticeshipModel? earningsApprenticeshipModel = null;

        await WaitHelper.WaitForIt(() =>
        {
            earningsApprenticeshipModel = earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(context);
            return earningsApprenticeshipModel.Episodes.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent).EarningsProfileHistory.Any();
        }, "Failed to find updated earnings entity.");

        var additionalPayments = earningsApprenticeshipModel
            .Episodes
            .GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)
            ?.AdditionalPayments;

        additionalPayments.Should().NotContain(x => x.AdditionalPaymentType == AdditionalPaymentType.LearningSupport);
    }

}