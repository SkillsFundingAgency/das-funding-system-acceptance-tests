using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Hooks;

/// <summary>
/// This class is used to hold static objects that are shared across the test run.
/// </summary>
internal class StaticObjects
{
    internal static EarningsOuterClient? EarningsOuterClient;
    internal static LearningSqlClient? LearningSqlClient;
    internal static EarningsSqlClient? EarningsSqlClient;
    internal static LearningInnerApiHelper? LearningInnerApiHelper;
    internal static EarningsInnerApiHelper? EarningsInnerApiHelper;
    internal static LearnerDataOuterApiHelper? LearnerDataOuterApiHelper;
    internal static CoursesSqlClient? CoursesSqlClient;
    internal static int ShortCourseEmployerMaxLevyCap;
}
