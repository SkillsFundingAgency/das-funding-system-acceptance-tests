using SFA.DAS.CommitmentsV2.Messages.Events;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.EarningsDb;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.

public static class ShortCourseEarningsModelExtensions
{
    [Obsolete("Use GetEpisode(...) instead", true)]
    public static ShortCourseEpisodeModel Single(this IEnumerable<ShortCourseEpisodeModel> episodes) { throw new InvalidOperationException(); }

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static ShortCourseEpisodeModel First(this IEnumerable<ShortCourseEpisodeModel> episodes) { throw new InvalidOperationException(); }

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static ShortCourseEpisodeModel SingleOrDefault(this IEnumerable<ShortCourseEpisodeModel> episodes) { throw new InvalidOperationException(); }

    [Obsolete("Use GetEpisode(...) instead", true)]
    public static ShortCourseEpisodeModel FirstOrDefault(this IEnumerable<ShortCourseEpisodeModel> episodes) { throw new InvalidOperationException(); }

    public static ShortCourseEpisodeModel GetEpisode(this IEnumerable<ShortCourseEarningsModel> learnings, long ukprn, string trainingCode)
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

    public static ShortCourseEpisodeModel GetEpisode(this IEnumerable<ShortCourseEarningsModel> learnings, ApprenticeshipCreatedEvent apprenticeshipCreatedEvent)
    {
        return learnings.GetEpisode(apprenticeshipCreatedEvent.ProviderId, apprenticeshipCreatedEvent.TrainingCode);
    }
}

#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
