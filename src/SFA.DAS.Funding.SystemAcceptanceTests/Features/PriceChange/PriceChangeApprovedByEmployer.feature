Feature: PriceChangeApprovedByEmployer

As the DfE
I want employers to have the ability to approve a price change before earnings are recalculated
So that employers are in control of their funding

** Note: the initial price is split 80/20 (training/EPAO), so an agreed price of 15000 is training 12000 and EPAO 3000 **
** Note: on-programme earnings are 80% of the total price over 24 instalments, so 15000 = 500, 18000 = 600 and 12000 = 400 **
** Note: no Approvals auto-approval is set up, so the price change waits for employer approval until Approvals tells us it is approved **

#FLP-2082 AC1 - price change from the start of the apprenticeship (the original price no longer exists in the ILR)
@regression @ignoreInPREPRODandPP
Scenario: Price change from the start of the apprenticeship approved by the employer - <change_type>
	Given an apprenticeship has a start date of currentAY-08-23, a planned end date of currentAYPlusTwo-08-23, an agreed price of 15000, and a training code 2
	And a draft apprenticeship learning is created
	And the apprenticeship learning is approved
	And the apprenticeship earnings event is sent to payments
	When SLD record on-programme training price <training_price> with epao as <epao_price> from date currentAY-08-23 to date currentAYPlusTwo-08-23
	And SLD record on-prog start date as currentAY-08-23
	And SLD submit updated learners details
	And a withhold payments for learning event is published
	And the apprenticeship earnings are marked as not payable
	And we are informed that the employer has approved the price change
	Then an approved learning updated event is published to approvals
	And the apprenticeship earnings are marked as payable
	And the apprenticeship earnings event is sent to payments
	And apprenticeship on-programme earnings of <instalment_amount> are sent to payments from periods currentAY-R01 to nextAY-R12

Examples:
	| change_type | training_price | epao_price | instalment_amount |
	| increase    | 14400          | 3600       | 600               |
	| decrease    | 9600           | 2400       | 400               |
	| adjustment  | 10000          | 5000       | 500               |
