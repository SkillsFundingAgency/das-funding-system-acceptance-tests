namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

public class ShortCourseLearning
{
    public Guid Key { get; set; }
    public Guid LearnerKey { get; set; }
    public Learner Learner { get; set; }
    public List<ShortCourseEpisode> Episodes { get; set; }
    public string TrainingCode { get; set; } = null!;
    public byte LearningType { get; set; }
}
