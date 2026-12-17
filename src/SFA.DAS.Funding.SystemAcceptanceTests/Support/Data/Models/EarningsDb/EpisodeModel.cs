namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.EarningsDb;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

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

#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
