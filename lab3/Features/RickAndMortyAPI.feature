Feature: Rick and Morty API testing
 
  Scenario: Get all characters
    Given Rick and Morty API is available
    When I send GET request to "character"
    Then response status code should be 200

  Scenario: Get single character by id
    Given Rick and Morty API is available
    When I send GET request to "character/1"
    Then response status code should be 200
    And response should contain "Rick Sanchez"

  Scenario: Get non-existing character
    Given Rick and Morty API is available
    When I send GET request to "character/999999"
    Then response status code should be 404
