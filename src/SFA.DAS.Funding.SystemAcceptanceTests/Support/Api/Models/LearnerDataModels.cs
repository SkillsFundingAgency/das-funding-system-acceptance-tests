namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models;

public class LearnerDataRequest
{
    public string ConsumerReference { get; set; }
    public StubLearner Learner { get; set; }
    public StubDelivery Delivery { get; set; }
}

public class ShortCourseRequest
{
    public ShortCourseLearnerRequestDetails Learner { get; set; } = new();
    public ShortCourseDelivery Delivery { get; set; } = new();
    public string ConsumerReference => "AcceptanceTests";
}

public class ShortCourseLearnerRequestDetails : LearnerRequestDetails
{
    public string LearnerRef { get; set; }
}

public class ShortCourseDelivery
{
    public List<ShortCourseOnProgramme> OnProgramme { get; set; } = [];
}

public class ShortCourseOnProgramme
{
    public string CourseCode { get; set; }
    public string? AgreementId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpectedEndDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public short? WithdrawalReasonCode { get; set; }
    public List<LearningSupportRequestDetails> LearningSupport { get; set; } = [];
    public DateTime? PauseDate { get; set; }
    public int? AimSequenceNumber { get; set; } = 1;
    public DateTime? ActualEndDate { get; set; }
    public List<Milestone> Milestones { get; set; } = [];
}

public enum Milestone
{
    ThirtyPercentLearningComplete = 1,
    LearningComplete = 2
}

public class LearningSupportRequestDetails
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class UpdateLearnerRequest
{
    public string ConsumerReference { get; set; } = "AcceptanceTests";
    public Delivery Delivery { get; set; } = new();
    public LearnerRequestDetails Learner { get; set; }
}

public class LearnerRequestDetails
{
    public long Uln { get; set; }
    public string LearnerRef { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Email { get; set; }
    public DateTime Dob { get; set; }
    public bool HasEhcp { get; set; }
}


public class Delivery
{
    public List<OnProgramme> OnProgramme { get; set; } = [];

    public List<EnglishAndMaths> EnglishAndMaths { get; set; } = [];
}

public class OnProgramme
{
    public int StandardCode { get; set; }
    public bool IsFlexiJob { get; set; } = false;
    public string AgreementId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime ExpectedEndDate { get; set; }
    public List<CostDetails> Costs { get; set; } = new List<CostDetails>();
    public DateTime? CompletionDate { get; set; }
    public DateTime? AchievementDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public short? WithdrawalReasonCode { get; set; }
    public DateTime? PauseDate { get; set; }
    public List<LearningSupport> LearningSupport { get; set; } = new List<LearningSupport>();
    public Care Care { get; set; }
    public int? AimSequenceNumber { get; set; } = 1;
    public string LearnAimRef { get; set; }
}

public class CostDetails
{
    public int? TrainingPrice { get; set; }
    public int? EpaoPrice { get; set; }
    public DateTime? FromDate { get; set; }
}

public class EnglishAndMaths
{
    public string LearnAimRef { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public DateTime? PauseDate { get; set; }
    public int? PriorLearningAdjustment { get; set; }
    public int? OtherFundingAdjustment { get; set; }
    public List<LearningSupport> LearningSupport { get; set; } = new List<LearningSupport>();
    public int? AimSequenceNumber { get; set; } = 1;
}

public class LearningSupport
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class Learning
{
    public string Uln { get; set; } = "";
    public Guid Key { get; set; }
}

public class GetLearnerResponse
{
    public List<Learning> Learners { get; set; } = [];
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

public class Employers
{
    public string agreementId { get; set; } = "";
    public bool isLevy { get; set; }
    public bool isFlexiEmployer { get; set; }
}

public class SupportedCourses
{
    public string CourseType { get; set; } = "";
    public List<Courses>? Courses { get; set; } = [];
}

public class Courses
{
    public string larsCode { get; set; } = "";
    public DateTime? EffectiveFrom { get; set; }
}


public class GetProviderRefDataResponse
{
    public int Ukprn { get; set; }
    public string Type { get; set; } = "";
    public string Status { get; set; } = "";
    public List<Employers>? Employers { get; set; } = [];
    public List<SupportedCourses>? SupportedCourses { get; set; } = [];
}

public class StubLearner
{
    public string Uln { get; set; }
    public string LearnerRef { get; set; }
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public DateTime? Dob { get; set; }
    public string Email { get; set; }
    public bool? HasEhcp { get; set; }
}

public class StubDelivery
{
    public StubOnProgramme[] OnProgramme { get; set; } = [];
    public List<StubEnglishAndMaths> EnglishAndMaths { get; set; }
}

public class StubOnProgramme
{
    public Care Care { get; set; }
    public int? StandardCode { get; set; }
    public string? AgreementId { get; set; }
    public string LearnAimRef { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? ExpectedEndDate { get; set; }
    public int? OffTheJobHours { get; set; }
    public int? PercentageOfTrainingLeft { get; set; }
    public List<CostDetails> Costs { get; set; }
    public DateTime? CompletionDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public DateTime? AchievementDate { get; set; }
    public List<LearningSupport> LearningSupport { get; set; }
    public bool? IsFlexiJob { get; set; }
}

public class Care
{
    public bool Careleaver { get; set; }
    public bool EmployerConsent { get; set; }
}

public class StubEnglishAndMaths
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? CourseCode { get; set; }
    public string LearnAimRef { get; set; }
    public int? PriorLearningPercentage { get; set; }
    public DateTime? CompletionDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public List<LearningSupport> LearningSupport { get; set; }
    public int? AimSequenceNumber { get; set; } = 2;
}

public class GetShortCourseEarningsResponse
{
    public List<ShortCourseEarningsLearner> Learners { get; set; } = [];
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

public class ShortCourseEarningsLearner
{
    public string Key { get; set; }
    public string LearningKey { get; set; }
    public string LearnerRef { get; set; } = "";
    public List<ShortCourseEarningsCourse> Courses { get; set; }
}

public class ShortCourseEarningsCourse
{
    public int AimSequenceNumber { get; set; }
    public string FundingLineType { get; set; }
    public decimal CoursePrice { get; set; }
    public bool Approved { get; set; }
    public List<ShortCourseEarningsEarning> Earnings { get; set; }
}

public class ShortCourseEarningsEarning
{
    public int CollectionYear { get; set; }
    public int CollectionPeriod { get; set; }
    public string Milestone { get; set; }
    public decimal Amount { get; set; }
}
