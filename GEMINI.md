# Gemini Code Assistant Context: Productive Life Manager

This document provides the necessary context for Gemini to assist with the development of the "Productive Life Manager" project.

## Project Overview

Productive Life Manager is a "headless" cloud-based service that enhances the native Todoist experience by intelligently modifying tasks based on user-defined rules and real-time data. The initial Minimum Viable Product (MVP) focuses on a weather-based rule engine.

**Architecture:**

*   **Backend:** C#/.NET 8 running on Google Cloud Functions. It handles OAuth with Todoist, secure API token storage (using GCP Secret Manager), rule evaluation, and interaction with external APIs.
*   **Frontend:** A minimal static web application (HTML/CSS/JS) for user onboarding, authentication, and rule management. It will be hosted on Vercel.
*   **Database:** Google Firestore is used to store user information and rules.
*   **Core Components:**
    *   `ProductiveLifeManager.Core`: A .NET class library containing the core business logic, including API clients (Todoist, OpenWeatherMap), data models, and the rule engine.
    *   `ProductiveLifeManager.Functions`: A .NET project containing the serverless HTTP triggers and scheduled functions (e.g., for OAuth callbacks, CRUD operations on rules, and the main scheduled task processor).
    *   `ProductiveLifeManager.Core.Tests`: An xUnit test project for the core library.

## Building and Running

The project is a standard .NET solution (`ProductiveLifeManager.sln`).

*   **Restoring Dependencies:**
    ```bash
    dotnet restore
    ```
*   **Building the Project:**
    ```bash
    dotnet build
    ```
*   **Running Tests:**
    ```bash
    dotnet test
    ```
*   **Running Locally:** The `ProductiveLifeManager.Functions` project is designed to be run in a local serverless emulator, but the specific command is not yet defined.
    *   **TODO:** Document the command for running the functions locally using the Google Cloud Functions emulator.

## Development Conventions

*   **Language:** C# 12 with .NET 8.
*   **Testing:** Unit tests are written using xUnit. The `ProductiveLifeManager.Core.Tests` project contains existing tests. New business logic should be accompanied by corresponding unit tests.
*   **TODOs:** The project uses `TODO` comments in the code to track pending work. A summary of these is maintained in `TODO_LIST.md`.
*   **API Clients:** API interactions are encapsulated in client classes (e.g., `TodoistClient`, `OpenWeatherMapClient`). These clients currently contain mock data and need to be implemented.
*   **Configuration:** Sensitive information like API keys should be stored in GCP Secret Manager.
*   **Infrastructure:** Google Cloud resources are intended to be managed via Infrastructure as Code (IaC), as outlined in `IMPLEMENTATION_PLAN.md`.
