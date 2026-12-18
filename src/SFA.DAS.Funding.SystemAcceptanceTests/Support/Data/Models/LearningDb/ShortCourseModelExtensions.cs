using SFA.DAS.CommitmentsV2.Messages.Events;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

public static class ShortCourseModelExtensions
{
    [Obsolete("Use GetEpisode(...) instead", true)]
    public static Episode Single(this IEnumerable<Episode> episodes) { throw new InvalidOperationException(); }

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static Episode First(this IEnumerable<Episode> episodes) { throw new InvalidOperationException();}

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static Episode SingleOrDefault(this IEnumerable<Episode> episodes) { throw new InvalidOperationException(); }

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static Episode FirstOrDefault(this IEnumerable<Episode> episodes) { throw new InvalidOperationException(); }

    public static Episode GetEpisode(this IEnumerable<Episode> episodes, long ukprn, Guid learningKey)
    {
        foreach (var episode in episodes)
        {
            if (episode.Ukprn == ukprn && episode.LearningKey == learningKey)
            {
                return episode;
            }
        }
        throw new Exception("Matching episode not found");
    }

    public static Episode GetEpisode(this IEnumerable<Episode> episodes, Guid learningKey)
    {
        foreach (var episode in episodes)
        {
            if (episode.LearningKey == learningKey)
            {
                return episode;
            }
        }
        throw new Exception("Matching episode not found");
    }

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static ShortCourseEpisode Single(this IEnumerable<ShortCourseEpisode> episodes) { throw new InvalidOperationException(); }

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static ShortCourseEpisode First(this IEnumerable<ShortCourseEpisode> episodes) { throw new InvalidOperationException(); }

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static ShortCourseEpisode SingleOrDefault(this IEnumerable<ShortCourseEpisode> episodes) { throw new InvalidOperationException(); }

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static ShortCourseEpisode FirstOrDefault(this IEnumerable<ShortCourseEpisode> episodes) { throw new InvalidOperationException(); }

    public static ShortCourseEpisode GetEpisode(this IEnumerable<ShortCourseLearning> learnings, long ukprn, string trainingCode)
    {
        foreach (var learning in learnings)
        {
            if (learning.TrainingCode.Trim() == trainingCode)
            {
                foreach (var episode in learning.Episodes)
                {
                    if (episode.Ukprn == ukprn)
                    {
                        return episode;
                    }
                }
            }
        }
        throw new Exception("Matching episode not found");
    }

    public static ShortCourseEpisode GetEpisode(this IEnumerable<ShortCourseLearning> learnings, ApprenticeshipCreatedEvent apprenticeshipCreatedEvent)
    {
        return learnings.GetEpisode(apprenticeshipCreatedEvent.ProviderId, apprenticeshipCreatedEvent.TrainingCode);
    }
}
