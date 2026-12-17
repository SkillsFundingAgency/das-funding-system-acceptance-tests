using SFA.DAS.CommitmentsV2.Messages.Events;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Dates;
using LearnerDataOuterLearning = SFA.DAS.Funding.SystemAcceptanceTests.Support.Api.Models.LearnerData.Learning;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;

using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models.LearningDb;

public class LearningSqlClient
{
    private readonly SqlServerClient _sqlServerClient;

    public LearningSqlClient()
    {
        var connectionString = Configurator.GetConfiguration().LearningDbConnectionString;
        _sqlServerClient = SqlServerClientProvider.GetSqlServerClient(connectionString);
    }


    public void DeleteApprenticeship(Guid learningKey)
    {
        var sql = $@"
            DELETE FROM [dbo].[EnglishAndMaths] WHERE LearningKey = '{learningKey}';
            DELETE FROM [dbo].[ApprenticeshipLearningSupport] WHERE LearningKey = '{learningKey}';
        ";
        _sqlServerClient.Execute(sql);

        var episodeKeys = _sqlServerClient.GetList<Guid>($"SELECT [Key] FROM [dbo].[ApprenticeshipEpisode] WHERE LearningKey = '{learningKey}'");

        foreach (var episodeKey in episodeKeys)
        {
            _sqlServerClient.Execute($"DELETE FROM [dbo].[EpisodePrice] WHERE EpisodeKey = '{episodeKey}'");
            _sqlServerClient.Execute($"DELETE FROM [dbo].[ApprenticeshipEpisode] WHERE [Key] = '{episodeKey}'");
        }

        _sqlServerClient.Execute($"DELETE FROM [dbo].[ApprenticeshipLearning] WHERE [Key] = '{learningKey}'");
    }

    public Learning GetApprenticeship(Guid learningKey)
    {
        var learning = _sqlServerClient.GetList<Learning>("SELECT * FROM [dbo].[ApprenticeshipLearning] WHERE [KEY] = @learningKey", new { learningKey }).FirstOrDefault(); ;
        if (learning == null)
        {
            throw new InvalidOperationException("No learning found");
        }

        learning.Learner = _sqlServerClient.GetList<Learner>("SELECT * from [dbo].[Learner] WHERE [KEY] = @learnerKey", new { learnerKey = learning.LearnerKey }).FirstOrDefault();

        learning.Episodes = _sqlServerClient.GetList<Episode>($"SELECT * FROM [dbo].[ApprenticeshipEpisode] WHERE LearningKey = '{learning.Key}'");

        foreach (var episode in learning.Episodes)
        {
            episode.Prices = _sqlServerClient.GetList<EpisodePrice>($"SELECT * FROM [dbo].[EpisodePrice] WHERE EpisodeKey = '{episode.Key}'");

            episode.EpisodeBreakInLearning = _sqlServerClient.GetList<EpisodeBreakInLearning>($" SELECT * FROM [dbo].[EpisodeBreakInLearning] WHERE EpisodeKey ='{episode.Key}'");

        }

        learning.LearningHistory = _sqlServerClient.GetList<LearningHistoryModel>($"SELECT * FROM [History].[ApprenticeshipLearningHistory] WHERE LearningKey = '{learning.Key}'");

        learning.EnglishAndMaths = _sqlServerClient.GetList<EnglishAndMaths>($"SELECT * FROM [dbo].[EnglishAndMaths] WHERE LearningKey = '{learning.Key}'");

        learning.LearningSupport = _sqlServerClient.GetList<LearningSupport>($"SELECT * FROM [dbo].[ApprenticeshipLearningSupport] WHERE LearningKey = '{learning.Key}'");

        return learning;
    }

    public Learning? TryGetApprenticeshipByUln(string uln)
    {
        var learner = _sqlServerClient.GetList<Learner>("SELECT * from [dbo].[Learner] WHERE Uln = @uln", new { uln }).FirstOrDefault();
        if (learner == null) return null;

        var learning = _sqlServerClient.GetList<Learning>("SELECT * FROM [dbo].[ApprenticeshipLearning] WHERE LearnerKey = @learnerKey", new { learnerKey = learner.Key }).FirstOrDefault();
        if (learning == null) return null;

        learning.Learner = learner;
        learning.Episodes = _sqlServerClient.GetList<Episode>($"SELECT * FROM [dbo].[ApprenticeshipEpisode] WHERE LearningKey = '{learning.Key}'");

        return learning;
    }

