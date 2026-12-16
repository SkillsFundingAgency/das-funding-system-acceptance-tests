using SFA.DAS.CommitmentsV2.Messages.Events;
using SFA.DAS.CommitmentsV2.Types;
using SFA.DAS.Funding.SystemAcceptanceTests.Helpers;
using SFA.DAS.Funding.SystemAcceptanceTests.Hooks;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;
using SFA.DAS.Funding.SystemAcceptanceTests.TestSupport;
using CMT = SFA.DAS.CommitmentsV2.Messages.Events;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Messaging;

internal static class ApprenticeshipEventHelper
{
    internal static ApprenticeshipCreatedEvent CreateApprenticeshipCreatedMessageWithCustomValues(this ScenarioContext context, DateTime actualStartDate, DateTime plannedEndDate, decimal agreedPrice, string trainingCode)
    {
        var fixture = new Fixture();
        var testData = context.Get<TestData>();
        var scenarioTitle = context.ScenarioInfo.Title.Length > 50 ? context.ScenarioInfo.Title.Substring(0, 50) : context.ScenarioInfo.Title;

        return fixture.Build<ApprenticeshipCreatedEvent>()
           .With(_ => _.StartDate, new DateTime(actualStartDate.Year, actualStartDate.Month, 1))
           .With(_ => _.ActualStartDate, actualStartDate)
           .With(_ => _.FirstName, "Sys acceptance test")
           .With(_ => _.LastName, scenarioTitle)
           .With(_ => _.EndDate, plannedEndDate)
           .With(_ => _.PriceEpisodes, new PriceEpisodeHelper().CreateSinglePriceEpisodeUsingStartDate(actualStartDate, agreedPrice))
           .With(_ => _.Uln, testData.Uln)
           .With(_ => _.TrainingCode, trainingCode)
           .With(_ => _.ApprenticeshipEmployerTypeOnApproval, ApprenticeshipEmployerType.Levy)
           .With(_ => _.AccountId, 3871)
           .With(_ => _.TransferSenderId, (long?)null)
           .With(_ => _.DateOfBirth, DateTime.Now.AddYears((-25)))
           .With(_ => _.IsOnFlexiPaymentPilot, true)
           .With(_ => _.TrainingCourseVersion, "1.0")
           .With(_ => _.ProviderId, testData.Ukprn)
           .With(_ => _.ApprenticeshipId, TestIdentifierProvider.GetNextApprovalsApprenticeshipId())
           .Create();
    }

    internal static ApprenticeshipCreatedEvent UpdateApprenticeshipCreatedMessageWithDoB(ApprenticeshipCreatedEvent apprenticeshipCreatedEvent, DateTime dob)
    {
        apprenticeshipCreatedEvent.DateOfBirth = dob;
        return apprenticeshipCreatedEvent;
    }

    internal static ApprenticeshipCreatedEvent UpdateApprenticeshipCreatedMessageWithEmployerType(ApprenticeshipCreatedEvent apprenticeshipCreatedEvent, ApprenticeshipEmployerType employerType)
    {
        apprenticeshipCreatedEvent.ApprenticeshipEmployerTypeOnApproval = employerType;
        return apprenticeshipCreatedEvent;
    }

    internal static async Task PublishApprenticeshipApprovedMessage(this ScenarioContext context, ApprenticeshipCreatedEvent apprenticeshipCreatedEvent)
    {
        var learningSqlClient = new LearningSqlClient();

        var testData = context.Get<TestData>();

        await TestServiceBus.Das.SendApprenticeshipApprovedMessage(apprenticeshipCreatedEvent);

        await WaitHelper.WaitForIt(() =>
        {
            var learning = learningSqlClient.TryGetApprenticeshipByUln(apprenticeshipCreatedEvent.Uln);
            if (learning is null || !learning.Episodes.Any(e => e.ApprovalsApprenticeshipId == apprenticeshipCreatedEvent.ApprenticeshipId))
            {
                return false;
            }
            testData.LearningKey = learning.Key;
            return true;
        }, "Failed to find approved apprenticeship in Learning");

    }
}