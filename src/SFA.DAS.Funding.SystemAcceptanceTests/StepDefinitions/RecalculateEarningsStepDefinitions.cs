using Newtonsoft.Json;
using SFA.DAS.Funding.SystemAcceptanceTests.Infrastructure.Messages;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.EarningsDb;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Extensions;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Messaging;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Tokenisation;

namespace SFA.DAS.Funding.SystemAcceptanceTests.StepDefinitions;

[Binding]
public class RecalculateEarningsStepDefinitions
{
    private readonly ScenarioContext _context;
    private readonly EarningsSqlClient _earningsEntitySqlClient;
    private readonly LearningInnerApiHelper _learningInnerApiHelper;

    public RecalculateEarningsStepDefinitions(
        ScenarioContext context, 
        EarningsSqlClient earningsSqlClient,
        LearningInnerApiHelper learningInnerApiHelper)
    {
        _context = context;
        _earningsEntitySqlClient = earningsSqlClient;
        _learningInnerApiHelper = learningInnerApiHelper;
    }

    [Given(@"the total price is above or below or at the funding band maximum")]
    public void TotalPriceIsBelowOrAtTheFundingBandMaximum()
    {
    }

    [Given(@"a price change request was sent on (.*)")]
    public void PriceChangeRequestWasSentOn(TokenisableDateTime effectiveFromDate)
    {
        var testData = _context.Get<TestData>();
        testData.PriceChangeEffectiveFrom = effectiveFromDate.Value;
    }

    [Given(@"the price change request has an approval date of (.*) with a new total (.*)")]
    public void PriceChangeRequestHasAnApprovalDateOfWithANewTotal(TokenisableDateTime approvedDate, decimal newTotalPrice)
    {
        var testData = _context.Get<TestData>();
        testData.PriceChangeApprovedDate = approvedDate.Value;
        testData.NewTrainingPrice = newTotalPrice * 0.8m;
        testData.NewAssessmentPrice = newTotalPrice * 0.2m;
    }

    [Given(@"a start date change request was sent with an approval date of (.*) with a new start date of (.*) and end date of (.*)")]
    public void StartDateChangeRequestWasSentWithAnApprovalDateAndNewStartDate(TokenisableDateTime approvedDate, TokenisableDateTime newStartDate, TokenisableDateTime newEndDate)
    {
        var testData = _context.Get<TestData>();
        testData.StartDateChangeApprovedDate = approvedDate.Value;
        testData.NewStartDate = newStartDate.Value;
        testData.NewEndDate = newEndDate.Value;
    }

    [Given(@"funding band max (.*) is determined for the training code")]
    public void GivenFundingBandMaxIsDeterminedForTheTrainingCode(decimal fundingBandMax)
    {
        var testData = _context.Get<TestData>();
        testData.FundingBandMax = fundingBandMax;
    }


    [When(@"the price change is approved")]
    public async Task PriceChangeIsApproved()
    {
        var testData = _context.Get<TestData>();

        await _learningInnerApiHelper.CreatePriceChangeRequest(_context, testData.NewTrainingPrice, testData.NewAssessmentPrice, testData.PriceChangeEffectiveFrom);
        await _learningInnerApiHelper.ApprovePendingPriceChangeRequest(_context, testData.NewTrainingPrice, testData.NewAssessmentPrice, testData.PriceChangeApprovedDate);
    }

    [When(@"the start date change is approved")]
    public async Task StartDateChangeIsApproved()
    {
        var testData = _context.Get<TestData>();
        var startDateChangedEvent = ApprenticeshipStartDateChangedEventHelper.CreateStartDateChangedMessageWithCustomValues(_context, testData.NewStartDate, testData.NewEndDate, testData.StartDateChangeApprovedDate);
        await ApprenticeshipStartDateChangedEventHelper.PublishApprenticeshipStartDateChangedEvent(startDateChangedEvent);
    }

