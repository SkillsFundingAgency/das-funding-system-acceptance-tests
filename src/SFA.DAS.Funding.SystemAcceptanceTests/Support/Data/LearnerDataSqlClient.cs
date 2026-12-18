namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Data
{
    public class LearnerDataSqlClient
    {
        private readonly SqlServerClient _sqlServerClient;

        public LearnerDataSqlClient()
        {
            var connectionString = Configurator.GetConfiguration().LearnerDataDbConnectionString;
            _sqlServerClient = SqlServerClientProvider.GetSqlServerClient(connectionString);
        }

        public void DeleteAllDataForUkprn()
        {
            _sqlServerClient.Execute($"DELETE FROM [dbo].[LearnerData] where [Ukprn] in ({Constants.UkPrn}, {Constants.AlternativeUkPrn}, {Constants.Fm36UkPrn}, {Constants.ShortCourseGetDataUkPrn}, {Constants.GetLearnersForProviderUkPrn})");
        }

        public LearnerData? GetLearnerData(long uln)
        {
            return
                _sqlServerClient.GetList<LearnerData>($"SELECT * FROM [dbo].[LearnerData] WHERE [ULN] = {uln}")
                .FirstOrDefault();
        }

        public LearnerData? GetLearnerData(long uln, int trainingCode)
        {
            return
                _sqlServerClient.GetList<LearnerData>($"SELECT * FROM [dbo].[LearnerData] WHERE [ULN] = {uln} AND [TrainingCode] = {trainingCode}")
                .FirstOrDefault();
        }

        public class LearnerData
        {
            public long ULN { get; set; }
            public long UKPRN { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public DateTime DoB { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime PlannedEndDate { get; set; }
            public int? PercentageLearningToBeDelivered { get; set; }
            public int EpaoPrice { get; set; }
            public int TrainingPrice { get; set; }
            public string? AgreementId { get; set; }
            public bool IsFlexiJob { get; set; }
            public int? PlannedOTJTrainingHours { get; set; }
            public int TrainingCode { get; set; }
            public string ConsumerReference { get; set; }
        }
    }
}