    public Learning GetApprenticeshipByUln(string uln)
    {
        var learner = _sqlServerClient.GetList<Learner>("SELECT * from [dbo].[Learner] WHERE Uln = @uln", new { uln }).FirstOrDefault();
       if (learner == null) return null;

        var learning = _sqlServerClient.GetList<Learning>("SELECT * FROM [dbo].[ApprenticeshipLearning] WHERE LearnerKey = @learnerKey", new { learnerKey = learner.Key }).FirstOrDefault();
        if (learning == null)
        {
            throw new InvalidOperationException("No learning found");
        }

        learning.Learner = learner;

        learning.Episodes = _sqlServerClient.GetList<Episode>($"SELECT * FROM [dbo].[ApprenticeshipEpisode] WHERE LearningKey = '{learning.Key}'");

        foreach (var episode in learning.Episodes)
        {
            episode.Prices = _sqlServerClient.GetList<EpisodePrice>($"SELECT * FROM [dbo].[EpisodePrice] WHERE EpisodeKey = '{episode.Key}'");

            episode.EpisodeBreakInLearning = _sqlServerClient.GetList<EpisodeBreakInLearning>($" SELECT * FROM [dbo].[EpisodeBreakInLearning] WHERE EpisodeKey ='{episode.Key}'");

        }

        learning.LearningHistory = _sqlServerClient.GetList<LearningHistoryModel>($"SELECT * FROM [History].[LearningHistory] WHERE LearningId = '{learning.Key}'");

        learning.EnglishAndMaths = _sqlServerClient.GetList<EnglishAndMaths>($"SELECT * FROM [dbo].[EnglishAndMaths] WHERE LearningKey = '{learning.Key}'");

        learning.LearningSupport = _sqlServerClient.GetList<LearningSupport>($"SELECT * FROM [dbo].[ApprenticeshipLearningSupport] WHERE LearningKey = '{learning.Key}'");

        return learning;
    }

    public byte GetApprenticeshipLearningTypeByUln(string uln)
    {
        const string sql = @"
            SELECT TOP 1 l.LearningType
            FROM [dbo].[ApprenticeshipLearning] l
            INNER JOIN [dbo].[Learner] lr ON lr.[Key] = l.LearnerKey
            WHERE lr.Uln = @uln";

        var learningTypes = _sqlServerClient.GetList<byte>(sql, new { uln });

        if (!learningTypes.Any())
        {
            throw new InvalidOperationException($"No apprenticeship learning found for ULN {uln}");
        }

        return learningTypes.First();
    }

    public List<ShortCourseLearning>? GetShortCourseLearning(string uln)
    {
        var learner = _sqlServerClient.GetList<Learner>("SELECT * from [dbo].[Learner] WHERE Uln = @uln", new { uln }).FirstOrDefault();
        if (learner == null) return null;

        var learnings = _sqlServerClient.GetList<ShortCourseLearning>("SELECT * FROM [dbo].[ShortCourseLearning] WHERE LearnerKey = @learnerKey", new { learnerKey = learner.Key });
        if (learnings == null) return null;

        foreach (var learning in learnings)
        {
            learning.Learner = learner;
            learning.Episodes = _sqlServerClient.GetList<ShortCourseEpisode>($"SELECT * FROM [dbo].[ShortCourseEpisode] WHERE LearningKey = '{learning.Key}'");
            foreach (var episode in learning.Episodes)
            {
                episode.LearningSupport = _sqlServerClient.GetList<ShortCourseLearningSupport>($"SELECT * FROM [dbo].[ShortCourseLearningSupport] WHERE EpisodeKey = '{episode.Key}'");
                episode.Milestones = _sqlServerClient.GetList<ShortCourseMilestone>($"SELECT * FROM [dbo].[ShortCourseMilestone] WHERE EpisodeKey = '{episode.Key}'");
            }
        }
        return learnings;
    }

