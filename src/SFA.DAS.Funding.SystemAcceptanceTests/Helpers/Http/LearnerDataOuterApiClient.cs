using DC.ILR.FundingService.FM36.FundingOutput.Model.Output;
using Newtonsoft.Json;
using SFA.DAS.Funding.SystemAcceptanceTests.Helpers.Extensions;
using SFA.DAS.Funding.SystemAcceptanceTests.Infrastructure.Configuration;
using SFA.DAS.Funding.SystemAcceptanceTests.TestSupport;


namespace SFA.DAS.Funding.SystemAcceptanceTests.Helpers.Http
{
    public class LearnerDataOuterApiClient
    {
        private readonly HttpClient _apiClient;
        private readonly string _subscriptionKey;
        private readonly FundingConfig _fundingConfig;
        private readonly LearnerDataOuterUrlProvider _urlProvider;

        public LearnerDataOuterApiClient()
        {
            _fundingConfig = Configurator.GetConfiguration();
            var isLocal = string.Equals(Configurator.EnvironmentName, "LOCAL", StringComparison.OrdinalIgnoreCase);
            _urlProvider = new LearnerDataOuterUrlProvider(_fundingConfig.UseLegacyLearnerDataOuterUrls, isLocal);

            var baseUrl = _fundingConfig.OuterApiBaseUrl;
            _subscriptionKey = _fundingConfig.LearnerDataOuterApiSubscriptionKey;
            _apiClient = HttpClientProvider.GetClient(baseUrl, _fundingConfig.GetSecureGatewayConfig(x => x.LearnerDataOuterSecureUrl));
        }

        public async Task AddLearnerData(long ukprn, LearnerDataRequest learnerData)
        {
            var startDate = learnerData.Delivery.OnProgramme.FirstOrDefault()?.StartDate ?? DateTime.UtcNow;
            var ay = startDate.ToAcademicYearAndPeriod();
            var request = new HttpRequestMessage(HttpMethod.Post, _urlProvider.AddLearnerData(ukprn, ay.AcademicYear, ay.Period));
            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("X-Version", "1");

            var jsonContent = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(learnerData),
                System.Text.Encoding.UTF8,
                "application/json");

            request.Content = jsonContent;
            var response = await _apiClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

            }

