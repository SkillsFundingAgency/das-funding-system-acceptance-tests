namespace SFA.DAS.Funding.SystemAcceptanceTests.Helpers.Http;

public class LearnerDataOuterUrlProvider
{
    private const string ApimPathPrefix = "/learnerdata";

    private readonly bool _useLegacyLearnerDataOuterUrls;
    private readonly string _pathPrefix;

    /// <param name="useLegacyLearnerDataOuterUrls">Use the pre-versioned learner data routes.</param>
    /// <param name="isLocal">When running against a local outer API there is no APIM in front of it,
    /// so the "/learnerdata" gateway prefix is omitted.</param>
    public LearnerDataOuterUrlProvider(bool useLegacyLearnerDataOuterUrls, bool isLocal = false)
    {
        _useLegacyLearnerDataOuterUrls = useLegacyLearnerDataOuterUrls;
        _pathPrefix = isLocal ? string.Empty : ApimPathPrefix;
    }

    public string AddLearnerData(long ukprn, int academicYear, byte collectionPeriod)
        => _useLegacyLearnerDataOuterUrls
            ? $"{_pathPrefix}/providers/{ukprn}/learners"
            : $"{_pathPrefix}/providers/{ukprn}/apprenticeships?academicYear={academicYear}&collectionPeriod={collectionPeriod}";

    public string AddShortCourseLearnerData(long ukprn, int academicYear, byte collectionPeriod)
        => $"{_pathPrefix}/providers/{ukprn}/shortCourses?academicYear={academicYear}&collectionPeriod={collectionPeriod}";

    public string AddShortCourseLearnerDataWithResponse(long ukprn, int academicYear, byte collectionPeriod)
        => _useLegacyLearnerDataOuterUrls
            ? $"{_pathPrefix}/providers/{ukprn}/shortCourses"
            : $"{_pathPrefix}/providers/{ukprn}/shortCourses?academicYear={academicYear}&collectionPeriod={collectionPeriod}";

    public string GetLearners(long ukprn, int academicYear, int page, int pageSize)
        => _useLegacyLearnerDataOuterUrls
            ? $"{_pathPrefix}/Learners/providers/{ukprn}/academicyears/{academicYear}/learners?page={page}&pagesize={pageSize}"
            : $"{_pathPrefix}/providers/{ukprn}/apprenticeships/learners?academicYear={academicYear}&page={page}&pagesize={pageSize}";

    public string GetProviderRefData(long ukprn) => $"{_pathPrefix}/reference-data/providers/{ukprn}";

    public string GetShortCourseLearnerApprovedUlns(long ukprn, int academicYear, int page, int pageSize)
        => _useLegacyLearnerDataOuterUrls
            ? $"{_pathPrefix}/providers/{ukprn}/academicyears/{academicYear}/shortCourses?page={page}&pagesize={pageSize}"
            : $"{_pathPrefix}/providers/{ukprn}/shortCourses/learners?academicYear={academicYear}&page={page}&pagesize={pageSize}";

    public string UpdateShortCourseLearning(long ukprn, Guid learningKey, int academicYear, byte collectionPeriod)
        => _useLegacyLearnerDataOuterUrls
            ? $"{_pathPrefix}/providers/{ukprn}/shortCourses/{learningKey}"
            : $"{_pathPrefix}/providers/{ukprn}/shortCourses/{learningKey}?academicYear={academicYear}&collectionPeriod={collectionPeriod}";

    public string GetShortCourseEarningsData(long ukprn, int academicYear, byte collectionPeriod, int page, int pageSize)
        => _useLegacyLearnerDataOuterUrls
            ? $"{_pathPrefix}/providers/{ukprn}/collectionPeriods/{academicYear}/{collectionPeriod}/shortCourses?page={page}&pagesize={pageSize}"
            : $"{_pathPrefix}/providers/{ukprn}/shortCourses/earnings?academicYear={academicYear}&collectionPeriod={collectionPeriod}&page={page}&pagesize={pageSize}";

    public string UpdateLearning(long ukprn, Guid learnerKey, int academicYear, byte collectionPeriod)
        => _useLegacyLearnerDataOuterUrls
            ? $"{_pathPrefix}/providers/{ukprn}/learning/{learnerKey}"
            : $"{_pathPrefix}/providers/{ukprn}/apprenticeships/{learnerKey}?academicYear={academicYear}&collectionPeriod={collectionPeriod}";

    public string GetFm36Block(long ukprn, int academicYear, byte collectionPeriod, int? pageSize = null, int? pageNumber = null)
    {
        if (_useLegacyLearnerDataOuterUrls)
        {
            var url = $"{_pathPrefix}/Learners/providers/{ukprn}/collectionPeriod/{academicYear}/{collectionPeriod}/fm36data";

            if (pageSize.HasValue && pageNumber.HasValue)
            {
                url += $"?page={pageNumber.Value}&pageSize={pageSize.Value}";
            }

            return url;
        }

        var newUrl = $"{_pathPrefix}/providers/{ukprn}/fm36data?academicYear={academicYear}&collectionPeriod={collectionPeriod}";

        if (pageSize.HasValue && pageNumber.HasValue)
        {
            newUrl += $"&page={pageNumber.Value}&pageSize={pageSize.Value}";
        }

        return newUrl;
    }

    public string DeleteLearner(long ukprn, Guid learningKey, int academicYear)
        => _useLegacyLearnerDataOuterUrls
            ? $"{_pathPrefix}/providers/{ukprn}/learning/{learningKey}"
            : $"{_pathPrefix}/providers/{ukprn}/apprenticeships/{learningKey}?academicYear={academicYear}";

    public string DeleteShortCourse(long ukprn, Guid learningKey, int academicYear)
        => _useLegacyLearnerDataOuterUrls
            ? $"{_pathPrefix}/providers/{ukprn}/shortCourses/{learningKey}"
            : $"{_pathPrefix}/providers/{ukprn}/shortCourses/{learningKey}?academicYear={academicYear}";

    public string CallHealthCheck() => $"{_pathPrefix}/health";
}
