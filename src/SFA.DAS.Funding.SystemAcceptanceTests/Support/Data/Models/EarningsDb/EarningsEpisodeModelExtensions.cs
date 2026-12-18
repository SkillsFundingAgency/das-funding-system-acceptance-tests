using SFA.DAS.CommitmentsV2.Messages.Events;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.EarningsDb;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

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
