Feature: RecalculateEarningsFollowingChangeOfPlannedEndDate

As the dfe
I want to know when the learning planned date has changed for an apprenticeship
So that earnings and [payments can be recalculated based on the latest data 


Example 1: Planned End date moves earlier
Example 2: Planned End date moves later


@regression @ignoreInPREPRODandPP
Scenario: Planned End Date change; recalc earnings
	Given an apprenticeship has a start date of <start_date>, a planned end date of <end_date>, an agreed price of <agreed_price>, and a training code <training_code>
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	When SLD record on-programme cost as total price <agreed_price> from date <start_date> to date <new_end_date>
	And SLD submit updated learners details (with autoapprove)
	Then the earnings are recalculated based on the new expected earnings <new_expected_earnings>
	And the history of old earnings is maintained with <old_inst_amount>
	And the ActualStartDate <start_date> and PlannedEndDate <new_end_date> are updated on earnings entity
	And an end date changed event is published to approvals with end date <new_end_date>
	And an approved learning updated event is published to approvals
	And the apprenticeship earnings are marked as payable
	And the apprenticeship earnings event is sent to payments
	And apprenticeship on-programme earnings of <new_expected_earnings> are sent to payments from periods <payment_periods>

Examples:
	| start_date      | end_date               | agreed_price | training_code | new_end_date           | old_inst_amount | new_expected_earnings | payment_periods                  |
	| currentAY-08-23 | currentAYPlusTwo-08-23 | 15000        | 2             | nextAY-05-23           | 500             | 571.42857             | currentAY-R01 to nextAY-R09      |
	| currentAY-08-26 | nextAy-04-26           | 15000        | 2             | currentAYPlusTwo-08-26 | 600             | 500                   | currentAY-R01 to nextAY-R12      |

@regression @ignoreInPREPRODandPP
Scenario: Planned End Date change within the same calendar month; earnings unchanged and remain payable
	Given an apprenticeship has a start date of <start_date>, a planned end date of <end_date>, an agreed price of <agreed_price>, and a training code <training_code>
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	When SLD record on-programme cost as total price <agreed_price> from date <start_date> to date <new_end_date>
	And SLD submit updated learners details (with autoapprove)
	Then the ActualStartDate <start_date> and PlannedEndDate <new_end_date> are updated on earnings entity
	And an end date changed event is published to approvals with end date <new_end_date>
	And an approved learning updated event is published to approvals
	And the apprenticeship earnings are marked as payable
	And the apprenticeship earnings event is sent to payments
	And apprenticeship on-programme earnings of <inst_amount> are sent to payments from periods <payment_periods>

Examples:
	| start_date      | end_date               | agreed_price | training_code | new_end_date           | inst_amount | payment_periods             |
	| currentAY-08-23 | currentAYPlusTwo-08-23 | 15000        | 2             | currentAYPlusTwo-08-10 | 500         | currentAY-R01 to nextAY-R12 |
