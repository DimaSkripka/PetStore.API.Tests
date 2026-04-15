Feature: Get Pet
  As a pet store user
  I want to retrieve pets by ID
  So that I can view pet details

  Scenario: Successfully get an existing pet by ID
    Given a pet with name "Doggo" and status "available" exists in the store
    When I send a GET request for that pet by ID
    Then the response status should be 200
    And the response should contain the pet with name "Doggo"

  Scenario: Verify retrieved pet data matches created pet
    Given a pet with name "Kitty" and status "pending" exists in the store
    When I send a GET request for that pet by ID
    Then the response status should be 200
    And the retrieved pet name should match "Kitty"
    And the retrieved pet status should match "pending"

  Scenario: Get a pet with non-existing ID
    Given I have a non-existing pet ID 999999999
    When I send a GET request for that pet by ID
    Then the response status should be 404

  Scenario: Get a pet with invalid ID format
    Given I have an invalid pet ID "abc"
    When I send a GET request with invalid ID
    Then the response status should be 400

Scenario Outline: Get pets with different statuses after creation
    Given a pet with name "<name>" and status "<status>" exists in the store
    When I send a GET request for that pet by ID
    Then the response status should be 200
    And the retrieved pet status should match "<status>"

    Examples:
      | name    | status    |
      | Doggo   | available |
      | Kitty   | pending   |
      | Parrot  | sold      |