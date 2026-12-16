using NUnit.Framework.Interfaces;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Data.Models;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Extensions;
using SFA.DAS.Funding.SystemAcceptanceTests.Support.Tokenisation;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;

namespace SFA.DAS.Funding.SystemAcceptanceTests.Support.Assertions
{
    public class ShortCourseEarningsAndPaymentsAssertionHelper(ScenarioContext context, EarningsSqlClient earningsSqlClient, LearningSqlClient learningSqlClient)
    {
        public async Task AssertAllEarningsRemoved()
        {
            await WaitHelper.WaitForIt(() =>
            {
                var testData = context.Get<TestData>();

                var earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                var dbValid = earningsModel?.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)?.EarningsProfile?.Instalments?.All(x => !x.IsPayable) ?? true;

                var commandValid = AssertAgainstPaymentsCommand(c => !c.Command.Earnings.Any());

                return dbValid && (!testData.ExpectGrowthAndSkillsPaymentsEvent || commandValid);
            }, "Failed to verify that all earnings were removed in the earnings db.");
        }

        public async Task AssertRemainingCompletionEarningRemoved()
        {
            var testData = context.Get<TestData>();

            await WaitHelper.WaitForIt(() =>
            {
                var earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                var instalments = earningsModel?.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)?.EarningsProfile?.Instalments;
                var dbValid = instalments != null && instalments.All(x => x.Type != "LearningComplete" || !x.IsPayable);

                var commandValid = AssertAgainstPaymentsCommand(c => c.Command.Earnings.All(e => e.PricePeriods.All(p => p.Periods.All(ep => ep.EarningType != EarningType.Completion))));

                return dbValid && (!testData.ExpectGrowthAndSkillsPaymentsEvent || commandValid);
            }, "Failed to verify that the completion earning was removed in the earnings db.");
        }

        public async Task Assert30PercentMilestoneEarningRemoved()
        {
            var testData = context.Get<TestData>();

            await WaitHelper.WaitForIt(() =>
            {
                var earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                var instalments = earningsModel?.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)?.EarningsProfile?.Instalments;
                var dbValid = instalments != null && instalments.All(x => x.Type != "ThirtyPercentLearningComplete" || !x.IsPayable);

                var commandValid = AssertAgainstPaymentsCommand(c => c.Command.Earnings.All(e => e.PricePeriods.All(p => p.Periods.All(ep => ep.EarningType != EarningType.Milestone1))));

                return dbValid && (!testData.ExpectGrowthAndSkillsPaymentsEvent || commandValid);
            }, "Failed to verify that the 30% milestone earning was removed in the earnings db.");
        }

        public async Task Assert30PercentMilestoneEarningRetained()
        {
            var testData = context.Get<TestData>();

            List<ShortCourseEarningsModel>? earningsModel = null;
            await WaitHelper.WaitForIt(() =>
            {
                earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                var instalments = earningsModel?.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)?.EarningsProfile?.Instalments;
                var dbValid = instalments != null && instalments.Any(x => x.Type == "ThirtyPercentLearningComplete" && x.IsPayable);

                var commandValid = AssertAgainstPaymentsCommand(c => c.Command.Earnings.Any(e => e.PricePeriods.Any(p => p.Periods.Any(ep => ep.EarningType == EarningType.Milestone1))));

                return dbValid && (!testData.ExpectGrowthAndSkillsPaymentsEvent || commandValid);
            }, "Failed to find short course earnings with 30% milestone earning in the earnings db.");

            var episode = earningsModel!.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent);

            var instalment = episode.EarningsProfile.Instalments.Single(x => x.Type == "ThirtyPercentLearningComplete" && x.IsPayable);
            var totalPrice = episode.CoursePrice;
            var expectedAmount = Math.Round(totalPrice * 0.3m, 5);

            Assert.AreEqual((double)expectedAmount, (double)instalment.Amount, 0.01, "The retained instalment is not the 30% milestone earning.");
        }

        public async Task AssertCompletionEarningGenerated()
        {
            var testData = context.Get<TestData>();

            await WaitHelper.WaitForIt(() =>
            {
                var earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                var instalments = earningsModel?.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)?.EarningsProfile?.Instalments;
                var dbValid = instalments != null && instalments.Any(x => x.Type == "LearningComplete" && x.IsPayable);

                var commandValid = AssertAgainstPaymentsCommand(c => c.Command.Earnings.Any(e => e.PricePeriods.Any(p => p.Periods.Any(ep => ep.EarningType == EarningType.Completion))));

                return dbValid && (!testData.ExpectGrowthAndSkillsPaymentsEvent || commandValid);
            }, "Failed to verify that the completion earning was generated in the earnings db.");
        }

        public async Task AssertMilestoneAndCompletionEarningsStatus(string milestoneStatus, string completionStatus)
        {
            var testData = context.Get<TestData>();
            
            bool milestoneExpected = milestoneStatus == "generated";
            bool completionExpected = completionStatus == "generated";

            List<ShortCourseEarningsModel>? earningsModel = null;
            await WaitHelper.WaitForIt(() =>
            {
                earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                var instalments = earningsModel?.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)?.EarningsProfile?.Instalments;
                
                bool dbMilestoneValid = false;
                bool dbCompletionValid = false;
                
                if (instalments != null)
                {
                    dbMilestoneValid = milestoneExpected 
                        ? instalments.Any(x => x.Type == "ThirtyPercentLearningComplete" && x.IsPayable) 
                        : instalments.All(x => x.Type != "ThirtyPercentLearningComplete" || !x.IsPayable);

                    dbCompletionValid = completionExpected 
                        ? instalments.Any(x => x.Type == "LearningComplete" && x.IsPayable) 
                        : instalments.All(x => x.Type != "LearningComplete" || !x.IsPayable);
                }
                else if (!milestoneExpected && !completionExpected)
                {
                    var dbValidNoMilestones = earningsModel?.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)?.EarningsProfile?.Instalments?.All(x => !x.IsPayable) ?? true;
                    dbMilestoneValid = dbValidNoMilestones;
                    dbCompletionValid = dbValidNoMilestones;
                }

                var dbValid = dbMilestoneValid && dbCompletionValid;

                var commandValid = false;

                if (testData.ExpectGrowthAndSkillsPaymentsEvent)
                {
                    var learnerKey = learningSqlClient.GetShortCourseLearning(testData.Uln)?.FirstOrDefault()?.Learner.Key;

                    GrowthAndSkillsPaymentsRecalculatedEvent growthAndSkillsPayments = GrowthAndSkillsPaymentsRecalculatedEventHandler.GetMessage(x => x.Command.Learner.LearnerKey == learnerKey);

                    testData.ShortCourseGrowthAndSkillsPaymentsEvent = growthAndSkillsPayments ?? testData.ShortCourseGrowthAndSkillsPaymentsEvent;

                    if (testData.ShortCourseGrowthAndSkillsPaymentsEvent != null)
                    {
                        var commandMilestoneValid = milestoneExpected
                            ? testData.ShortCourseGrowthAndSkillsPaymentsEvent.Command.Earnings.Any(e => e.PricePeriods.Any(p => p.Periods.Any(ep => ep.EarningType == EarningType.Milestone1)))
                            : testData.ShortCourseGrowthAndSkillsPaymentsEvent.Command.Earnings.All(e => e.PricePeriods.All(p => p.Periods.All(ep => ep.EarningType != EarningType.Milestone1)));

                        var commandCompletionValid = completionExpected
                            ? testData.ShortCourseGrowthAndSkillsPaymentsEvent.Command.Earnings.Any(e => e.PricePeriods.Any(p => p.Periods.Any(ep => ep.EarningType == EarningType.Completion)))
                            : testData.ShortCourseGrowthAndSkillsPaymentsEvent.Command.Earnings.All(e => e.PricePeriods.All(p => p.Periods.All(ep => ep.EarningType != EarningType.Completion)));

                        commandValid = commandMilestoneValid && commandCompletionValid;
                    }
                }

                return dbValid && (!testData.ExpectGrowthAndSkillsPaymentsEvent || commandValid);
            }, $"Failed to verify that milestone is '{milestoneStatus}' and completion is '{completionStatus}' in the earnings db.");

            if (milestoneExpected)
            {
                var episode = earningsModel!.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent);
                var instalment = episode.EarningsProfile.Instalments.Single(x => x.Type == "ThirtyPercentLearningComplete" && x.IsPayable);
                var totalPrice = episode.CoursePrice;
                var expectedAmount = Math.Round(totalPrice * 0.3m, 5);

                Assert.AreEqual((double)expectedAmount, (double)instalment.Amount, 0.01, "The retained instalment is not the 30% milestone earning.");
            }
        }

        public async Task AssertBasicShortCourseEarningsGenerated(long? ukprnOverride = null)
        {
            var testData = context.Get<TestData>();
            var ukprn = ukprnOverride ?? testData.Ukprn;

            var expectedCourse = testData.ShortCourseCreateUpdateRequests[ukprn]!.Delivery.OnProgramme.Single();
            var expectedStartDate = expectedCourse.StartDate;
            var expectedEndDate = expectedCourse.ExpectedEndDate;

            List<ShortCourseEarningsModel>? earningsModel = null;
            await WaitHelper.WaitForIt(() =>
            {
                earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                var dbValid = earningsModel?.GetEpisode(ukprn, expectedCourse.CourseCode)?.EarningsProfile?.Instalments?.Count == 2;

                var commandValid = AssertAgainstPaymentsCommand(c => c.Command.Earnings.Any(e => e.PricePeriods.Any(p => p.Periods.Any(ep => ep.EarningType == EarningType.Milestone1)))
                    && c.Command.Earnings.Any(e => e.PricePeriods.Any(p => p.Periods.Any(ep => ep.EarningType == EarningType.Completion))));

                return dbValid && (!testData.ExpectGrowthAndSkillsPaymentsEvent || commandValid);
            }, "Failed to find short course earnings entity in the earnings db.");

            var instalments = earningsModel!.GetEpisode(ukprn, expectedCourse.CourseCode).EarningsProfile.Instalments;

            var duration = (expectedEndDate - expectedStartDate).Days + 1;
            var daysToFirstPayment = (int)Math.Floor(duration * 0.3);
            var firstPaymentDate = expectedStartDate.AddDays(daysToFirstPayment);
            var secondPaymentDate = expectedEndDate;

            var expectedFirstPeriod = TableExtensions.Period[firstPaymentDate.ToString("MMMM")];
            var expectedFirstAcademicYear = Convert.ToInt16(TableExtensions.CalculateAcademicYear("0", firstPaymentDate));

            var expectedSecondPeriod = TableExtensions.Period[secondPaymentDate.ToString("MMMM")];
            var expectedSecondAcademicYear = Convert.ToInt16(TableExtensions.CalculateAcademicYear("0", secondPaymentDate));

            var firstInstalment = instalments.SingleOrDefault(x => x.DeliveryPeriod == expectedFirstPeriod && x.AcademicYear == expectedFirstAcademicYear);
            Assert.IsNotNull(firstInstalment, $"Could not find first instalment in period {expectedFirstPeriod} of AY {expectedFirstAcademicYear}");

            var secondInstalment = instalments.SingleOrDefault(x => x.DeliveryPeriod == expectedSecondPeriod && x.AcademicYear == expectedSecondAcademicYear);
            Assert.IsNotNull(secondInstalment, $"Could not find second instalment in period {expectedSecondPeriod} of AY {expectedSecondAcademicYear}");

            var totalPrice = earningsModel.GetEpisode(ukprn, expectedCourse.CourseCode).CoursePrice;

            var expectedFirstAmount = Math.Round(totalPrice * 0.3m, 5);
            var expectedSecondAmount = Math.Round(totalPrice * 0.7m, 5);

            Assert.AreEqual((double)expectedFirstAmount, (double)firstInstalment.Amount, 0.01, "First instalment amount does not match exactly 30% of total price.");
            Assert.AreEqual((double)expectedSecondAmount, (double)secondInstalment.Amount, 0.01, "Second instalment amount does not match exactly 70% of total price.");
        }

        public async Task AssertShortCourseEarningsSetToApproved()
        {
            var testData = context.Get<TestData>();

            List<ShortCourseEarningsModel>? earningsModel = null;
            await WaitHelper.WaitForIt(() =>
            {
                earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                var dbValid = earningsModel?.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent)?.EarningsProfile != null;

                var commandValid = AssertAgainstPaymentsCommand(c => true);

                return dbValid && (!testData.ExpectGrowthAndSkillsPaymentsEvent || commandValid);
            }, "Failed to find short course earnings entity in the earnings db.");

            Assert.IsTrue(earningsModel!.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent).EarningsProfile.IsApproved, "Short course earnings should be approved.");
        }

        public async Task AssertShortCourseEarningsAreGeneratedWithoutDuplication(long? ukprnOverride = null)
        {
            var testData = context.Get<TestData>();
            var ukprn = ukprnOverride ?? testData.Ukprn;
            var courseCode = testData.ShortCourseCreateUpdateRequests[ukprn]!.Delivery.OnProgramme.Single().CourseCode;

            List<ShortCourseEarningsModel>? earningsModel = null;
            await WaitHelper.WaitForIt(() =>
            {
                earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                var dbValid = earningsModel?.GetEpisode(ukprn, courseCode)?.EarningsProfile?.Instalments?.Count == 2;

                var commandValid = AssertAgainstPaymentsCommand(c => 
                {
                    var periods = c.Command.Earnings.SelectMany(e => e.PricePeriods).SelectMany(p => p.Periods).ToList();
                    return periods.Count == periods.DistinctBy(p => new { p.DeliveryPeriod, p.EarningType }).Count();
                });

                return dbValid && (!testData.ExpectGrowthAndSkillsPaymentsEvent || commandValid);
            }, "Failed to find short course earnings entity in the earnings db.");
            var instalments = earningsModel!.GetEpisode(ukprn, courseCode).EarningsProfile.Instalments;
            Assert.AreEqual(2, instalments.Count, "Expected exactly 2 instalments for the short course, but found a different count.");
        }

        public async Task AssertSecondInstalmentIsEarntInPeriod(TokenisablePeriod period, long? ukprnOverride = null)
        {
            var testData = context.Get<TestData>();
            var ukprn = ukprnOverride ?? testData.Ukprn;
            var courseCode = testData.ShortCourseCreateUpdateRequests[ukprn]!.Delivery.OnProgramme.Single().CourseCode;

            List<ShortCourseEarningsModel>? earningsModel = null;
            await WaitHelper.WaitForIt(() =>
            {
                earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                var dbValid = earningsModel?.GetEpisode(ukprn, courseCode)?.EarningsProfile?.Instalments?.Count == 2;

                var completionPeriod = period.Value.PeriodValue;
                var commandValid = AssertAgainstPaymentsCommand(c => c.Command.Earnings.SelectMany(e => e.PricePeriods).SelectMany(p => p.Periods).Any(ep => ep.EarningType == EarningType.Completion && ep.DeliveryPeriod == completionPeriod));

                return dbValid && (!testData.ExpectGrowthAndSkillsPaymentsEvent || commandValid);
            }, "Failed to find short course earnings entity in the earnings db.");

            var episode = earningsModel!.GetEpisode(ukprn, courseCode);

            var instalments = episode.EarningsProfile.Instalments;

            var expectedSecondPeriod = period.Value.PeriodValue;
            var expectedSecondAcademicYear = period.Value.AcademicYear;

            var secondInstalment = instalments.SingleOrDefault(x => x.DeliveryPeriod == expectedSecondPeriod && x.AcademicYear == expectedSecondAcademicYear);
            Assert.IsNotNull(secondInstalment, $"Could not find second instalment in period {expectedSecondPeriod} of AY {expectedSecondAcademicYear}");

            var totalPrice = episode.CoursePrice;
            var expectedSecondAmount = Math.Round(totalPrice * 0.7m, 5);

            Assert.AreEqual((double)expectedSecondAmount, (double)secondInstalment.Amount, 0.01, "Second instalment amount (70% of total price) not found in expected delivery period.");
        }

        public async Task AssertOnlyEarningsAreGeneratedForTheEarliestShortCourse()
        {
            var testData = context.Get<TestData>();
            
            List<ShortCourseEarningsModel>? earningsModel = null;
            await WaitHelper.WaitForIt(() =>
            {
                earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                var dbValid = earningsModel?.Count > 0;

                var commandValid = AssertAgainstPaymentsCommand(c => c.Command.Earnings.Count() == 1);

                return dbValid && (!testData.ExpectGrowthAndSkillsPaymentsEvent || commandValid);
            }, "Failed to find short course earnings entity in the earnings db.");

            Assert.AreEqual(1, earningsModel!.Count, "Expected exactly 1 episode for the earliest short course earnings, but found a different count.");
        }

        public async Task AssertUnapprovedEarningsGeneratedForNewCourse(long? ukprnOverride = null)
        {
            var testData = context.Get<TestData>();
            var ukprn = ukprnOverride ?? testData.Ukprn;
            var courseCode = testData.ProgressionCourseCode!;

            List<ShortCourseEarningsModel>? earningsModel = null;
            await WaitHelper.WaitForIt(() =>
            {
                earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                return earningsModel != null && earningsModel.Any(l => l.TrainingCode.Trim() == courseCode);
            }, $"Failed to find short course earnings for the new course {courseCode}.");

            var episode = earningsModel!.GetEpisode(ukprn, courseCode);
            Assert.IsFalse(episode.EarningsProfile.IsApproved, $"Expected earnings for the new course {courseCode} to be unapproved.");
            Assert.IsTrue(episode.EarningsProfile.Instalments.Any(), $"Expected instalments to be generated for the new course {courseCode}.");
        }

        public async Task AssertApprovedEarningsGeneratedForNewCourse()
        {
            var testData = context.Get<TestData>();
            var ukprn = testData.Ukprn;
            var courseCode = testData.ProgressionCourseCode!;

            List<ShortCourseEarningsModel>? earningsModel = null;
            await WaitHelper.WaitForIt(() =>
            {
                earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                return earningsModel != null && earningsModel.Any(l => l.TrainingCode.Trim() == courseCode);
            }, $"Failed to find short course earnings for the new course {courseCode}.");

            var episode = earningsModel!.GetEpisode(ukprn, courseCode);
            Assert.IsTrue(episode.EarningsProfile.IsApproved, $"Expected earnings for the new course {courseCode} to be approved.");
            Assert.IsTrue(episode.EarningsProfile.Instalments.Where(x=> x.Type == "ThirtyPercentLearningComplete" && x.IsPayable).Any(), $"Expected instalments to be generated for the new course {courseCode}.");
        }

        public void AssertOriginalCourseEarningsUnaffected(bool completionEarningExpected = true)
        {
            var testData = context.Get<TestData>();

            var earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
            var episode = earningsModel!.GetEpisode(testData.CommitmentsApprenticeshipCreatedEvent);

            Assert.IsTrue(episode.EarningsProfile.IsApproved, "Expected the original course to remain approved.");
            Assert.IsTrue(episode.EarningsProfile.Instalments.Any(x => x.Type == "ThirtyPercentLearningComplete" && x.IsPayable), "Expected the original course's 30% milestone earning to remain unaffected.");

            if (completionEarningExpected)
                {
                Assert.IsTrue(episode.EarningsProfile.Instalments.Any(x => x.Type == "LearningComplete" && x.IsPayable), "Expected the original course's completion earning to remain unaffected.");
            }
            else
            {
                Assert.IsFalse(episode.EarningsProfile.Instalments.Any(x => x.Type == "LearningComplete" && x.IsPayable), "Expected the original course's completion earning to be removed.");
            }
        }

        public async Task AssertEarningsAreStillRecordedAgainstTheFirstProvider()
        {
            var testData = context.Get<TestData>();
            var ukprn = testData.Ukprn;
            var courseCode = testData.ShortCourseCreateUpdateRequests[ukprn]!.Delivery.OnProgramme.Single().CourseCode;

            List<ShortCourseEarningsModel>? earningsModel = null;
            await WaitHelper.WaitForIt(() =>
            {
                earningsModel = earningsSqlClient.GetShortCourseEarningsEntityModel(testData.Uln);
                var dbValid = earningsModel?.Count > 0;

                var commandValid = AssertAgainstPaymentsCommand(c => c.Command.UKPRN == ukprn);

                return dbValid && (!testData.ExpectGrowthAndSkillsPaymentsEvent || commandValid);
            }, "Failed to find short course earnings entity in the earnings db.");

            Assert.DoesNotThrow(() => earningsModel!.GetEpisode(ukprn, courseCode), "The earnings were not recorded against the first provider's UKPRN.");
        }

        private bool AssertAgainstPaymentsCommand(Func<GrowthAndSkillsPaymentsRecalculatedEvent, bool> predicate)
        {
            var testData = context.Get<TestData>();

            var commandValid = testData.ShortCourseGrowthAndSkillsPaymentsEvent != null && predicate.Invoke(testData.ShortCourseGrowthAndSkillsPaymentsEvent);

            if (!commandValid)
            {
                var learnerKey = learningSqlClient.GetShortCourseLearning(testData.Uln)?.First().Learner.Key;

                GrowthAndSkillsPaymentsRecalculatedEvent growthAndSkillsPayments = GrowthAndSkillsPaymentsRecalculatedEventHandler.GetMessage(x => x.Command.Learner.LearnerKey == learnerKey);
                testData.ShortCourseGrowthAndSkillsPaymentsEvent = growthAndSkillsPayments ?? testData.ShortCourseGrowthAndSkillsPaymentsEvent;

                commandValid = testData.ShortCourseGrowthAndSkillsPaymentsEvent != null && predicate.Invoke(testData.ShortCourseGrowthAndSkillsPaymentsEvent);
            }

            return commandValid;
        }
    }
}
