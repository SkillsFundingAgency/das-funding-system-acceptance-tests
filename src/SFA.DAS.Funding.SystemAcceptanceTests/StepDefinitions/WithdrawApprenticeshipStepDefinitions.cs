using SFA.DAS.Funding.SystemAcceptanceTests.Support.Builders;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.EarningsDb;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Extensions;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Messaging;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Tokenisation;

namespace SFA.DAS.Funding.SystemAcceptanceTests.StepDefinitions;

[Binding]
internal class WithdrawApprenticeshipStepDefinitions
{
    private readonly ScenarioContext _context;
    private readonly LearningSqlClient _learningSqlClient;
    private readonly EarningsSqlClient _earningsSqlClient;
    public WithdrawApprenticeshipStepDefinitions(
        ScenarioContext context,
        LearningSqlClient apprenticeshipSqlClient,
        EarningsSqlClient earningsSqlClient)
    {
        _context = context;
        _learningSqlClient = apprenticeshipSqlClient;
        _earningsSqlClient = earningsSqlClient;
    }

    [Given(@"the apprenticeship is marked as withdrawn")]
    [When(@"the apprenticeship is marked as withdrawn")]
    [Then(@"the apprenticeship is marked as withdrawn")]
    public async Task ApprenticeshipIsMarkedAsWithdrawn()
    {
        var testData = _context.Get<TestData>();
        Support.Data.Models.LearningDb.Learning? apprenticeship = null;

        await WaitHelper.WaitForIt(() =>
        {
            apprenticeship = _learningSqlClient.GetApprenticeship(testData.LearningKey);

            return apprenticeship.Episodes.GetEpisode
            (testData.CommitmentsApprenticeshipCreatedEvent.ProviderId, testData.LearningKey).WithdrawalDate == testData.LastDayOfLearning;
        }, $"Incorrect LastDayOfLearning found in the Learning db, Episode table.");
    }

    [Given("last day of learning is set to (.*) in learning and earning db")]
    [Then("last day of learning is set to (.*) in learning and earning db")]
    public async Task LastDayOfLearningIsSetToDateInLearningDb(TokenisableDateTime withdrawalDate)
    {
        var testData = _context.Get<TestData>();
        Support.Data.Models.LearningDb.Learning? apprenticeship = null;

        await WaitHelper.WaitForIt(() =>
        {
            apprenticeship = _learningSqlClient.GetApprenticeship(testData.LearningKey);
            var earnings  = _earningsSqlClient.GetApprenticeshipEarningsEntityModel(_context);

            return 
                apprenticeship.Episodes.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent.ProviderId, testData.LearningKey).WithdrawalDate == withdrawalDate.Value && 
                earnings.Episodes.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent).WithdrawalDate == withdrawalDate.Value;
        }, $"LastDayOfLearning did not change to {withdrawalDate} in learning db episode table");
    }

    [Given("earnings are recalculated")]
    [When("earnings are recalculated")]
    [Then("earnings are recalculated")]
    public async Task EarningsAreRecalculated()
    {
        var testData = _context.Get<TestData>();
        await _context.ReceiveEarningsRecalculatedEvent(testData.LearningKey);
    }

    [Given("the expected number of earnings instalments after withdrawal are (.*)")]
    [When("the expected number of earnings instalments after withdrawal are (.*)")]
    [Then("the expected number of earnings instalments after withdrawal are (.*)")]
    [Then("there are (.*) on-programme earnings instalments")]
    public void ExpectedNumberOfEarningsInstalmentsAfterWithdrawalIs(int expectedInstalmentsNumber)
    {
        var testData = _context.Get<TestData>();

        var earnings = _earningsSqlClient.GetApprenticeshipEarningsEntityModel(_context);

        var actualInstalmentsNumber = earnings.Episodes
            .GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)?
            .EarningsProfile?.Instalments?
            .Where(x => x.Type.Contains("Regular"))
            .Count() ?? 0;

        Assert.AreEqual(expectedInstalmentsNumber, actualInstalmentsNumber, "Unexpected number of instalments after withdrawal has been recorded in earnings db!");
    }

    [When("the earnings after the delivery period (.*) and academic year (.*) are soft deleted")]
    [Then("the earnings after the delivery period (.*) and academic year (.*) are soft deleted")]
    public void EarningsAfterTheDeliveryPeriodAndAcademicYearAreSoftDeleted(string deliveryPeriod, TokenisableAcademicYear academicYear)
    {
        var testData = _context.Get<TestData>();

        var earnings = _earningsSqlClient.GetApprenticeshipEarningsEntityModel(_context);

        if (deliveryPeriod != "null")
        {
            bool isValidEarningInDb = earnings?.Episodes?.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)?.EarningsProfile?.Instalments?
               .All(i => i.AcademicYear < academicYear.Value
               || (i.AcademicYear == academicYear.Value && i.DeliveryPeriod <= Convert.ToInt16(deliveryPeriod))) ?? true;

            Assert.IsTrue(isValidEarningInDb, $"Some instalments have a delivery period > {deliveryPeriod} and academic year > {academicYear} in earnings db.");
        }
    }

    [Given("Learning withdrawal date is recorded on (.*)")]
    [When("Learning withdrawal date is recorded on (.*)")]
    public void LearningWithdrawalDateIsRecordedOn(TokenisableDateTime? withdrawalDate)
    {
        var testData = _context.Get<TestData>();
        var learnerDataBuilder = testData.GetLearnerDataBuilder();
        learnerDataBuilder.WithWithdrawalDate(withdrawalDate.Value);

        testData.LastDayOfLearning = withdrawalDate.Value;
    }

    [Given("Learning withdrawal date is removed")]
    [When("Learning withdrawal date is removed")]
    public void LearningWithdrawalDateIsRemoved()
    {
        var testData = _context.Get<TestData>();
        var learnerDataBuilder = testData.GetLearnerDataBuilder();
        learnerDataBuilder.WithWithdrawalDate(null);

        testData.LastDayOfLearning = null;
    }

    [Given("Learning withdrawal reason is recorded as (.*)")]
    [When("Learning withdrawal reason is recorded as (.*)")]
    public void LearningWithdrawalReasonIsRecordedAs(string withdrawalReasonCode)
    {
        var testData = _context.Get<TestData>();
        var learnerDataBuilder = testData.GetLearnerDataBuilder();
        learnerDataBuilder.WithWithdrawalReasonCode(withdrawalReasonCode.ToWithdrawalReasonCode());
    }

}