    public List<ShortCourseLearningHistoryModel> GetShortCourseLearningHistory(Guid learningKey)
    {
        return _sqlServerClient.GetList<ShortCourseLearningHistoryModel>(
            @"SELECT [Key], [LearningKey], [AcademicYear], [Operation], [Changes], [CreatedOn], [State]
              FROM [History].[ShortCourseLearningHistory]
              WHERE [LearningKey] = @learningKey",
            new { learningKey });
    }

    public List<LearnerDataOuterLearning> GetApprovedLearners(long ukprn, int academicYear)
    {
        var dates = AcademicYearParser.ParseFrom(academicYear);

        // Mirrors Learning's GetLearningsByAcademicYearQueryHandler (approved episode for the provider)
        // plus its IsActiveInYear filter, so this returns the same learners as the get learners endpoint
        var learners = _sqlServerClient.GetList<LearnerDataOuterLearning>(
            @"SELECT DISTINCT lrn.[Uln], lrn.[Key]
              FROM [dbo].[ApprenticeshipLearning] l
              INNER JOIN [dbo].[Learner] lrn ON lrn.[Key] = l.[LearnerKey]
              WHERE EXISTS (
                  SELECT 1 FROM [dbo].[ApprenticeshipEpisode] e
                  WHERE e.LearningKey = l.[Key] AND e.Ukprn = @ukprn AND e.IsRemoved = 0 AND e.IsApproved = 1)
              AND EXISTS (
                  SELECT 1 FROM [dbo].[ApprenticeshipEpisode] e
                  WHERE e.LearningKey = l.[Key]
                    AND e.IsRemoved = 0
                    AND NOT (e.CompletionDate IS NOT NULL AND e.CompletionDate < @start)
                    AND EXISTS (SELECT 1 FROM [dbo].[EpisodePrice] p WHERE p.EpisodeKey = e.[Key] AND p.StartDate <= @end)
                    AND NOT (e.WithdrawalDate IS NOT NULL AND e.WithdrawalDate < @start)
                    AND NOT (e.WithdrawalDate IS NOT NULL AND e.WithdrawalDate = (SELECT MIN(p2.StartDate) FROM [dbo].[EpisodePrice] p2 WHERE p2.EpisodeKey = e.[Key])))",
            new { ukprn, start = dates.Start, end = dates.End });

        return learners;
    }

    public void DeleteAllDataForUkprn()
    {
        var ukprn1 = Constants.UkPrn;
        var ukprn2 = Constants.AlternativeUkPrn;
        var ukprn3 = Constants.Fm36UkPrn;
        var ukprn4 = Constants.ShortCourseGetDataUkPrn;
        var ukprn5 = Constants.GetLearnersForProviderUkPrn;

        var sql = @"

            /*===========================================================
            1. Delete Episode Prices
            ===========================================================*/
            DELETE ep
            FROM dbo.EpisodePrice ep
            JOIN dbo.ApprenticeshipEpisode e ON ep.EpisodeKey = e.[Key]
            WHERE e.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);

