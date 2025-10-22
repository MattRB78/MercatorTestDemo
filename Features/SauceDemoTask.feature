Feature: Pre-Interview Exercise

This is the pre-interview exercise for QA engineer Candidates

@InterviewTest
Scenario: Interview Demo Scenario
	Given I navigate to the URL 'https://www.saucedemo.com/'
	And I login using the username 'standard_user' 
	And the password 'secret_sauce'
	When I see the 'Products' page
	Then I select the 'highest' price item on the page
	And I 'Add' the item to my cart
