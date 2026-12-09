@nonparallelizable @getLearnersForProvider
Feature: GetLearnersForProvider

In order to keep DAS in sync with learners details reported in the ILR
As SLD
I want to know learners already on the apprenticeship service
So that DAS is kept up-to-date with latest data in the ILR

@regression
Scenario: Get Learners for provider
	Given 3 approved and 2 unapproved learners exist for the provider in the current academic year
	When SLD want to know the learners already on Apprenticeship service for a provider
	Then all approved and active learners for the provider are returned in the response
	And the approved learners are returned in the response and the unapproved learners are not
