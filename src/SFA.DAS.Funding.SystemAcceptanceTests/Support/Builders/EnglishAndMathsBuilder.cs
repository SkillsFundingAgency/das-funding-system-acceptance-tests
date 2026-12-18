using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData;
using LearnerDataOuterEnglishAndMaths = SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData.EnglishAndMaths;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Builders;

public class EnglishAndMathsBuilder
{
    private readonly LearnerDataOuterEnglishAndMaths _course = new();

    public EnglishAndMathsBuilder WithCourseDetails(
        DateTime startDate,
        DateTime endDate,
        string learnAimRef,
        int? aimSequenceNumber)
    {
        _course.StartDate = startDate;
        _course.EndDate = endDate;
        _course.LearnAimRef = learnAimRef;
        _course.AimSequenceNumber = aimSequenceNumber;
        return this;
    }

    public EnglishAndMathsBuilder WithLearningSupport(DateTime start, DateTime end)
    {
        _course.LearningSupport.Add(new LearningSupport
        {
            StartDate = start,
            EndDate = end
        });
        return this;
    }

    public EnglishAndMathsBuilder WithPriorLearningAdjustment(int? percentage)
    {
        _course.PriorLearningAdjustment = percentage;
        return this;
    }

    public EnglishAndMathsBuilder WithOtherLearningAdjustment(int? percentage)
    {
        _course.OtherFundingAdjustment = percentage;
        return this;
    }

    public EnglishAndMathsBuilder WithWithdrawalDate(DateTime withdrawalDate)
    {
        _course.WithdrawalDate = withdrawalDate;
        return this;
    }

    public EnglishAndMathsBuilder WithCompletionDate(DateTime completionDate)
    {
        _course.CompletionDate = completionDate;
        return this;
    }

    public EnglishAndMathsBuilder WithPauseDate(DateTime pauseDate)
    {
        _course.PauseDate = pauseDate;
        return this;
    }

    public LearnerDataOuterEnglishAndMaths Build() => _course;
}