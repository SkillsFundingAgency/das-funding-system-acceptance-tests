using SFA.DAS.Funding.SystemAcceptanceTests.Support;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Extensions;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Hooks;

[Binding]
public class BeforeScenarioHooks
{
    [BeforeScenario("ignoreInPREPRODandPP", Order = 0)]
    public static void SkipScenarioInPpAndPreprod()
    {
        if (string.Equals(Configurator.EnvironmentName, "PP", StringComparison.OrdinalIgnoreCase)
            || string.Equals(Configurator.EnvironmentName, "PREPROD", StringComparison.OrdinalIgnoreCase))
        {
            Assert.Ignore($"Scenario skipped in environment '{Configurator.EnvironmentName}'.");
        }
    }

    [BeforeScenario("ignoreInLOCAL", Order = 0)]
    public static void SkipScenarioInLocal()
    {
        if (string.Equals(Configurator.EnvironmentName, "LOCAL", StringComparison.OrdinalIgnoreCase))
        {
            Assert.Ignore($"Scenario skipped in environment '{Configurator.EnvironmentName}'.");
        }
    }

    [BeforeScenario(Order = 1)]
    public void BeforeScenarioHook(ScenarioContext context)
    {
        var config = Configurator.GetConfiguration();
        context.Set(config);
        Console.WriteLine($"Begin Scenario {context.ScenarioInfo.Title}");
        PopulateContextTestData(context);
        RegisterDependencies(context);
    }

    [BeforeScenario("fm36", Order = 2)]
    public void UseFm36Ukprn(ScenarioContext context)
    {
        // FM36 requests return a whole provider's data, so FM36 scenarios get their own UKPRN to stop
        // other tests (e.g. removals part-way through) from breaking them
        context.Get<TestData>().Ukprn = Constants.Fm36UkPrn;
    }

    [BeforeScenario("shortCourseGetData", Order = 2)]
    public void UseShortCourseGetDataUkprn(ScenarioContext context)
    {
        // The short course earnings call returns the whole provider's data, and fails if any other test's
        // short course is part-way through being created, so this feature gets its own UKPRN
        context.Get<TestData>().Ukprn = Constants.ShortCourseGetDataUkPrn;
    }

    [BeforeScenario("getLearnersForProvider", Order = 2)]
    public void UseGetLearnersForProviderUkprn(ScenarioContext context)
    {
        // These scenarios compare the provider's whole learner list, so they get their own UKPRN
        // to stop other tests changing the list part-way through
        context.Get<TestData>().Ukprn = Constants.GetLearnersForProviderUkPrn;
    }

    private static void PopulateContextTestData(ScenarioContext context)
    {
        var testData = new TestData(TestIdentifierProvider.GetNextUln());
        testData.CurrentCollectionYear = TableExtensions.CalculateAcademicYear("0");
        testData.CurrentCollectionPeriod = TableExtensions.Period[DateTime.Now.ToString("MMMM")];
        context.Set(testData);
    }

    private static void RegisterDependencies(ScenarioContext context)
    {
        var container = context.ScenarioContainer;
        container.RegisterInstanceAs(StaticObjects.EarningsOuterClient);
        container.RegisterInstanceAs(StaticObjects.ApprenticeshipsSqlClient);
        container.RegisterInstanceAs(StaticObjects.EarningsSqlClient);
        container.RegisterInstanceAs(StaticObjects.ApprenticeshipsInnerApiHelper);
        container.RegisterInstanceAs(StaticObjects.EarningsInnerApiHelper);
        container.RegisterInstanceAs(StaticObjects.LearnerDataOuterApiHelper);
    }
}