    [Then(@"the earnings are recalculated based on the new instalment amount of (.*) from (.*) and (.*)")]
    public async Task EarningsAreRecalculatedBasedOnTheNewInstalmentAmountOfFromAnd(decimal newInstalmentAmount, int deliveryPeriod, string academicYearString)
    {
        var testData = _context.Get<TestData>();
        var academicYear = TableExtensions.GetAcademicYear(academicYearString);

        await _context.ReceiveEarningsRecalculatedEvent(testData.LearningKey);

        testData.ApprenticeshipEarningsRecalculatedEvent!.DeliveryPeriods
            .Where(dp => dp.AcademicYear == Convert.ToInt16(academicYear) && dp.Period >= deliveryPeriod)
            .Should().AllSatisfy(p => p.LearningAmount.Should().Be(newInstalmentAmount));
        testData.ApprenticeshipEarningsRecalculatedEvent!.DeliveryPeriods
            .Where(dp => dp.AcademicYear > Convert.ToInt16(academicYear))
            .Should().AllSatisfy(p => p.LearningAmount.Should().Be(newInstalmentAmount));
    }

    [Then(@"the earnings are recalculated based on the new expected earnings (.*)")]
    public async Task EarningsAreRecalculatedBasedOnTheNewExpectedEarnings(decimal newInstalmentAmount)
    {
        var testData = _context.Get<TestData>();

        await _context.ReceiveEarningsRecalculatedEvent(testData.LearningKey);

        var deliveryPeriods = testData.ApprenticeshipEarningsRecalculatedEvent.DeliveryPeriods;

        for (var i = 0; i < deliveryPeriods.Count; i++)
        {
            Assert.AreEqual(deliveryPeriods[i].LearningAmount, newInstalmentAmount, $"Expected new instalment amount to be {newInstalmentAmount} but found {deliveryPeriods[i].LearningAmount}");
        }
    }

    [Then(@"the AgreedPrice on the earnings entity is updated to (.*)")]
    public void AgreedPriceOnTheEarningsEntityIsUpdated(decimal agreedPrice)
    {
        var apprenticeshipEntity = _earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(_context);

        Assert.AreEqual(agreedPrice, apprenticeshipEntity.Episodes.MaxBy(x => x.Prices.MaxBy(y => y.StartDate).StartDate).Prices.MaxBy(x => x.StartDate).AgreedPrice);
    }

    /// <summary>
    /// Earnings record "not payable" as FurtherApprovalNeeded on the apprenticeship episode: set while a change awaits
    /// employer approval, cleared once it is approved
    /// </summary>
    [Given(@"^the apprenticeship earnings are marked as (not payable|payable)$")]
    [When(@"^the apprenticeship earnings are marked as (not payable|payable)$")]
    [Then(@"^the apprenticeship earnings are marked as (not payable|payable)$")]
    public async Task ApprenticeshipEarningsAreMarkedAsPayableOrNotPayable(string payableState)
    {
        var expectFurtherApprovalNeeded = payableState == "not payable";

        await WaitHelper.WaitForIt(() =>
        {
            var apprenticeshipEntity = _earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(_context);
            var latestEpisode = apprenticeshipEntity?.Episodes?.MaxBy(x => x.Prices.MaxBy(y => y.StartDate)!.StartDate);

            return latestEpisode != null && latestEpisode.FurtherApprovalNeeded == expectFurtherApprovalNeeded;
        }, $"Expected the apprenticeship earnings to be marked as {payableState} (FurtherApprovalNeeded = {expectFurtherApprovalNeeded}) in the earnings db");
    }

    [Then(@"the ActualStartDate (.*) and PlannedEndDate (.*) are updated on earnings entity")]
    public void ActualStartDateAndPlannedEndDateAreUpdatedOnEarningsEntity(TokenisableDateTime startDate, TokenisableDateTime endDate)
    {
        var apprenticeshipEntity = _earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(_context);

        Assert.IsNotNull(apprenticeshipEntity);
        Assert.AreEqual(startDate.Value, apprenticeshipEntity.Episodes.MinBy(x => x.Prices.MinBy(y => y.StartDate).StartDate).Prices.MinBy(x => x.StartDate).StartDate);
        Assert.AreEqual(endDate.Value, apprenticeshipEntity.Episodes.MaxBy(x => x.Prices.MaxBy(y => y.StartDate).StartDate).Prices.MaxBy(x => x.StartDate)?.EndDate);
    }


