namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

public class Learning
{
    public Guid Key { get; set; }
    public List<Episode> Episodes { get; set; }
    public List<LearningHistoryModel> LearningHistory { get; set; }
    public Guid LearnerKey { get; set; }
    public Learner Learner { get; set; }
    public List<EnglishAndMaths> EnglishAndMaths { get; set; }
    public List<LearningSupport> LearningSupport { get; set; }
    public string TrainingCode { get; set; } = null!;
    public string? TrainingCourseVersion { get; set; }
    public byte LearningType { get; set; }
}