            response.EnsureSuccessStatusCode();
        }

        public async Task AddShortCourseLearnerData(long ukprn, ShortCourseRequest requestBody, 
            short? academicYear = null)
        {
            var ay = requestBody.Delivery.OnProgramme.First().StartDate.ToAcademicYearAndPeriod();
            var academicYearValue = academicYear ?? ay.AcademicYear;
            var request = new HttpRequestMessage(HttpMethod.Post, _urlProvider.AddShortCourseLearnerData(ukprn, academicYearValue, ay.Period));
            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("X-Version", "1");

            var jsonContent = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(requestBody),
                System.Text.Encoding.UTF8,
                "application/json");

            request.Content = jsonContent;
            var response = await _apiClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
            }

            response.EnsureSuccessStatusCode();
        }

        public async Task<HttpResponseMessage> AddShortCourseLearnerDataWithResponse(long ukprn, ShortCourseRequest requestBody)
        {
            var ay = requestBody.Delivery.OnProgramme.First().StartDate.ToAcademicYearAndPeriod();
            var request = new HttpRequestMessage(HttpMethod.Post, _urlProvider.AddShortCourseLearnerDataWithResponse(ukprn, ay.AcademicYear, ay.Period));
            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("X-Version", "1");

            var jsonContent = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(requestBody),
                System.Text.Encoding.UTF8,
                "application/json");

            request.Content = jsonContent;
            return await _apiClient.SendAsync(request);
        }

        /// <summary>
        /// Gets the provider's learners for the year across every page. The endpoint is paged (20 a page by default),
        /// so reading only the first page misses learners once a provider has more than that.
        /// </summary>
        public async Task<GetLearnerResponse> GetLearners(long ukprn, int academicYear)
        {
            const int pageSize = 100; // the most the endpoint allows
            var combined = new GetLearnerResponse();
            GetLearnerResponse current;
            var page = 1;

            do
            {
                current = await GetLearnersPage(ukprn, academicYear, page, pageSize);
                combined.Learners.AddRange(current.Learners);
                page++;
            } while (page <= current.TotalPages);

            combined.Total = current.Total;
            combined.Page = 1;
            combined.PageSize = combined.Learners.Count;
            combined.TotalPages = 1;

            return combined;
        }

        private async Task<GetLearnerResponse> GetLearnersPage(long ukprn, int academicYear, int page, int pageSize)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, _urlProvider.GetLearners(ukprn, academicYear, page, pageSize));
            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("X-Version", "1");

            var response = await _apiClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

            }

            response.EnsureSuccessStatusCode();

            return JsonConvert.DeserializeObject<GetLearnerResponse>(await response.Content.ReadAsStringAsync())!;
        }

        public async Task<GetProviderRefDataResponse> GetProviderRefData(long ukprn)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, _urlProvider.GetProviderRefData(ukprn));
            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("X-Version", "1");

            var response = await _apiClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

            }

            response.EnsureSuccessStatusCode();

            return JsonConvert.DeserializeObject<GetProviderRefDataResponse>(await response.Content.ReadAsStringAsync())!;
        }

        /// <summary>
        /// Gets every page of the provider's approved short course learners for the academic year. The endpoint is paged, and
        /// the shared test provider has far more learners than fit on one page, so asserting on page 1 alone is unreliable.
        /// </summary>
        public async Task<GetLearnerResponse> GetShortCourseLearnerApprovedUlns(long ukprn, int academicYear)
        {
            const int pageSize = 100; // the most the endpoint allows
            var combined = new GetLearnerResponse();
            GetLearnerResponse current;
            var page = 1;

            do
            {
                current = await GetShortCourseLearnerApprovedUlnsPage(ukprn, academicYear, page, pageSize);
                combined.Learners.AddRange(current.Learners);
                page++;
            } while (page <= current.TotalPages);

            combined.Total = current.Total;
            combined.Page = 1;
            combined.PageSize = combined.Learners.Count;
            combined.TotalPages = 1;

            return combined;
        }

        private async Task<GetLearnerResponse> GetShortCourseLearnerApprovedUlnsPage(long ukprn, int academicYear, int page, int pageSize)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, _urlProvider.GetShortCourseLearnerApprovedUlns(ukprn, academicYear, page, pageSize));
            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("X-Version", "1");

            var response = await _apiClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

            }

            response.EnsureSuccessStatusCode();

            return JsonConvert.DeserializeObject<GetLearnerResponse>(await response.Content.ReadAsStringAsync())!;
        }

        public async Task UpdateShortCourseLearning(long ukprn, Guid learningKey, ShortCourseRequest requestData)
        {
            var ay = requestData.Delivery.OnProgramme.First().StartDate.ToAcademicYearAndPeriod();
            var request = new HttpRequestMessage(HttpMethod.Put, _urlProvider.UpdateShortCourseLearning(ukprn, learningKey, ay.AcademicYear, ay.Period));
            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("X-Version", "1");

            var jsonContent = new StringContent(
                JsonConvert.SerializeObject(requestData),
                System.Text.Encoding.UTF8,
                "application/json");

            request.Content = jsonContent;

            var response = await _apiClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
            }

            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Gets the provider's short course earnings for the period across every page. The endpoint is paged
        /// (20 a page by default), and a provider shared by the whole test run soon has more learners than that,
        /// so reading only the first page misses learners.
        /// </summary>
        public async Task<GetShortCourseEarningsResponse> GetShortCourseEarningsData(long ukprn, int collectionYear, byte collectionPeriod)
        {
            const int pageSize = 100; // the most the endpoint allows
            var combined = new GetShortCourseEarningsResponse();
            GetShortCourseEarningsResponse current;
            var page = 1;

            do
            {
                current = await GetShortCourseEarningsPage(ukprn, collectionYear, collectionPeriod, page, pageSize);
                combined.Learners.AddRange(current.Learners);
                page++;
            } while (page <= current.TotalPages);

            combined.Total = current.Total;
            combined.Page = 1;
            combined.PageSize = combined.Learners.Count;
            combined.TotalPages = 1;

            return combined;
        }

        private async Task<GetShortCourseEarningsResponse> GetShortCourseEarningsPage(long ukprn, int collectionYear, byte collectionPeriod, int page, int pageSize)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, _urlProvider.GetShortCourseEarningsData(ukprn, collectionYear, collectionPeriod, page, pageSize));
            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("X-Version", "1");

            var response = await _apiClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
            }

            response.EnsureSuccessStatusCode();

            return JsonConvert.DeserializeObject<GetShortCourseEarningsResponse>(await response.Content.ReadAsStringAsync())!;
        }

        public async Task UpdateLearning(long ukprn, Guid learningKey, UpdateLearnerRequest learningData)
        {
            var startDate = learningData.Delivery.OnProgramme.OrderByDescending(x => x.StartDate).FirstOrDefault()?.StartDate ?? DateTime.UtcNow;
            var ay = startDate.ToAcademicYearAndPeriod();
            var request = new HttpRequestMessage(HttpMethod.Put, _urlProvider.UpdateLearning(ukprn, learningKey, ay.AcademicYear, ay.Period));
            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("X-Version", "1");

            var jsonContent = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(learningData),
                System.Text.Encoding.UTF8,
                "application/json");

            var stringContent = await jsonContent.ReadAsStringAsync();

            request.Content = jsonContent;

            var response = await _apiClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
            }

            response.EnsureSuccessStatusCode();
        }

        private readonly object _tokenLock = new object();

        public async Task<List<FM36Learner>> GetFm36Block(long ukprn, int collectionYear, byte collectionPeriod)
        {
            var response = await GetFm36BlockHttpResponseMessage(ukprn, collectionYear, collectionPeriod);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, $"Expected HTTP 200 OK response from GetFm36Block request, but got {response.StatusCode}");
            return JsonConvert.DeserializeObject<List<FM36Learner>>(await response.Content.ReadAsStringAsync())!;
        }

        private static readonly TimeSpan Fm36RetryTimeout = TimeSpan.FromSeconds(30);
        private static readonly TimeSpan Fm36RetryDelay = TimeSpan.FromSeconds(1);

        public async Task<HttpResponseMessage> GetFm36BlockHttpResponseMessage(long ukprn, int collectionYear, byte collectionPeriod, int? pageSize = null, int? pageNumber = null)
        {
            var url = _urlProvider.GetFm36Block(ukprn, collectionYear, collectionPeriod, pageSize, pageNumber);

            // The FM36 endpoint returns data for the whole provider. If another test is part-way through removing a learner
            // for the same provider, Earnings can briefly still return that learner after Learning has dropped it, and the
            // outer API returns 400 BadRequest. This only happens in tests, so retry for a short time until the services catch up.
            var endTime = DateTime.UtcNow.Add(Fm36RetryTimeout);
            HttpResponseMessage response;

            while (true)
            {
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
                request.Headers.Add("Cache-Control", "no-cache");
                request.Headers.Add("X-Version", "1");
                response = await _apiClient.SendAsync(request);

                if (response.StatusCode != HttpStatusCode.BadRequest || DateTime.UtcNow >= endTime)
                {
                    break;
                }

                response.Dispose();
                await Task.Delay(Fm36RetryDelay);
            }

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, $"Expected HTTP 200 OK response from GetFm36Block request, but got {response.StatusCode}");

            return response;
        }

        public async Task DeleteLearner(long ukprn, Guid learningKey, short? academicYearOverride = null)
        {
            var academicYear = academicYearOverride ?? DateTime.UtcNow.ToAcademicYearAndPeriod().AcademicYear;
            var request = new HttpRequestMessage(HttpMethod.Delete, _urlProvider.DeleteLearner(ukprn, learningKey, academicYear));
            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("X-Version", "1");
            var response = await _apiClient.SendAsync(request);

            Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode, $"Expected HTTP 200 OK response from DeleteLearner request, but got {response.StatusCode}");
        }

        public async Task DeleteShortCourse(long ukprn, Guid learningKey, short? academicYearOverride = null)
        {
            var academicYear = academicYearOverride ?? DateTime.UtcNow.ToAcademicYearAndPeriod().AcademicYear;
            var request = new HttpRequestMessage(HttpMethod.Delete, _urlProvider.DeleteShortCourse(ukprn, learningKey, academicYear));
            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("X-Version", "1");
            var response = await _apiClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            Assert.AreEqual(
                HttpStatusCode.Accepted,
                response.StatusCode,
                $"Expected HTTP 202 Accepted response from DeleteShortCourse request, but got {response.StatusCode}. AcademicYear={academicYear}, LearnerKey={learningKey}, Url={request.RequestUri}, ResponseBody={content}");
        }

        public async Task<int> CallHealthCheck()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, _urlProvider.CallHealthCheck());
            request.Headers.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            request.Headers.Add("Cache-Control", "no-cache");
            request.Headers.Add("X-Version", "1");
            var response = await _apiClient.SendAsync(request);
            return (int)response.StatusCode;
        }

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
        {            public string LearnAimRef { get; set; }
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
    }
}