    [Then(@"old and new earnings maintain their initial Profile Id")]
    public void OldEarningsMaintainTheirInitialProfileId()
    {
        var testData = _context.Get<TestData>();
        var earningsApprenticeshipModel = _earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(_context);

        Assert.AreEqual(testData.InitialEarningsProfileId, earningsApprenticeshipModel.Episodes.MaxBy(x => x.Prices.MaxBy(y => y.StartDate).StartDate)
            .EarningsProfileHistory.FirstOrDefault().EarningsProfileId, "EarningsProfileId in EarningsProfileHistory table does not match the initial EarningsProfileId");
        
        Assert.AreEqual(testData.InitialEarningsProfileId, earningsApprenticeshipModel.Episodes.MaxBy(x => x.Prices.MaxBy(y => y.StartDate).StartDate).EarningsProfile.EarningsProfileId, "EarningsProfileId has changed post earnings recalculation");
    }

    [Then(@"earnings prior to (.*) and (.*) are frozen with (.*)")]
    public void EarningsPriorToAndAreFrozenWith(int delivery_period, string academicYearString, double oldInstalmentAmount)
    {
        var academicYear = TableExtensions.GetAcademicYear(academicYearString);

        var earningsApprenticeshipModel = _earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(_context);

        var newEarningsProfile = earningsApprenticeshipModel.Episodes.MaxBy(x => x.Prices.MaxBy(y => y.StartDate).StartDate).EarningsProfile.Instalments;

        for (int i = 1; i < delivery_period; i++)
        {
            var instalment =
                newEarningsProfile.Single(x => x.AcademicYear.ToString() == academicYear && x.DeliveryPeriod == i);

            Assert.AreEqual(oldInstalmentAmount, instalment.Amount, $"Earning prior to DeliveryPeriod {delivery_period} " +
                                                                               $" are not frozen. Expected Amount for Delivery Period: {instalment.DeliveryPeriod} and AcademicYear: " +
                                                                               $" {instalment.AcademicYear} to be {oldInstalmentAmount} but was {instalment.Amount}");
        }
    }

    [Then(@"the history of old earnings is maintained with (.*)")]
    public async Task HistoryOfOldEarningsIsMaintained(double old_instalment_amount)
    {
        List<Support.Messaging.Instalment>? historicalInstalments = null;
        await WaitHelper.WaitForIt(() =>
        {
            var earningsApprenticeshipModel = _earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(_context);

            var historicalInstalmentsString = earningsApprenticeshipModel?.Episodes.MaxBy(x => x.Prices.MaxBy(y => y.StartDate)?.StartDate)?
            .EarningsProfileHistory
            .OrderBy(h => h.CreatedOn)
            .FirstOrDefault()?.State;

            if (string.IsNullOrWhiteSpace(historicalInstalmentsString))
            {
                return false;
            }

            historicalInstalments = JsonConvert.DeserializeObject<Support.Messaging.EarningsProfileUpdatedEvent>(historicalInstalmentsString)?.Instalments;
            return historicalInstalments != null;
        }, "Failed to find installments in Earnings Profile History");

        foreach (var instalment in historicalInstalments!)
        {
            Assert.AreEqual(old_instalment_amount, instalment.Amount, $"Expected historical earnings amount to be {old_instalment_amount}, but was {instalment.Amount}");
        }
    }


    [Then("an end date changed event is published to approvals with end date (.*)")]
    public async Task EndDateChangedEventIsPublishedToApprovals(TokenisableDateTime endDate)
    {
        var testData = _context.Get<TestData>();

        await _context.ReceiveEndDateChangedEvent(testData.LearningKey);

        Assert.AreEqual(testData.EndDateChangedEvent.PlannedEndDate.Date, endDate.Value, "Unexpected planned end found!");
        Assert.AreEqual(testData.EndDateChangedEvent.ApprovalsApprenticeshipId, testData.CommitmentsApprenticeshipCreatedEvent.ApprenticeshipId, "Unexpected ApprenticeshipId found!" );
    }

    [Then("an approved learning updated event is published to approvals")]
    public async Task ThenAnApprovedLearningUpdatedEventIsPublishedToApprovals()
    {
        var testData = _context.Get<TestData>();

        await _context.ReceiveApprovedLearningUpdatedEvent(testData.LearningKey);

        testData.ApprovedLearningUpdatedEvent.Should().NotBeNull();
        testData.ApprovedLearningUpdatedEvent.LearningKey.Should().Be(testData.LearningKey);
        testData.ApprovedLearningUpdatedEvent.ApprenticeshipId.Should().Be(testData.CommitmentsApprenticeshipCreatedEvent.ApprenticeshipId);
    }

