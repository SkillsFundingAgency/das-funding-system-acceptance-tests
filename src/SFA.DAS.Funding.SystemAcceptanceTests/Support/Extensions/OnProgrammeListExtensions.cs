using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Extensions
{
    public static class OnProgrammeListExtensions
    {
        public static LearnerDataOuterApiClient.OnProgramme Latest(this List<LearnerDataOuterApiClient.OnProgramme> onProgrammes)
        {
            return onProgrammes.OrderBy(op => op.StartDate).Last();
        }
    }
}
