namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.PaymentsDb;

#pragma warning disable CS8618

public class Payments
{
    public Guid Key { get; set; }
    public Guid ApprenticeshipKey { get; set; }
    public Guid EarningsProfileId { get; set; }
    public int AcademicYear { get; set; }
    public int DeliveryPeriod { get; set; }
    public double Amount { get; set; }
    public int CollectionYear { get; set; }
    public int CollectionPeriod { get; set; }
    public bool SentForPayment { get; set; }
    public string FundingLineType { get; set; }
    public bool NotPaidDueToFreeze { get; set; }
    public string? PaymentType { get; set; }
}

#pragma warning restore CS8618
