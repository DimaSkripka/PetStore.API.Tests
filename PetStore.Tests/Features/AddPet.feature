Feature: Add Pet
  As a pet store user
  I want to add pets to the store
  So that they are available for customers

  Scenario: Successfully add a pet with valid data
    Given I have a valid pet with name "Doggo" and status "available"
    When I send a POST request to add the pet
    Then the response status should be 200
    And the response should contain the pet with name "Doggo"
    And the response should contain a valid pet ID

  Scenario: Successfully add a pet with full details
    Given I have a pet with full details name "Kitty" category "Cats" and status "pending"
    When I send a POST request to add the pet
    Then the response status should be 200
    And the response should contain the pet with name "Kitty"
    And the pet should have category "Cats"

  Scenario: Add a pet with invalid body
    Given I have an invalid pet request body
    When I send a POST request with invalid body
    Then the response status should be 4xx or 5xx

  Scenario: Add a pet and verify it exists in the store
    Given I have a valid pet with name "Buddy" and status "available"
    When I send a POST request to add the pet
    Then the response status should be 200
    And I should be able to retrieve the pet by its ID

 Scenario Outline: Add pets with different statuses
    Given I have a valid pet with name "<name>" and status "<status>"
    When I send a POST request to add the pet
    Then the response status should be 200
    And the response should contain the pet with name "<name>"

    Examples:
      | name   | status    |
      | Doggo  | available |
      | Kitty  | pending   |
      | Parrot | sold      |git a