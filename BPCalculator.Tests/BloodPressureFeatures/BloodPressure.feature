Feature: Blood Pressure Calculator
  Scenario: Calculate Blood Pressure Category for Low Blood Pressure
	Given The systolic pressure is 85
	And The diastolic pressure is 52
	When The calculation is performed
	Then the result should be "Low"

  Scenario: Calculate Blood Pressure Category for Ideal Blood Pressure
	Given The systolic pressure is 100
	And The diastolic pressure is 60
	When The calculation is performed
	Then the result should be "Ideal"

  Scenario: Calculate Blood Pressure Category for Pre High Blood Pressure
	Given The systolic pressure is 125
	And The diastolic pressure is 85
	When The calculation is performed	
	Then the result should be "PreHigh"

  Scenario: Calculate Blood Pressure Category for Pre High Blood Pressure at Boundary case
	Given The systolic pressure is 120
	And The diastolic pressure is 79
	When The calculation is performed
	Then the result should be "PreHigh"

  Scenario: Calculate Blood Pressure Category for High Blood Pressure
	Given The systolic pressure is 115
	And The diastolic pressure is 90
	When The calculation is performed
	Then the result should be "High"

  Scenario: Calculate Blood Pressure Category for High Blood Pressure at Boundary case
	Given The systolic pressure is 140
	And The diastolic pressure is 90
	When The calculation is performed
	Then the result should be "High"