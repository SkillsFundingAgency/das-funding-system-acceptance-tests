namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

public class Learner
{
    public Guid Key { get; set; }
    public string Uln { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    public string? EmailAddress { get; set; }
}