    [Then("calculate {int} unapproved earnings for programme aim with amount {decimal}")]
    public void ThenCalculateUnapprovedEarningsForProgrammeAimWithAmount(int numberOfInstalments, decimal amount)
    {
        var testData = _context.Get<TestData>();

        var learnerData = testData.LearnerData;

        if (String.Equals(Configurator.EnvironmentName, "PP", StringComparison.OrdinalIgnoreCase) || String.Equals(Configurator.EnvironmentName, "PREPROD", StringComparison.OrdinalIgnoreCase)) 
        { 
            return; 
        }

        var earningsData = _earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(_context);

        var instalments = earningsData.Episodes.GetEpisode(testData.Ukprn, learnerData.Delivery.OnProgramme.First().StandardCode.ToString()).EarningsProfile.Instalments;

        Assert.AreEqual(numberOfInstalments, instalments.Count, 
            $"Expected {numberOfInstalments} unapproved earnings but found {instalments.Count}");

        Assert.AreEqual(amount, instalments.First().Amount,
            $"Expected first unapproved earning amount to be {amount} but found {instalments.First().Amount}");
    }

    [Given("a withhold payments for learning event is published")]
    [When("a withhold payments for learning event is published")]
    [Then("a withhold payments for learning event is published")]
    public async Task ThenAWithholdPaymentsForLearningEventIsPublished()
    {
        var testData = _context.Get<TestData>();

        await WaitHelper.WaitForIt(() =>
        {
            var matchingEvent = MultipleEndpointSafeMessageHandler<WithholdPaymentsForLearningEvent>.GetMessage(
                x => x.LearningKey == testData.LearningKey
                     && x.UKPRN == testData.CommitmentsApprenticeshipCreatedEvent.ProviderId
                     && x.ULN == long.Parse(testData.Uln)
                     && x.CourseCode == testData.CommitmentsApprenticeshipCreatedEvent.TrainingCode
                     && x.LearningAimReference == "ZPROG001");

            return matchingEvent != null;
        }, "Failed to find published Withhold Payments For Learning Event");
    }

    [Then("no earnings are calculated for the apprenticeship with training code (.*)")]
    public async Task ThenNoEarningsAreCalculatedForTheApprenticeshipWithTrainingCode(int trainingCode)
    {
        var testData = _context.Get<TestData>();

        await WaitHelper.WaitForUnexpected(() =>
        {
            return _earningsEntitySqlClient.EarningsExistForTrainingCode(testData.Uln, trainingCode);
        }, $"Unexpected earnings found for ULN {testData.Uln} with training code {trainingCode}.");
    }

    [Given("an earning profile is created")]
    public void CaptureEarningProfileId()
    {
        var testData = _context.Get<TestData>();
        var earningsApprenticeshipModel = _earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(_context);

        testData.InitialEarningsProfileId = earningsApprenticeshipModel!.Episodes.MaxBy(x => x.Prices.MaxBy(y => y.StartDate)!.StartDate)!.EarningsProfile.EarningsProfileId;

    }

    [Then("the earning profile has not changed")]
    public void EarningProfileIdHasNotChanged()
    {
        var testData = _context.Get<TestData>();
        var earningsApprenticeshipModel = _earningsEntitySqlClient.GetApprenticeshipEarningsEntityModel(_context);
        var currentEarningsProfileId = earningsApprenticeshipModel!.Episodes.MaxBy(x => x.Prices.MaxBy(y => y.StartDate)!.StartDate)!.EarningsProfile.EarningsProfileId;
        testData.InitialEarningsProfileId.Should().Be(currentEarningsProfileId, "EarningsProfileId has unexpectedly changed");
    }


    static int CalculateMonthsDifference(DateTime endDate, DateTime startDate)
    {
        int monthsDifference = (endDate.Year - startDate.Year) * 12 + endDate.Month - startDate.Month;

        if (endDate.Day < startDate.Day) monthsDifference--;

        return monthsDifference;
    }
}