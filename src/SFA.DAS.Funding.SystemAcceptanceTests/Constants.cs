namespace SFA.DAS.Funding.SystemAcceptanceTests;

internal static class Constants
{
    // TODO: Put these back as they were
    internal const long UkPrn = 88888392;// all tests use the same UKPRN
    internal const long AlternativeUkPrn = 88888393;// only to be used where required, e.g. change of provider
    internal const long Fm36UkPrn = 88888394;// used by @fm36 scenarios only, so other tests' data cannot interfere with the provider-wide FM36 call
    internal const long ShortCourseGetDataUkPrn = 88888395;// used by @shortCourseGetData scenarios only: the short course earnings call returns the whole provider's data
    internal const long GetLearnersForProviderUkPrn = 88888396;// used by @getLearnersForProvider scenarios only: they compare the provider's whole learner list
    internal const long NonEnrolledUkPrn = 11111111;// only to be used to prove non-enrolment effects
    internal const short WithdrawalReasonCode = 98;
    internal const short WithdrawalReasonCodeForRedundancy = 29;
}

internal static class UkprnProvider 
{
    internal static long GetUkprnForProvider(string provider)
    {
        return provider switch
        {
            "A" => Constants.UkPrn,
            "B" => Constants.AlternativeUkPrn,
            _ => throw new ArgumentException($"Invalid training provider - {provider}", nameof(provider))
        };
    }
}