using SFA.DAS.Funding.SystemAcceptanceTests.Infrastructure.Configuration;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Dates;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Tokenisation;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using System.Globalization;

namespace SFA.DAS.Funding.SystemAcceptanceTests.StepDefinitions.Apprenticeship;

[Binding]
public class ApprenticeshipEarningsToPaymentsStepDefinitions(ScenarioContext context, LearningSqlClient learningSqlClient)
{
    [Given("the {word} earnings event is sent to payments")]
    [Then("the {word} earnings event is sent to payments")]
    [When("the {word} earnings event is sent to payments")]
    public async Task ThenSendTheApprovedEarningsToPayments(string learningType)
    {
        var testData = context.Get<TestData>();

        var normalizedLearningType = NormalizeLearningType(learningType);
        var growthAndSkillsPaymentsEvent = await GetGrowthAndSkillsPaymentsEvent(testData, normalizedLearningType);

        switch (normalizedLearningType)
        {
            case CourseType.Apprenticeship:
                testData.ApprenticeshipGrowthAndSkillsPaymentsEvent = growthAndSkillsPaymentsEvent;
                break;
            case CourseType.FunctionalSkill:
                testData.MathsAndEnglishGrowthAndSkillsPaymentsEvent = growthAndSkillsPaymentsEvent;
                break;
            case CourseType.ShortCourse:
                testData.ShortCourseGrowthAndSkillsPaymentsEvent = growthAndSkillsPaymentsEvent;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(learningType), learningType,
                    "Supported values are apprenticeship, shortcourse and functionalskill");
        }
    }

    [Then("no further {word} earnings event is sent to payments")]
    public async Task ThenNoFurtherEarningsEventIsSentToPayments(string learningType)
    {
        var testData = context.Get<TestData>();
        var courseType = NormalizeLearningType(learningType);

        Guid? learnerKey = null;
        await WaitHelper.WaitForIt(() =>
        {
            learnerKey = learningSqlClient.TryGetApprenticeshipByUln(testData.Uln)?.Learner?.Key;
            return learnerKey != null;
        }, "Failed to find the expected learner in learning DB");

        await WaitHelper.WaitForUnexpected(() =>
            GrowthAndSkillsPaymentsRecalculatedEventHandler.GetMessage(x =>
                x.Command.Learner.LearnerKey == learnerKey &&
                x.Command.Training.CourseType == courseType) != null,
            $"Unexpected growth and skills payments recalculated event found for learner key {learnerKey} and course type {courseType}");
    }

    [Then("send the (.*) approved earnings to payments")]
    public async Task ThenSendTheApprovedEarningsToPayments(string learningType, Table table)
    {
        await ThenSendTheApprovedEarningsToPayments(learningType);

        await AssertCapturedEventWithRetry(learningType, growthAndSkillsPaymentsEvent =>
        {
            var periods = GetPaymentsPeriods(growthAndSkillsPaymentsEvent);

            periods.Count.Should().Be(table.Rows.Count,
                "expected number of payments periods should match expected rows");

            table.Rows.All(row =>
            {
                var expectedDeliveryPeriod = int.Parse(GetCellValue(row, "deliveryPeriod"), CultureInfo.InvariantCulture);
                var expectedAmount = decimal.Parse(GetCellValue(row, "amount"), CultureInfo.InvariantCulture);
                var expectedTypes = GetExpectedTypeAliases(GetCellValue(row, "type"));

                return periods.Any(period =>
                    period.DeliveryPeriod == expectedDeliveryPeriod &&
                    expectedTypes.Contains(period.EarningType, StringComparer.OrdinalIgnoreCase) &&
                    period.Amount == expectedAmount);
            }).Should().BeTrue("expected payments periods should match expected values");
        });
    }

    [Then("the {word} incentive earning {word} sent to payments for provider & employer")]
    public async Task ThenTheIncentiveEarningIsSentToPaymentsForProviderAndEmployer(string incentiveEarningNumber, string outcome)
    {
        var incentiveExpected = outcome == "is";

        await AssertCapturedEventWithRetry("apprenticeship", growthAndSkillsPaymentsEvent =>
        {
            var periods = GetPaymentsPeriods(growthAndSkillsPaymentsEvent);

            HasIncentivePeriod(periods, incentiveEarningNumber, "provider")
                .Should().Be(incentiveExpected, $"{incentiveEarningNumber} provider incentive payment event should {(incentiveExpected ? "exist" : "not exist")}");

            HasIncentivePeriod(periods, incentiveEarningNumber, "employer")
                .Should().Be(incentiveExpected, $"{incentiveEarningNumber} employer incentive payment event should {(incentiveExpected ? "exist" : "not exist")}");
        });
    }

    [Then("the {word} incentive earning {word} sent to payments for employer")]
    public async Task ThenTheIncentiveEarningIsSentToPaymentsForEmployer(string incentiveEarningNumber, string outcome)
    {
        var incentiveExpected = outcome == "is";

        await AssertCapturedEventWithRetry("apprenticeship", growthAndSkillsPaymentsEvent =>
        {
            var periods = GetPaymentsPeriods(growthAndSkillsPaymentsEvent);

            HasIncentivePeriod(periods, incentiveEarningNumber, "employer")
                .Should().Be(incentiveExpected, $"{incentiveEarningNumber} employer incentive payment event should {(incentiveExpected ? "exist" : "not exist")}");
        });
    }

    [Then("no incentive earning is sent to payments for provider & employer")]
    public async Task ThenNoIncentiveEarningIsSentToPaymentsForProviderAndEmployer()
    {
        await AssertCapturedEventWithRetry("apprenticeship", growthAndSkillsPaymentsEvent =>
        {
            var periods = GetPaymentsPeriods(growthAndSkillsPaymentsEvent);

            periods.Any(x => x.EarningType.ToString().Contains("ProviderIncentive", StringComparison.OrdinalIgnoreCase))
                .Should().BeFalse("no provider incentive payment events should be present");

            periods.Any(x => x.EarningType.ToString().Contains("EmployerIncentive", StringComparison.OrdinalIgnoreCase))
                .Should().BeFalse("no employer incentive payment events should be present");
        });
    }

    [Then("(.*) learning support earnings are sent to payments from periods (.*) to (.*)")]
    [When("(.*) learning support earnings are sent to payments from periods (.*) to (.*)")]
    public async Task ThenLearningSupportEarningsAreSentToPaymentsFromPeriods(string learningType, TokenisablePeriod learningSupportStart, TokenisablePeriod learningSupportEnd)
    {
        var startPeriod = learningSupportStart.Value;
        var endPeriod = learningSupportEnd.Value;

        await AssertCapturedEventWithRetry(learningType, growthAndSkillsPaymentsEvent =>
        {
            var periods = GetPaymentsPeriods(growthAndSkillsPaymentsEvent);

            var learningSupportPeriods = periods
                .Where(x => x.EarningType.Contains("LearningSupport", StringComparison.OrdinalIgnoreCase))
                .Select(x => new Period(
                    x.AcademicYear,
                    x.DeliveryPeriod))
                .ToList();

            learningSupportPeriods.Should().NotBeEmpty("expected learning support earnings to be sent to payments");

            learningSupportPeriods.Should().NotContain(x =>
                    x.IsBefore(startPeriod),
                $"Expected no Learning Support payment earnings before {startPeriod.ToCollectionPeriodString()}");

            learningSupportPeriods.Should().NotContain(x =>
                    endPeriod.IsBefore(x),
                $"Expected no Learning Support payment earnings after {endPeriod.ToCollectionPeriodString()}");

            // Use a local cursor so each retry attempt starts from the beginning of the range
            var current = startPeriod;
            while (current.IsBefore(endPeriod.GetNextPeriod()))
            {
                learningSupportPeriods.Should().ContainSingle(x =>
                    x.AcademicYear == current.AcademicYear &&
                    x.PeriodValue == current.PeriodValue,
                    $"Expected a single Learning Support payment earning for {current.ToCollectionPeriodString()}");

                current = current.GetNextPeriod();
            }
        });
    }

    /// <summary>
    /// Asserts the on-programme (EarningType.Learning) instalments in the captured payments event.
    /// Accepts one range ("currentAY-R01 to currentAY-R09") or several joined by " and "
    /// ("currentAY-R01 to currentAY-R05 and currentAY-R08 to nextAY-R12") for gaps such as a break in learning.
    /// Each period in the ranges must have exactly one on-programme instalment, and there must be none outside them.
    /// </summary>
    [Given("(.*) on-programme earnings are sent to payments from periods (.*)")]
    [Then("(.*) on-programme earnings are sent to payments from periods (.*)")]
    [When("(.*) on-programme earnings are sent to payments from periods (.*)")]
    public async Task ThenOnProgrammeEarningsAreSentToPaymentsFromPeriods(string learningType, string periodRanges)
        => await AssertOnProgrammeEarningsSentToPayments(learningType, periodRanges, expectedAmount: null);

    /// <summary>
    /// As above, and every on-programme instalment in the ranges must also be of the given amount (compared to 2dp)
    /// </summary>
    [Given("(.*) on-programme earnings of (.*) are sent to payments from periods (.*)")]
    [Then("(.*) on-programme earnings of (.*) are sent to payments from periods (.*)")]
    [When("(.*) on-programme earnings of (.*) are sent to payments from periods (.*)")]
    public async Task ThenOnProgrammeEarningsOfAmountAreSentToPaymentsFromPeriods(string learningType, decimal amount, string periodRanges)
        => await AssertOnProgrammeEarningsSentToPayments(learningType, periodRanges, amount);

    private async Task AssertOnProgrammeEarningsSentToPayments(string learningType, string periodRanges, decimal? expectedAmount)
    {
        var expectedPeriods = new List<Period>();
        foreach (var range in periodRanges.Split(" and ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var bounds = range.Split(" to ", StringSplitOptions.TrimEntries);
            if (bounds.Length != 2)
                throw new ArgumentException($"Invalid period range '{range}'. Expected format '<start> to <end>', e.g. 'currentAY-R01 to currentAY-R09'.");

            var current = TokenisablePeriod.FromString(bounds[0]).Value;
            var endPeriod = TokenisablePeriod.FromString(bounds[1]).Value;
            while (current.IsBefore(endPeriod.GetNextPeriod()))
            {
                expectedPeriods.Add(current);
                current = current.GetNextPeriod();
            }
        }

        await AssertCapturedEventWithRetry(learningType, growthAndSkillsPaymentsEvent =>
        {
            var periods = GetPaymentsPeriods(growthAndSkillsPaymentsEvent);

            // Exact match: "LearningSupport" also contains "Learning"
            var onProgrammePeriods = periods
                .Where(x => x.EarningType.Equals("Learning", StringComparison.OrdinalIgnoreCase))
                .Select(x => new Period(
                    x.AcademicYear,
                    x.DeliveryPeriod))
                .ToList();

            onProgrammePeriods.Should().NotBeEmpty("expected on-programme earnings to be sent to payments");

            foreach (var expected in expectedPeriods)
            {
                onProgrammePeriods.Should().ContainSingle(x =>
                    x.AcademicYear == expected.AcademicYear &&
                    x.PeriodValue == expected.PeriodValue,
                    $"Expected a single on-programme payment earning for {expected.ToCollectionPeriodString()}");
            }

            var unexpected = onProgrammePeriods
                .Where(x => !expectedPeriods.Any(e => e.AcademicYear == x.AcademicYear && e.PeriodValue == x.PeriodValue))
                .Select(x => x.ToCollectionPeriodString())
                .ToList();

            unexpected.Should().BeEmpty($"expected on-programme payment earnings only in periods {periodRanges}");

            if (expectedAmount.HasValue)
            {
                var wrongAmounts = periods
                    .Where(x => x.EarningType.Equals("Learning", StringComparison.OrdinalIgnoreCase)
                                && Math.Round(x.Amount, 2) != Math.Round(expectedAmount.Value, 2))
                    .Select(x => $"{new Period(x.AcademicYear, x.DeliveryPeriod).ToCollectionPeriodString()}: {x.Amount}")
                    .ToList();

                wrongAmounts.Should().BeEmpty($"expected every on-programme payment earning to be {expectedAmount.Value}");
            }
        });
    }

    [Then("no {word} learning support earnings are sent to payments")]
    public async Task ThenNoLearningSupportApprovedEarningsAreSentToPayments(string learningType)
    {
        await AssertCapturedEventWithRetry(learningType, growthAndSkillsPaymentsEvent =>
        {
            var periods = GetPaymentsPeriods(growthAndSkillsPaymentsEvent);

            periods.Any(x => x.EarningType.Contains("LearningSupport", StringComparison.OrdinalIgnoreCase))
                .Should().BeFalse("no learning support payment earnings should be present");
        });
    }

    [Then("the {word} earnings to payments event has no instalments")]
    public async Task ThenNoEarningsAreSentToPayments(string learningType)
    {
        await AssertCapturedEventWithRetry(learningType, growthAndSkillsPaymentsEvent =>
        {
            var periods = GetPaymentsPeriods(growthAndSkillsPaymentsEvent);

            periods.Should().BeEmpty("expected no apprenticeship earnings periods to be sent to payments");
        });
    }

    [Then("the {word} earnings to payments event has no instalments after the delivery period {word} and academic year {word}")]
    [When("the {word} earnings to payments event has no instalments after the delivery period {word} and academic year {word}")]
    public async Task ThenEarningsToPaymentsEventHasNoInstalmentsAfterPeriod(string learningType, string deliveryPeriod, string academicYear)
    {
        await AssertCapturedEventWithRetry(learningType, growthAndSkillsPaymentsEvent =>
        {
            var periods = GetPaymentsPeriods(growthAndSkillsPaymentsEvent);

            if (deliveryPeriod.Equals("null", StringComparison.OrdinalIgnoreCase))
            {
                periods.Should().BeEmpty("expected no instalments in payments event when withdrawal happens from the start of learning");
                return;
            }

            var expectedDeliveryPeriod = Convert.ToByte(deliveryPeriod, CultureInfo.InvariantCulture);
            var expectedAcademicYear = Convert.ToInt16(academicYear, CultureInfo.InvariantCulture);

            periods.Should().OnlyContain(period =>
                    period.AcademicYear < expectedAcademicYear ||
                    (period.AcademicYear == expectedAcademicYear && period.DeliveryPeriod <= expectedDeliveryPeriod),
                $"expected no earnings periods after delivery period {expectedDeliveryPeriod} in academic year {expectedAcademicYear} in the payments event");
        });
    }

    [Then("the EnglishAndMaths and on programme earnings to payments events have different learning key and earning version")]
    public void ThenEnglishAndMathsAndOnProgrammeEventsHaveDifferentLearningKeyAndEarningVersion()
    {
        var testData = context.Get<TestData>();

        var onProgrammeEvent = testData.ApprenticeshipGrowthAndSkillsPaymentsEvent
            ?? throw new InvalidOperationException("On programme payments event has not been captured. Call 'the apprenticeship earnings event is sent to payments' first.");

        var englishAndMathsEvent = testData.MathsAndEnglishGrowthAndSkillsPaymentsEvent
            ?? throw new InvalidOperationException("EnglishAndMaths payments event has not been captured. Call 'the functionalSkill earnings event is sent to payments' first.");


        englishAndMathsEvent.Command.Training.LearningKey
            .Should().NotBe(onProgrammeEvent.Command.Training.LearningKey,
                "EnglishAndMaths and on programme events should have different LearningKey values");

        englishAndMathsEvent.Command.EarningsId
            .Should().NotBe(onProgrammeEvent.Command.EarningsId,
                "EnglishAndMaths and on programme events should have different EarningsId'svalues");
    }

    /// <summary>
    /// Runs the assertion against the captured payments event. If it fails, a newer event for the same
    /// learner and course type may still be on its way (e.g. after a resubmission the first, stale event
    /// can be captured before the recalculated one arrives). So keep picking up newer events and
    /// re-asserting until it passes or EventWaitTimeInSeconds elapses; then the last failure is reported.
    /// </summary>
    private async Task AssertCapturedEventWithRetry(string learningType, Action<GrowthAndSkillsPaymentsRecalculatedEvent> assertion)
    {
        var testData = context.Get<TestData>();
        var courseType = NormalizeLearningType(learningType);
        var endTime = DateTime.Now.AddSeconds(Configurator.GetConfiguration().EventWaitTimeInSeconds);

        while (true)
        {
            var growthAndSkillsPaymentsEvent = GetCapturedGrowthAndSkillsPaymentsEvent(learningType, testData);

            try
            {
                assertion(growthAndSkillsPaymentsEvent);
                return;
            }
            catch (Exception) when (DateTime.Now < endTime)
            {
                // Swallow and retry with a newer event, if one arrives before the timeout
            }

            await Task.Delay(TimeSpan.FromMilliseconds(500));

            var learnerKey = growthAndSkillsPaymentsEvent.Command.Learner.LearnerKey;
            var newerEvent = GrowthAndSkillsPaymentsRecalculatedEventHandler
                .GetMessage(x => x.Command.Learner.LearnerKey == learnerKey &&
                                 x.Command.Training.CourseType == courseType);

            if (newerEvent != null)
            {
                SetCapturedGrowthAndSkillsPaymentsEvent(courseType, testData, newerEvent);
            }
        }
    }

    private static void SetCapturedGrowthAndSkillsPaymentsEvent(CourseType courseType, TestData testData, GrowthAndSkillsPaymentsRecalculatedEvent growthAndSkillsPaymentsEvent)
    {
        switch (courseType)
        {
            case CourseType.Apprenticeship:
                testData.ApprenticeshipGrowthAndSkillsPaymentsEvent = growthAndSkillsPaymentsEvent;
                break;
            case CourseType.FunctionalSkill:
                testData.MathsAndEnglishGrowthAndSkillsPaymentsEvent = growthAndSkillsPaymentsEvent;
                break;
            case CourseType.ShortCourse:
                testData.ShortCourseGrowthAndSkillsPaymentsEvent = growthAndSkillsPaymentsEvent;
                break;
        }
    }

    private static string GetCellValue(DataTableRow row, params string[] columnNames)
    {
        var matchedKey = row.Keys.FirstOrDefault(key => columnNames.Any(name => key.Equals(name, StringComparison.OrdinalIgnoreCase)));

        if (matchedKey == null)
        {
            throw new KeyNotFoundException($"Expected one of the following columns: {string.Join(", ", columnNames)}");
        }

        return row[matchedKey];
    }

    private static string[] GetExpectedTypeAliases(string type)
    {
        return type.Trim().ToLowerInvariant() switch
        {
            "learning" => ["Learning", "OnProgramme", "OnProgram", "OnProgrammePayment"],
            "completion" => ["Completion"],
            "balancing" => ["Balancing"],
            _ => [type.Trim()]
        };
    }

    private async Task<GrowthAndSkillsPaymentsRecalculatedEvent> GetGrowthAndSkillsPaymentsEvent(
        TestData testData,
        CourseType courseType)
    {
        Guid? learnerKey = null;

        await WaitHelper.WaitForIt(() =>
        {
            var learning = learningSqlClient.TryGetApprenticeshipByUln(testData.Uln);
            learnerKey = learning?.Learner?.Key;
            return learnerKey != null;
        }, "Failed to find the expected learner in learning DB");

        GrowthAndSkillsPaymentsRecalculatedEvent? growthAndSkillsPaymentsEvent = null;
        await WaitHelper.WaitForIt(() =>
        {
            growthAndSkillsPaymentsEvent = GrowthAndSkillsPaymentsRecalculatedEventHandler
                .GetMessage(x => x.Command.Learner.LearnerKey == learnerKey && 
                                x.Command.Training.CourseType == courseType);

            return growthAndSkillsPaymentsEvent != null;
        }, $"Failed to find growth and skills payments recalculated event for learner key {learnerKey} and course type {courseType}");

        return growthAndSkillsPaymentsEvent!;
    }

    private static GrowthAndSkillsPaymentsRecalculatedEvent GetCapturedGrowthAndSkillsPaymentsEvent(string? learningType, TestData testData)
    {
        var normalizedLearningType = NormalizeLearningType(learningType);

        return normalizedLearningType switch
        {
            CourseType.Apprenticeship => testData.ApprenticeshipGrowthAndSkillsPaymentsEvent
                                ?? throw new InvalidOperationException("Apprenticeship payments event has not been captured. Call 'the apprenticeship earnings are sent to payments' first."),
            CourseType.FunctionalSkill => testData.MathsAndEnglishGrowthAndSkillsPaymentsEvent
                                 ?? throw new InvalidOperationException("Functional skill payments event has not been captured. Call 'the functionalSkill earnings are sent to payments' first."),
            CourseType.ShortCourse => testData.ShortCourseGrowthAndSkillsPaymentsEvent
                              ?? throw new InvalidOperationException("Short course payments event has not been captured. Call 'the shortCourse earnings are sent to payments'  first."),
            _ => throw new InvalidOperationException("Approved earnings learning type has not been set. Call the approved earnings capture step first.")
        };
    }

    private static CourseType NormalizeLearningType(string? learningType)
    {
        var normalized = learningType?.Replace(" ", string.Empty).ToLowerInvariant();
        return normalized switch
        {
            "apprenticeship" => CourseType.Apprenticeship,
            "functionalskill" => CourseType.FunctionalSkill,
            "shortcourse" => CourseType.ShortCourse,
            _ => throw new ArgumentOutOfRangeException(nameof(learningType), learningType,
                "Supported values are apprenticeship, shortcourse and functionalskill")
        };
    }

    private static List<PaymentsPeriodModel> GetPaymentsPeriods(GrowthAndSkillsPaymentsRecalculatedEvent growthAndSkillsPaymentsEvent)
    {
        return growthAndSkillsPaymentsEvent.Command.Earnings
            .SelectMany(earning => earning.PricePeriods
                .SelectMany(pricePeriod => pricePeriod.Periods
                    .Select(period => new PaymentsPeriodModel(
                        Convert.ToInt16(earning.AcademicYear, CultureInfo.InvariantCulture),
                        Convert.ToByte(period.DeliveryPeriod, CultureInfo.InvariantCulture),
                        Convert.ToDecimal(period.Amount, CultureInfo.InvariantCulture),
                        period.EarningType.ToString()))))
            .ToList();
    }

    private static bool HasIncentivePeriod(List<PaymentsPeriodModel> periods, string incentiveEarningNumber, string recipient)
    {
        var expectedPrefix = incentiveEarningNumber.ToLowerInvariant() switch
        {
            "first" => "First",
            "second" => "Second",
            _ => throw new Exception("Step definition requires 'first' or 'second' to be specified for incentive earning")
        };

        var expectedSuffix = recipient.ToLowerInvariant() switch
        {
            "provider" => "ProviderIncentive",
            "employer" => "EmployerIncentive",
            _ => throw new Exception("Recipient must be provider or employer")
        };

        return periods.Any(x =>
            x.EarningType.Contains(expectedPrefix, StringComparison.OrdinalIgnoreCase) &&
            x.EarningType.Contains(expectedSuffix, StringComparison.OrdinalIgnoreCase));
    }

    private sealed record PaymentsPeriodModel(short AcademicYear, byte DeliveryPeriod, decimal Amount, string EarningType);
}
