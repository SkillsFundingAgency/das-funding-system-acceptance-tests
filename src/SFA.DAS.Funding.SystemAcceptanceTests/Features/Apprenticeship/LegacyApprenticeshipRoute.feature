Feature: LegacyApprenticeshipRoute

The purpose of this test is to verify that Apprenticeships created via the "legacy" approval route - that is, records that are never
POSTed as a draft into Learning before being approved in Approvals - are still created in Learning, and are stored in Earnings with
no on-programme earnings (only the employer hiring grant, where eligible).

@regression
Scenario: Legacy approval route creates learning but does not generate on-programme earnings
	Given an apprenticeship has a start date of currentAY-08-23, a planned end date of nextAY-08-23, an agreed price of 15000, and a training code 2
	When the apprenticeship commitment is approved via the legacy route
	Then the learning is created
	And no earnings are generated for the apprenticeship
	# TODO 10.2: replace the line above with the line below once Earnings stores non-opted-in learnings
	#And the learning is stored in earnings without on-programme earnings
