Feature: CreateApprenticeship

Test various apprenticeship created behaviours

Scenario: Only inform Approvals of the course with the earliest start date when a learner has multiple onprogramme deliveries
	Given SLD inform us of a learner with with 2 onprogramme deliveries
	Then only inform Approvals of the course with the earliest start date
	And Approvals are informed the learner is paid via our earnings calc

# FLP-2079
Scenario: Learner with approved apprenticeship history does not have unapproved earnings calculated
    Given an apprenticeship has a start date of currentAY-08-01, a planned end date of currentAY-07-31, an agreed price of 15000, and a training code 241
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
    When an apprenticeship has a start date of currentAY-08-01, a planned end date of currentAY-07-31, an agreed price of 15000, and a training code 615
	Then no earnings are calculated for the apprenticeship with training code 615

# Inform Approvals of learners that have withdrawn
@regression @ignoreInPREPRODandPP
Scenario: Inform Approvals when a new learner paid via our earnings calc has withdrawn
	Given an apprenticeship has a start date of currentAY-08-01, a planned end date of nextAY-07-31, an agreed price of 15000, and a training code 2
	And a draft apprenticeship learning is created
	And SLD record on-programme cost as total price 15000 from date currentAY-08-01 to date nextAY-07-31
	And Learning withdrawal date is recorded on currentAY-11-15
	When SLD submit updated learners details
	Then Approvals are informed the learner has withdrawn on currentAY-11-15

# Inform Approvals of learners that have completed
@regression @ignoreInPREPRODandPP
Scenario: Inform Approvals when a new learner paid via our earnings calc has completed
	Given an apprenticeship has a start date of currentAY-08-01, a planned end date of currentAY-07-31, an agreed price of 15000, and a training code 1
	And a draft apprenticeship learning is created
	And Learning Completion is recorded on currentAY-06-15
	And Learning Achievement date is recorded on currentAY-07-22
	And SLD record on-programme cost as total price 15000 from date currentAY-08-01 to date currentAY-07-31
	When SLD submit updated learners details
	Then Approvals are informed the learner has completed on currentAY-06-15
