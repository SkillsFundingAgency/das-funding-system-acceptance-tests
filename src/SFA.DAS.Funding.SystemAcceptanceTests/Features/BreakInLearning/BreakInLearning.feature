Feature: BreakInLearningIsRecordedNotIncludingReturn

As the Dfe
I want the apprenticeship earnings to be recalculated when a break in learning is recorded 
So that the provider does not accure earnings while the learner is on a break

@regression @ignoreInPREPRODandPP
#FLP-728 AC1
Scenario: Training provider records a break in learning without specifying a return
	Given an apprenticeship has a start date of currentAY-08-01, a planned end date of currentAY-07-31, an agreed price of 15000, and a training code 1
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	And the apprenticeship earnings event is sent to payments
	When SLD record on-programme cost as total price 15000 from date currentAY-08-01 to date currentAY-07-31
	And learning support is recorded from currentAY-08-01 to currentAY-07-31
	And SLD inform us of a break in learning with pause date currentAY-05-15
	And SLD submit updated learners details
	Then earnings are recalculated
	And the earnings after the delivery period 09 and academic year currentAY are soft deleted
	And learning support continues to be paid from periods currentAY-R01 to currentAY-R09
	And the apprenticeship earnings event is sent to payments
	And apprenticeship on-programme earnings are sent to payments from periods currentAY-R01 to currentAY-R09
	And apprenticeship learning support earnings are sent to payments from periods currentAY-R01 to currentAY-R09

@regression @ignoreInPREPRODandPP
#FLP-728 AC2
Scenario: Training provider corrects a previous break in learning without specifying a return
	Given an apprenticeship has a start date of currentAY-08-01, a planned end date of currentAY-07-31, an agreed price of 15000, and a training code 1
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	And the apprenticeship earnings event is sent to payments
	And SLD record on-programme cost as total price 15000 from date currentAY-08-01 to date currentAY-07-31
	And learning support is recorded from currentAY-08-01 to currentAY-07-31
	And SLD inform us of a break in learning with pause date currentAY-05-15
	And SLD submit updated learners details
	And earnings are recalculated
	And the apprenticeship earnings event is sent to payments
	And apprenticeship on-programme earnings are sent to payments from periods currentAY-R01 to currentAY-R09
	When SLD resubmits ILR
	And SLD record on-programme cost as total price 15000 from date currentAY-08-01 to date currentAY-07-31
	And learning support is recorded from currentAY-08-01 to currentAY-07-31
	And SLD inform us of a break in learning with pause date currentAY-06-20
	And SLD submit updated learners details
	Then earnings are recalculated
	And the earnings after the delivery period 10 and academic year currentAY are soft deleted
	And learning support continues to be paid from periods currentAY-R01 to currentAY-R10
	And the apprenticeship earnings event is sent to payments
	And apprenticeship on-programme earnings are sent to payments from periods currentAY-R01 to currentAY-R10
	And apprenticeship learning support earnings are sent to payments from periods currentAY-R01 to currentAY-R10

@regression @ignoreInPREPRODandPP
#FLP-728 AC3
Scenario: Training provider removes a previous break in learning
	Given an apprenticeship has a start date of currentAY-08-01, a planned end date of currentAY-07-31, an agreed price of 15000, and a training code 1
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	And the apprenticeship earnings event is sent to payments
	And SLD record on-programme cost as total price 15000 from date currentAY-08-01 to date currentAY-07-31
	And learning support is recorded from currentAY-08-01 to currentAY-07-31
	And SLD inform us of a break in learning with pause date currentAY-05-15
	And SLD submit updated learners details
	And earnings are recalculated
	And the apprenticeship earnings event is sent to payments
	And apprenticeship on-programme earnings are sent to payments from periods currentAY-R01 to currentAY-R09
	When SLD resubmits ILR
	And SLD record on-programme cost as total price 15000 from date currentAY-08-01 to date currentAY-07-31
	And learning support is recorded from currentAY-08-01 to currentAY-07-31
	And SLD submit updated learners details
	Then earnings are recalculated
	And earnings of 1000 are generated from periods currentAY-R01 to currentAY-R12
	And learning support earnings are generated from periods currentAY-R01 to currentAY-R12
	And the apprenticeship earnings event is sent to payments
	And apprenticeship on-programme earnings are sent to payments from periods currentAY-R01 to currentAY-R12
	And apprenticeship learning support earnings are sent to payments from periods currentAY-R01 to currentAY-R12

@regression @ignoreInPREPRODandPP
#FLP-728 AC1 - Added this scenario to cover BIL without learning support as there is an issue whereby the earnings recalculated event is nont published for pause, pause remove, and BIL return, to be fixed as part of FLP-1360.
Scenario: Training provider records a break in learning without specifying a return (no learning support)
	Given an apprenticeship has a start date of currentAY-08-01, a planned end date of currentAY-07-31, an agreed price of 15000, and a training code 1
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	And the apprenticeship earnings event is sent to payments
	When SLD record on-programme cost as total price 15000 from date currentAY-08-01 to date currentAY-07-31
	And SLD inform us of a break in learning with pause date currentAY-05-15
	And SLD submit updated learners details
	Then earnings are recalculated
	And the earnings after the delivery period 09 and academic year currentAY are soft deleted
	And the apprenticeship earnings event is sent to payments
	And apprenticeship on-programme earnings are sent to payments from periods currentAY-R01 to currentAY-R09