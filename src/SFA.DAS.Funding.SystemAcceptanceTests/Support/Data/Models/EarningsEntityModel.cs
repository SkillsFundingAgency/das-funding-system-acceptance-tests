using SFA.DAS.CommitmentsV2.Messages.Events;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models;
using SFA.DAS.Funding.SystemAcceptanceTests.TestSupport;
using SFA.DAS.Learning.Types;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
public class EarningsApprenticeshipModel // In the earnings repo this is called ApprenticeshipModel, but to avoid confusion with other tests Its prefixed with Earnings
{
    public Guid LearningKey { get; set; }
    public long ApprovalsApprenticeshipId { get; set; }
    public string Uln { get; set; }
    public List<EpisodeModel> Episodes { get; set; }
}

public class EpisodeModel
{
    public Guid Key { get; set; }
    public long Ukprn { get; set; }
    public long EmployerAccountId { get; set; }
    public long? FundingEmployerAccountId { get; set; }
    public string LegalEntityName { get; set; }
    public string TrainingCode { get; set; } = null!;
    public decimal FundingBandMaximum { get; set; }
    public int AgeAtStartOfApprenticeship { get; set; }
    public DateTime? CompletionDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public bool FurtherApprovalNeeded { get; set; }
    public List<EpisodePriceModel> Prices { get; set; }
    public EarningsProfileModel EarningsProfile { get; set; }
    public List<EarningsProfileHistoryModel> EarningsProfileHistory { get; set; }
    public List<AdditionalPaymentsModel> AdditionalPayments { get; set; }
    public List<EnglishAndMathsAdditionalPaymentEntity> MathsAndEnglishAdditionalPayments { get; set; }
    public List<MathsAndEnglishModel> MathsAndEnglish { get; set; }
    public List<MathsAndEnglishInstalment> MathsAndEnglishInstalments { get; set; }
    public List<MathsAndEnglishPeriodInLearning> MathsAndEnglishPeriodInLearning { get; set; }
    public List<EpisodePeriodInLearning> EpisodePeriodInLearning { get; set; }
}

public class EpisodePriceModel
{
    public Guid Key { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal AgreedPrice { get; set; }
}

public abstract class EarningsProfileModelBase
{
    public Guid EarningsProfileId { get; set; }
    public Guid EpisodeKey { get; set; }
    public decimal OnProgramTotal { get; set; }
    public decimal CompletionPayment { get; set; }
}

public class EarningsProfileModel : EarningsProfileModelBase
{
    public List<InstalmentModel> Instalments { get; set; } = null!;
}

public class EarningsProfileHistoryModel
{
    public Guid EarningsProfileId { get; set; }
    public Guid Version { get; set; }
    public DateTime CreatedOn { get; set; }
    public string State { get; set; }
}

public abstract class InstalmentModelBase
{
    public Guid Key { get; set; }
    public Guid EarningsProfileId { get; set; }
    public short AcademicYear { get; set; }
    public byte DeliveryPeriod { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; }
    public bool IsPayable { get; set; }
}

public class InstalmentModel : InstalmentModelBase
{

}

public class AdditionalPaymentsModel : InstalmentModelBase
{
    public AdditionalPaymentType AdditionalPaymentType { get; set; }
    public DateTime DueDate { get; set; }
}

public class EnglishAndMathsAdditionalPaymentEntity
{
    public Guid Key { get; set; }
    public Guid EnglishAndMathsKey { get; set; }
    public short AcademicYear { get; set; }
    public byte DeliveryPeriod { get; set; }
    public decimal Amount { get; set; }
    public AdditionalPaymentType AdditionalPaymentType { get; set; }
    public DateTime DueDate { get; set; }
}

public class MathsAndEnglishModel
{
    public Guid Key { get; set; }
    public Guid EarningsProfileId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string LearnAimRef { get; set; }
    public string Course { get; set; } = null!; 
    public decimal Amount { get; set; }
    public List<MathsAndEnglishPeriodInLearning> MathsAndEnglishPeriodInLearning { get; set; }
    public bool IsRemoved { get; set; }
}

public class MathsAndEnglishPeriodInLearning
{
    public Guid Key { get; set; }
    public Guid MathsAndEnglishKey { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime OriginalExpectedEndDate { get; set; }
}

public class EpisodePeriodInLearning
{
    public Guid Key { get; set; }
    public Guid EpisodeKey { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime PriorPeriodExpectedEndDate { get; set; }
}

public class MathsAndEnglishInstalment : InstalmentModelBase
{
    public Guid MathsAndEnglishKey { get; set; }
}

public enum AdditionalPaymentType
{
    ProviderIncentive,
    EmployerIncentive,
    LearningSupport,
    MathsAndEnglish
}

public static class EarningsEpisodeModelExtensions
{
    [Obsolete("Use GetEpisode(...) instead", true)]
    public static EpisodeModel Single(this IEnumerable<EpisodeModel> episodes) { throw new InvalidOperationException(); }

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static EpisodeModel First(this IEnumerable<EpisodeModel> episodes) { throw new InvalidOperationException(); }

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static EpisodeModel SingleOrDefault(this IEnumerable<EpisodeModel> episodes) { throw new InvalidOperationException(); }

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static EpisodeModel FirstOrDefault(this IEnumerable<EpisodeModel> episodes) { throw new InvalidOperationException(); }

    public static EpisodeModel GetEpisode(this IEnumerable<EpisodeModel> episodes, long ukprn, string trainingCode)
    {
        foreach (var episode in episodes)
        {
            if (episode.Ukprn == ukprn && episode.TrainingCode.Trim() == trainingCode)
            {
                return episode;
            }
        }
        throw new Exception("Matching episode not found");
    }

    public static EpisodeModel GetEpisode(this IEnumerable<EpisodeModel> episodes, ApprenticeshipCreatedEvent apprenticeshipCreatedEvent)
    {
        return episodes.GetEpisode(apprenticeshipCreatedEvent.ProviderId, apprenticeshipCreatedEvent.TrainingCode);
    }

    public static EpisodeModel GetEpisode(this IEnumerable<EpisodeModel> episodes, TestData testData)
    {
        (long ukprn, string courseCode) = GetUkprnAndCourseCodeFromTestData(testData);
        return episodes.GetEpisode(ukprn, courseCode);
    }

    private static (long ukprn, string courseCode) GetUkprnAndCourseCodeFromTestData(TestData testData)
    {
        if (testData.CommitmentsApprenticeshipCreatedEvent != null)
        {
            return (testData.CommitmentsApprenticeshipCreatedEvent.ProviderId, testData.CommitmentsApprenticeshipCreatedEvent.TrainingCode);
        }

        if (testData.LearnerData != null)
        {
            // this is a bit hacky, but works as long as only one English and Maths course is added to the learner data. If multiple courses are added, this will need to be updated to handle that case.
            return (testData.Ukprn, testData.LearnerData.Delivery.OnProgramme.First().StandardCode.ToString());
        }

        throw new Exception("Unable to determine Ukprn and CourseCode from TestData. Ensure that either CommitmentsApprenticeshipCreatedEvent or LearnerData is set.");
    }
}
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.