using SFA.DAS.Funding.SystemAcceptanceTests.Helpers;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Builders;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Tokenisation;

namespace SFA.DAS.Funding.SystemAcceptanceTests.StepDefinitions.ShortCourse;

[Binding]
public class ShortCourseAddSteps(ScenarioContext context, LearnerDataOuterApiClient learnerDataOuterApiHelper)
{
    [Given(@"SLD informs us of a new learner with a short course start date (.*)")]
    public async Task GivenANewLearnerWithAShortCourse(TokenisableDateTime startDate)
    {
        StartNewLearner();
        await AddShortCourse(startDate.Value); 
    }

    [Given("SLD informs us of a new learner with an invalid short course start date (.*)")]
    public async Task GivenSLDInformsUsOfANewLearnerWithAnInvalidShortCourse(TokenisableDateTime startDate)
    {
        var testData = StartNewLearner();

        var shortCourseRequest = new ShortCourseLearnerDataBuilder(testData)
            .WithStartDate(startDate.Value)
            .WithEndDate(startDate.Value.AddMonths(3))
            .WithCourseCode("INVALID_COURSE")
            .Build();

        var response = await learnerDataOuterApiHelper.AddShortCourseLearnerDataWithResponse(testData.Ukprn, shortCourseRequest);
        context.Set(response, "InvalidShortCourseResponse");
    }

    [Then(@"the short course POST returns an error response")]
    public void ThenTheShortCoursePOSTReturnsAnErrorResponse()
    {
        var response = context.Get<HttpResponseMessage>("InvalidShortCourseResponse");
        Assert.IsFalse(response.IsSuccessStatusCode, $"Expected an error status code but got {response.StatusCode}");
    }

    [When("SLD inform us that the same learner has been reinstated by the training provider")]
    public async Task SLDInformUsThatTheSameLearnerHasBeenReinstatedByTheTrainingProvider()
    {
        var testData = context.Get<TestData>();
        await AddShortCourse(testData.ShortCourseCreateUpdateRequests[testData.Ukprn].Delivery.OnProgramme.First().StartDate);
    }

    [Given(@"SLD informs us of a new learner with a short course starting on (.*) and ending on (.*)")]
    public async Task GivenANewLearnerWithAShortCourseExplicitEndDate(TokenisableDateTime startDate, TokenisableDateTime endDate)
    {
        StartNewLearner();
        await AddShortCourse(startDate.Value, endDate.Value);
    }

    [When(@"SLD informs us of a short course for the learner starting on (.*)")]
    public async Task WhenTheProviderAddsAShortCourseForTheLearnerStartingOn(TokenisableDateTime startDate)
    {
        await AddShortCourse(startDate.Value);
    }

    // Starts a fresh TestData (and ULN) for a new learner, keeping the scenario's UKPRN: a tag hook such as
    // @shortCourseGetData sets it before the scenario runs, and a plain new TestData would reset it to the default
    private TestData StartNewLearner()
    {
        var testData = new TestData(TestIdentifierProvider.GetNextUln()) { Ukprn = context.Get<TestData>().Ukprn };
        context.Set(testData);
        return testData;
    }

    private async Task AddShortCourse(DateTime startDate, DateTime? endDate = null)
    {
        endDate ??= startDate.AddMonths(3);

        var testData = context.Get<TestData>();

        var shortCourseRequest = new ShortCourseLearnerDataBuilder(testData)
            .WithStartDate(startDate)
            .WithEndDate(endDate.Value)
            .Build();

        testData.ShortCourseCreateUpdateRequests[testData.Ukprn] = shortCourseRequest;

        await learnerDataOuterApiHelper.AddShortCourseLearnerData(testData.Ukprn, shortCourseRequest);

        testData.ShortCourseCreateUpdateRequests[testData.Ukprn] = shortCourseRequest;
    }

    [Given(@"SLD informs us of a the same new short course learner again")]
    public async Task GivenTheSameNewShortCourseLearner()
    {
        var testData = context.Get<TestData>();
        await learnerDataOuterApiHelper.AddShortCourseLearnerData(testData.Ukprn, testData.ShortCourseCreateUpdateRequests[testData.Ukprn]!);
    }

