Feature: Pet Lifecycle
  As a pet store user
  I want to manage the full lifecycle of a pet
  So that I can verify end-to-end API consistency and behavior

  Scenario: Complete pet lifecycle - create, retrieve and delete
    Given I have a valid pet with name "Lifecycle" and status "available"
    When I send a POST request to add the pet
    Then the response status should be 200
    And the response should contain a valid pet ID
    And the created pet should not have long.MaxValue as ID
    When I send a GET request for the created pet
    Then the response status should be 200
    And the retrieved pet data should match the created pet
    When I send a DELETE request for the created pet
    Then the response status should be 200
    When I send a GET request for the created pet
    Then the response status should be 404

  Scenario: API consistency under concurrent load - detect ID generation issues
    Given multiple pets are created concurrently
    Then all pets should have unique valid IDs
    And all pets should be immediately retrievable after creation
    And no pet should have long.MaxValue as ID