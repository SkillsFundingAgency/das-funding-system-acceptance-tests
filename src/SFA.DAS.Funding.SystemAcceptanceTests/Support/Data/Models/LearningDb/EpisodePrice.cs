namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

public class EpisodePrice
{
    public Guid Key { get; set; }
    public Guid EpisodeKey { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal? TrainingPrice { get; set; }
    public decimal? EndPointAssessmentPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public int FundingBandMaximum { get; set; }
}
