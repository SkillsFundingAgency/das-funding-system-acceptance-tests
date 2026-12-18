using LearnerDataOuterOnProgramme = SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData.OnProgramme;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Extensions;

public static class OnProgrammeListExtensions
{
    public static LearnerDataOuterOnProgramme Latest(this List<LearnerDataOuterOnProgramme> onProgrammes)
    {
        return onProgrammes.OrderBy(op => op.StartDate).Last();
    }
}