            /*===========================================================
            2. Delete Apprenticeship Learning History 
            ===========================================================*/
            DELETE lh
            FROM History.ApprenticeshipLearningHistory lh
            JOIN dbo.ApprenticeshipLearning l ON lh.LearningKey = l.[Key]
            JOIN dbo.ApprenticeshipEpisode e ON l.[Key] = e.LearningKey
            WHERE e.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);

            /*===========================================================
            3. Delete Learning Supports
            ===========================================================*/
            DELETE ls
            FROM dbo.ApprenticeshipLearningSupport ls
            JOIN dbo.ApprenticeshipLearning l ON ls.LearningKey = l.[Key]
            JOIN dbo.ApprenticeshipEpisode e ON ls.EpisodeKey = e.[Key]
            WHERE e.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);

            /*===========================================================
            4. Delete Episode Breaks In Learning
            ===========================================================*/
            DELETE ebil
            FROM dbo.EpisodeBreakInLearning ebil
            JOIN dbo.ApprenticeshipEpisode e ON ebil.EpisodeKey = e.[Key]
            WHERE e.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);

            /*===========================================================
            5a. Delete English and Maths Breaks In Learning
            ===========================================================*/
            DELETE mels
            FROM dbo.EnglishAndMathsLearningSupport mels
            JOIN dbo.EnglishAndMaths me on mels.EnglishAndMathsKey = me.[Key]
            JOIN dbo.ApprenticeshipLearning l ON me.LearningKey = l.[Key]
            JOIN dbo.ApprenticeshipEpisode e ON l.[Key] = e.LearningKey
            WHERE e.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);
 

            /*===========================================================
            5b. Delete English and Maths Breaks In Learning
            ===========================================================*/
            DELETE mebil
            FROM dbo.EnglishAndMathsBreakInLearning mebil
            JOIN dbo.EnglishAndMaths me on mebil.EnglishAndMathsKey = me.[Key]
            JOIN dbo.ApprenticeshipLearning l ON me.LearningKey = l.[Key]
            JOIN dbo.ApprenticeshipEpisode e ON l.[Key] = e.LearningKey
            WHERE e.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);
 
            /*===========================================================
            6. Delete English and Maths
            ===========================================================*/
            DELETE me
            FROM dbo.EnglishAndMaths me
            JOIN dbo.ApprenticeshipLearning l ON me.LearningKey = l.[Key]
            JOIN dbo.ApprenticeshipEpisode e ON l.[Key] = e.LearningKey
            WHERE e.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);

            /*===========================================================
            7. Delete Episodes, Learning and Learners
            ===========================================================*/
            CREATE TABLE #LearningKeys (
                LearningKey UNIQUEIDENTIFIER NOT NULL,
                LearnerKey  UNIQUEIDENTIFIER NOT NULL
            );

            INSERT INTO #LearningKeys (LearningKey, LearnerKey)
            SELECT DISTINCT l.[Key], l.LearnerKey
            FROM dbo.ApprenticeshipLearning l
            JOIN dbo.ApprenticeshipEpisode e ON e.LearningKey = l.[Key]
            WHERE e.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);

            INSERT INTO #LearningKeys (LearningKey, LearnerKey)
            SELECT DISTINCT l.[Key], l.LearnerKey
            FROM dbo.ShortCourseLearning l
            JOIN dbo.ShortCourseEpisode e ON e.LearningKey = l.[Key]
            WHERE e.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);

            /*===========================================================
            8. Delete from Short Course tables
            ===========================================================*/
            DELETE sclh
            FROM History.ShortCourseLearningHistory sclh
            JOIN dbo.ShortCourseLearning scl ON sclh.LearningKey = scl.[Key]
            JOIN dbo.ShortCourseEpisode sce ON scl.[Key] = sce.LearningKey
            WHERE sce.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);

            DELETE scm
            FROM dbo.ShortCourseMilestone scm
            JOIN dbo.ShortCourseEpisode e ON scm.EpisodeKey = e.[Key]
            WHERE e.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);

            DELETE scls
            FROM dbo.ShortCourseLearningSupport scls
            JOIN dbo.ShortCourseEpisode e ON scls.EpisodeKey = e.[Key]
            WHERE e.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);

            DELETE e
            FROM dbo.ApprenticeshipEpisode e
            WHERE e.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);

            DELETE sce
            FROM dbo.ShortCourseEpisode sce
            WHERE sce.Ukprn in (@Ukprn1, @Ukprn2, @Ukprn3, @Ukprn4, @Ukprn5);

            DELETE l
            FROM dbo.ApprenticeshipLearning l
            JOIN #LearningKeys lk ON lk.LearningKey = l.[Key];

            DELETE scl
            FROM dbo.ShortCourseLearning scl
            JOIN #LearningKeys lk ON lk.LearningKey = scl.[Key];

            DELETE lr
            FROM dbo.Learner lr
            JOIN #LearningKeys lk ON lk.LearnerKey = lr.[Key];

            DROP TABLE #LearningKeys;
        ";

        _sqlServerClient.Execute(sql, new { Ukprn1 = ukprn1, Ukprn2 = ukprn2, Ukprn3 = ukprn3, Ukprn4 = ukprn4, Ukprn5 = ukprn5 });
    }
}
