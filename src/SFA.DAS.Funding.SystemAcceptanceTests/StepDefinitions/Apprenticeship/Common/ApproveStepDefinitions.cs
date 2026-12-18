using SFA.DAS.Funding.SystemAcceptanceTests.Hooks;
using System.Globalization;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Api;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Messaging;
using SFA.DAS.CommitmentsV2.Messages.Events;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Tokenisation;

namespace SFA.DAS.Funding.SystemAcceptanceTests.StepDefinitions.Apprenticeship.Common;

[Binding]
public class ApproveStepDefinitions(ScenarioContext context, ApprovalsStubClient approvalsStubClient)
{

    [Given(@"the apprenticeship learning is approved")]
    [When(@"the apprenticeship learning is approved")]
    [Given(@"the apprenticeship commitment is approved via the legacy route")]
    [When(@"the apprenticeship commitment is approved via the legacy route")]
    public async Task TheApprenticeshipCommitmentIsApproved()
    {
        var testData = context.Get<TestData>();
        await context.PublishApprenticeshipApprovedMessage(testData.CommitmentsApprenticeshipCreatedEvent);
    }

    [Given("Approvals will auto-approve a start date change from (.*) to (.*) for the learning")]
    [When("Approvals will auto-approve a start date change from (.*) to (.*) for the learning")]
    public async Task GivenApprovalsWillAutoApproveAStartDateChangeForTheLearning(TokenisableDateTime oldStartDate, TokenisableDateTime newStartDate)
    {
        var testData = context.Get<TestData>();
        await approvalsStubClient.SetUpAutoApproval(testData.LearningKey, oldStartDate.Value, newStartDate.Value);
    }

    /// <summary>
    /// Sends the event Approvals publishes when the employer approves a pending change. Approves the prices SLD last
    /// submitted
    /// </summary>
    [When("we are informed that the employer has approved the price change")]
    public async Task WhenWeAreInformedThatTheEmployerHasApprovedThePriceChange()
    {
        var testData = context.Get<TestData>();

        var submitted = testData.UpdateLearnerData
            ?? throw new InvalidOperationException("No updated learner data has been submitted, so there is no price change to approve");

        var onProgramme = submitted.Delivery.OnProgramme
            .OrderByDescending(x => x.AimSequenceNumber)
            .ThenByDescending(x => x.StartDate)
            .First();

        var learningChangeApprovedEvent = new LearningChangeApprovedEvent
        {
            LearningKey = testData.LearningKey,
            ApprenticeshipId = testData.CommitmentsApprenticeshipCreatedEvent.ApprenticeshipId,
            Changes = new List<LearningChangeEvent.Change>(),
            Prices = onProgramme.Costs
                .OrderBy(x => x.FromDate)
                .Select(x => new LearningChangeEvent.Price
                {
                    TrainingPrice = x.TrainingPrice,
                    AssessmentPrice = x.EpaoPrice,
                    EffectiveFrom = x.FromDate.GetValueOrDefault().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                })
                .ToList()
        };

        await TestServiceBus.Das.SendLearningChangeApprovedMessage(learningChangeApprovedEvent);
    }
}
