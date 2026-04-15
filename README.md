# Petstore API Test Framework

Automated API test suite for Swagger Petstore (https://petstore.swagger.io/) built with C#, Reqnroll and NUnit.

## Tech Stack

C# / .NET 8, Reqnroll (BDD/Gherkin), NUnit, FluentAssertions, Polly, Microsoft.Extensions.DependencyInjection

## Project Structure

The solution is split into two projects intentionally.

TestFramework.PetStore is the reusable framework layer — HTTP client with retry and logging, config, DI setup, endpoints, models and a polling helper. 
No knowledge of test scenarios, just infrastructure.

PetStore.Tests is the test layer — Gherkin feature files, step definitions, hooks. 
Consumes the framework and focuses purely on test scenarios. 

Dependencies flow one way: Tests → Framework.

## Running the Tests

Open in Visual Studio and hit Run All in Test Explorer, or run dotnet test from the solution root.

Parallel execution is configured at fixture level with parallelism of 2. 
The Petstore API is a public demo with known concurrency issues under load — details in BugReport.md.

## What's Covered

POST /pet — happy path, full details with category and tags, invalid body, status variations, post and verify lifecycle

GET /pet/{id} — existing pet, data integrity check, non-existing ID, invalid ID format, status variations

DELETE /pet/{id} — existing pet, verify deleted pet returns 404, non-existing ID, invalid ID format

Pet Lifecycle — full E2E flow covering POST → GET → DELETE → GET expecting 404, plus a concurrent load scenario that exposes a real API bug

14 scenarios total plus 9 additional from Scenario Outlines.

## A Few Notes

Every request and response is logged to test output via BaseHttpClient. 
PollingHelper handles retry with performance warnings when a resource isn't immediately available after creation. 
AfterScenario hook cleans up created pets automatically. 
ScenarioContext handles state between steps — no global or static objects anywhere.

Some tests fail intentionally. 
They expose real bugs in the Petstore API. 
See BugReport.md.