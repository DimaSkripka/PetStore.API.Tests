Feature: Delete Pet
  As a pet store user
  I want to delete pets from the store
  So that unavailable pets are removed

  Scenario: Successfully delete an existing pet
    Given a pet with name "Doggo" and status "available" exists in the store
    When I send a DELETE request for that pet by ID
    Then the response status should be 200

  Scenario: Verify deleted pet is no longer accessible
    Given a pet with name "Buddy" and status "available" exists in the store
    When I send a DELETE request for that pet by ID
    Then the response status should be 200
    And sending a GET request for that pet should return 404

  Scenario: Delete a pet with non-existing ID
    Given I have a non-existing pet ID 999999999
    When I send a DELETE request for that pet by ID
    Then the response status should be 404

  Scenario: Delete a pet with invalid ID format
    Given I have an invalid pet ID "abc"
    When I send a DELETE request with invalid ID
    Then the response status should be 400

Scenario Outline: Delete pets with different statuses
    Given a pet with name "<name>" and status "<status>" exists in the store
    When I send a DELETE request for that pet by ID
    Then the response status should be 200
    And sending a GET request for that pet should return 404

    Examples:
      | name   | status    |
      | Doggo  | available |
      | Kitty  | pending   |
      | Parrot | sold      |