    [When(@"SLD informs us of a change to the short course dates pre approval")]
    public async Task WhenTheProviderChangesShortCourseDatesPreApproval()
    {
        var testData = context.Get<TestData>();

        var newStartDate = testData.ShortCourseCreateUpdateRequests[testData.Ukprn].Delivery.OnProgramme.Single().StartDate.AddMonths(2);
        var newEndDate = newStartDate.AddMonths(4);

        var shortCourseRequest = new ShortCourseLearnerDataBuilder(testData)
            .WithStartDate(newStartDate)
            .WithEndDate(newEndDate)
            .Build();

        await learnerDataOuterApiHelper.AddShortCourseLearnerData(testData.Ukprn, shortCourseRequest);

        testData.ShortCourseCreateUpdateRequests[testData.Ukprn] = shortCourseRequest;
    }

    [When(@"SLD informs us of a short course for the learner starting on (.*) with updated learner details")]
    public async Task WhenTheProviderAddsAShortCourseForTheLearnerInTheCurrentAcademicYearWithUpdatedLearnerDetails(TokenisableDateTime startDate, Table table)
    {
        var testData = context.Get<TestData>();
        
        var row = table.Rows[0];
        var firstName = row["FirstName"];
        var lastName = row["LastName"];
        var emailAddress = row["EmailAddress"];
        var dateOfBirth = DateTime.Parse(row["DateOfBirth"]);

        var endDate = startDate.Value.AddMonths(3);

        var shortCourseRequest = new ShortCourseLearnerDataBuilder(testData)
            .WithStartDate(startDate.Value)
            .WithEndDate(endDate)
            .WithLearnerDetails(firstName, lastName, emailAddress)
            .WithDateOfBirth(dateOfBirth)
            .Build();

        await learnerDataOuterApiHelper.AddShortCourseLearnerData(testData.Ukprn, shortCourseRequest);

        testData.ShortCourseCreateUpdateRequests[testData.Ukprn] = shortCourseRequest;
    }

    [Given(@"SLD informs us the short course learning was completed on (.*)")]
    [When(@"SLD informs us the short course learning was completed on (.*)")]
    public async Task WhenSLDInformsUsTheShortCourseLearningHasCompletedOn(TokenisableDateTime completionDate)
    {
        var testData = context.Get<TestData>();

        var shortCourseRequest = testData.ShortCourseCreateUpdateRequests[testData.Ukprn];
        shortCourseRequest.Delivery.OnProgramme.Single().CompletionDate = completionDate.Value;

        await learnerDataOuterApiHelper.AddShortCourseLearnerData(testData.Ukprn, shortCourseRequest);
    }

    [Given(@"SLD informs us the short course learning has completed on (.*) if applicable")]
    [When(@"SLD informs us the short course learning has completed on (.*) if applicable")]
    public async Task WhenSLDInformsUsTheShortCourseLearningHasCompletedOnIfApplicable(string completionDate)
    {
        if (completionDate == "N/A" || string.IsNullOrWhiteSpace(completionDate)) return;

        await WhenSLDInformsUsTheShortCourseLearningHasCompletedOn(TokenisableDateTime.FromString(completionDate));
    }

    [Given(@"SLD informs us the short course learning has withdrawn on (.*) if applicable")]
    [When(@"SLD informs us the short course learning has withdrawn on (.*) if applicable")]
    public async Task SLDInformsUsTheShortCourseLearningHasWithdrawn(TokenisableDateTime withdrawalDate)
    {
        var testData = context.Get<TestData>();

        var shortCourseRequest = testData.ShortCourseCreateUpdateRequests[testData.Ukprn];
        shortCourseRequest.Delivery.OnProgramme.Single().WithdrawalDate = withdrawalDate.Value;

        await learnerDataOuterApiHelper.AddShortCourseLearnerData(testData.Ukprn, shortCourseRequest);
    }

    [When(@"SLD informs us the short course changes provider")]
    public async Task WhenSLDInformsUsTheShortCourseChangesProvider()
    {
        var testData = context.Get<TestData>();
        var shortCourseRequest = testData.ShortCourseCreateUpdateRequests[testData.Ukprn];

        var response = await learnerDataOuterApiHelper.AddShortCourseLearnerDataWithResponse(Constants.AlternativeUkPrn, shortCourseRequest);
        context.Set(response, "ShortCourseChangeProviderResponse");
    }

