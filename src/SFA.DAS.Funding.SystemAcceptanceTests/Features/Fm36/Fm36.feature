@nonparallelizable @fm36
Feature: Fm36

Retrieve Fm36 data

@regression @ignoreInPREPRODandPP
Scenario: Retrieve Valid Fm36 data
	Given an apprenticeship has a start date of <start_date>, a planned end date of <end_date>, an agreed price of <agreed_price>, and a training code <training_code>
	And the age at the start of the apprenticeship is <age>
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	When SLD record on-programme cost as total price <agreed_price> from date <start_date> to date <end_date>
	And SLD submit updated learners details
	And the fm36 data is retrieved for currentDate
	Then learner is found in the fm36 response

Examples:
	| start_date      | end_date        | agreed_price | training_code | age |
	| currentAY-08-01 | nextAY-07-31    |        15000 |             2 |  19 |
	| currentAY-08-01 | nextAY-07-31    |        15000 |             2 |  17 |
	| currentAY-08-01 | currentAY-07-31 |        15000 |             2 |  23 |
	| currentAY-08-01 | currentAY-07-31 |        15000 |           614 |  26 |
	| currentAY-08-01 | nextAY-08-31    |        15000 |             2 |  26 |



@regression @ignoreInPREPRODandPP
Scenario: Retrieve Fm36 data with Actual End Date
	Given an apprenticeship has a start date of <start_date>, a planned end date of <end_date>, an agreed price of <agreed_price>, and a training code <training_code>
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	When SLD record on-programme cost as total price <agreed_price> from date <start_date> to date <end_date>
	And Learning Completion is recorded on <completion_date>
	And Learning Achievement date is recorded on <completion_date>
	And SLD submit updated learners details
	And the fm36 data is retrieved for <completion_date>
	Then PriceEpisodeCompletionPayment for period <expected_completion_period> is amount <expected_completion_amount>

Examples:
	| start_date      | end_date        | agreed_price | training_code | completion_date | expected_completion_period | expected_completion_amount |
	| currentAY-08-01 | currentAY-07-31 |        15000 |           614 | currentAY-07-20 | currentAY-R12              |                       3000 |
	| currentAY-08-01 | currentAY-07-31 |        15000 |           614 | nextAY-08-20    | nextAY-R01                 |                       3000 |
	| currentAY-08-01 | nextAY-08-31    |        15000 |           614 | nextAY-08-20    | nextAY-R01                 |                       3000 |

@regression @ignoreInPREPRODandPP
Scenario: Retrieve Valid Fm36 data for learners aged 15
	Given an apprenticeship has a start date of <start_date>, a planned end date of <end_date>, an agreed price of <agreed_price>, and a training code <training_code>
	And the learner is aged <age> at the start of the apprenticeship
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	When SLD record on-programme cost as total price <agreed_price> from date <start_date> to date <end_date>
	And SLD submit updated learners details
	And the fm36 data is retrieved for currentDate
	Then incentives earnings are generated for learners aged 15

Examples:
	| start_date   | end_date     | agreed_price | training_code | age |
	| currentAY-08-01 | nextAY-11-15 |        15000 |             2 |  15 |


@regression @ignoreInPREPRODandPP
Scenario: Do not retrieve Fm36 data for future starts
	Given an apprenticeship has a start date of <start_date>, a planned end date of <end_date>, an agreed price of <agreed_price>, and a training code <training_code>
	And the learner is aged <age> at the start of the apprenticeship
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	When SLD record on-programme cost as total price <agreed_price> from date <start_date> to date <end_date>
	And SLD submit updated learners details
	And the fm36 data is retrieved for currentDate
	Then fm36 data does not exist for that apprenticeship

Examples:
	| start_date   | end_date               | agreed_price | training_code | age |
	| nextAy-08-01 | CurrentAyPlusTwo-11-15 |        15000 |             2 |  18 |

@regression @ignoreInPREPRODandPP
Scenario: Do not retrieve Fm36 data for learners with Actual Start Date in previous AY
	Given an apprenticeship has a start date of <start_date>, a planned end date of <end_date>, an agreed price of <agreed_price>, and a training code <training_code>
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	When SLD record on-programme cost as total price <agreed_price> from date <start_date> to date <end_date>
	And Learning Completion is recorded on <completion_date>
	And SLD submit updated learners details
	And the fm36 data is retrieved for oneYearFromNow
	Then fm36 data does not exist for that apprenticeship

Examples:
	| start_date      | end_date        | agreed_price | training_code | completion_date |
	| currentAY-08-01 | currentAY-07-31 |        15000 |             2 | currentAY-07-22 |
	| currentAY-08-01 | nextAY-07-31    |        15000 |             2 | currentAY-07-28 |


@regression @ignoreInPREPRODandPP
Scenario: Retrieve Fm36 data for Active learners
	Given an apprenticeship has a start date of <start_date>, a planned end date of <end_date>, an agreed price of <agreed_price>, and a training code <training_code>
	And the learner is aged <age> at the start of the apprenticeship
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	When SLD record on-programme cost as total price <agreed_price> from date <start_date> to date <end_date>
	And SLD submit updated learners details
	And the fm36 data is retrieved for currentDate
	Then learner is returned in the fm36 response

Examples:
	| start_date            | end_date               | agreed_price | training_code | age |
	| lastDayOfCurrentMonth | CurrentAyPlusTwo-11-15 |        15000 |            91 |  19 |

@regression @ignoreInPREPRODandPP
Scenario: Retrieve Valid Fm36 19-24 incentives data
	Given an apprenticeship has a start date of <start_date>, a planned end date of <end_date>, an agreed price of <agreed_price>, and a training code <training_code>
	And the age at the start of the apprenticeship is <age>
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	And SLD record on-programme cost as total price <agreed_price> from date <start_date> to date <end_date>
	And the apprentice is marked as a care leaver
	And SLD submit updated learners details
	When the fm36 data is retrieved for currentDate
	Then Incentive periods and dates are updated in the fm36 response

Examples:
	| start_date      | end_date        | agreed_price | training_code | age |
	| currentAY-08-01 | nextAY-07-31    |        15000 |             2 |  19 |
	| currentAY-08-01 | nextAY-07-31    |        15000 |             2 |  24 |

@regression @ignoreInPREPRODandPP
Scenario: Retrieve Valid Fm36 learning support data
	Given an apprenticeship has a start date of currentAY-08-01, a planned end date of currentAY-07-31, an agreed price of 15000, and a training code 614
	And the age at the start of the apprenticeship is 19
	When a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	And learning support is recorded from <learning_support_start> to <learning_support_end>
	And SLD record on-programme cost as total price 15000 from date currentAY-08-01 to date currentAY-07-31
	And SLD submit updated learners details
	And the fm36 data is retrieved for currentDate
	Then learning support amounts and periods from <expected_first_payment_period> to <expected_last_payment_period> are updated in the fm36 response

Examples:
	| learning_support_start | learning_support_end | expected_first_payment_period | expected_last_payment_period |
	| currentAY-08-01        | currentAY-12-15      | currentAY-R01                 | currentAY-R04                |
	| currentAY-09-01        | currentAY-12-15      | currentAY-R02                 | currentAY-R04                |