using SFA.DAS.Funding.SystemAcceptanceTests.Helpers;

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