    [Then(@"the second POST call returns gracefully")]
    public void ThenTheSecondPOSTCallReturnsGracefully()
    {
        var response = context.Get<HttpResponseMessage>("ShortCourseChangeProviderResponse");
        Assert.IsTrue(response.IsSuccessStatusCode, $"Expected success status code but got {response.StatusCode}");
    }

    [Given(@"SLD informs us of a the same learner with a short course starting on (.*)")]
    public async Task GivenSLDInformsUsOfTheSameLearnerWithAShortCourseStartingOn(TokenisableDateTime startDate)
    {
        var testData = context.Get<TestData>();
        var endDate = startDate.Value.AddMonths(3);

        var shortCourseRequest = ShortCourseLearnerDataBuilder.CreateNew(testData)
            .WithStartDate(startDate.Value)
            .WithEndDate(endDate)
            .WithCourseCode("ZSC00005")
            .Build();

        context.Set(shortCourseRequest, "SecondaryShortCourseRequest");

        await learnerDataOuterApiHelper.AddShortCourseLearnerData(testData.Ukprn, shortCourseRequest);
    }

    [Given(@"the training provider recorded that the 30% milestone has been reached pre-approval")]
    public async Task GivenTheTrainingProviderRecordedThatThe30PercentMilestoneHasBeenReachedPreApproval()
    {
        var testData = context.Get<TestData>();
        var shortCourseRequest = testData.ShortCourseCreateUpdateRequests[testData.Ukprn];
        
        var builder = new ShortCourseLearnerDataBuilder(testData)
            .WithStartDate(shortCourseRequest.Delivery.OnProgramme.Single().StartDate)
            .WithEndDate(shortCourseRequest.Delivery.OnProgramme.Single().ExpectedEndDate)
            .WithMilestone(LearnerDataOuterApiClient.Milestone.ThirtyPercentLearningComplete);

        var updatedRequest = builder.Build();
        await learnerDataOuterApiHelper.AddShortCourseLearnerData(testData.Ukprn, updatedRequest);
        testData.ShortCourseCreateUpdateRequests[testData.Ukprn] = updatedRequest;
    }

    [Given(@"the training provider also recorded that the learner completed pre-approval")]
    [Given(@"the training provider recorded that the learner completed pre-approval")]
    public async Task GivenTheTrainingProviderAlsoRecordedThatTheLearnerCompletedPreApproval()
    {
        var testData = context.Get<TestData>();
        var shortCourseRequest = testData.ShortCourseCreateUpdateRequests[testData.Ukprn];

        var builder = new ShortCourseLearnerDataBuilder(testData)
            .WithStartDate(shortCourseRequest.Delivery.OnProgramme.Single().StartDate)
            .WithEndDate(shortCourseRequest.Delivery.OnProgramme.Single().ExpectedEndDate)
            .WithMilestone(LearnerDataOuterApiClient.Milestone.ThirtyPercentLearningComplete)
            .WithCompletionDate(shortCourseRequest.Delivery.OnProgramme.Single().ExpectedEndDate);

        var updatedRequest = builder.Build();
        await learnerDataOuterApiHelper.AddShortCourseLearnerData(testData.Ukprn, updatedRequest);
        testData.ShortCourseCreateUpdateRequests[testData.Ukprn] = updatedRequest;
    }

    [Given(@"the training provider also recorded that the learner has withdrawn pre-approval")]
    [Given(@"the training provider recorded that the learner has withdrawn pre-approval")]
    public async Task TrainingProviderAlsoRecordedThatTheLearnerHasWithdrawnPreApproval()
    {
        var testData = context.Get<TestData>();
        var shortCourseRequest = testData.ShortCourseCreateUpdateRequests[testData.Ukprn];

        var builder = new ShortCourseLearnerDataBuilder(testData)
            .WithStartDate(shortCourseRequest.Delivery.OnProgramme.Single().StartDate)
            .WithEndDate(shortCourseRequest.Delivery.OnProgramme.Single().ExpectedEndDate)
            .WithMilestone(LearnerDataOuterApiClient.Milestone.ThirtyPercentLearningComplete)
            .WithWithdrawalDate(shortCourseRequest.Delivery.OnProgramme.Single().StartDate);

        var updatedRequest = builder.Build();
        await learnerDataOuterApiHelper.AddShortCourseLearnerData(testData.Ukprn, updatedRequest);
        testData.ShortCourseCreateUpdateRequests[testData.Ukprn] = updatedRequest;
    }
}
