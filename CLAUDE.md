# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

### Build
The project uses `.NET Core` for dependency management. To install dependencies:
```bash
dotnet restore
```

### Lint & Type Check
To run the linter and type checker, you typically rely on the `.NET SDK`'s built-in tools and IDE features (like Visual Studio or VS Code with C# extension). Compiling the project will usually catch type errors and style issues configured in `.editorconfig`.

```bash
dotnet build
```

### Test
To run tests with `dotnet test`:

To run a specific test file, you can often specify it with `dotnet test` (syntax might vary based on test runner and project setup, e.g., filtering by name):
```bash
dotnet test --filter "FullyQualifiedName~YourNamespace.YourTestClass"
```

### CI/CD
GitHub Actions workflows are configured in `.github/workflows/`. These include linting, type checking, testing, and deployment.

## High-level Code Architecture and Structure

The project is structured as a "headless" cloud-based service, primarily implemented in C#/.NET, with a minimal static web application for settings and onboarding.

### Core Service (Backend)
- **Language**: C#/.NET
- **Framework**: Serverless functions (e.g., AWS Lambda, Google Cloud Functions)
- **Dependency Management**: `.NET Core`
- **Quality Tools**: `.NET SDK` built-in linting/compilation, IDE features; `dotnet test` (testing)
- **Key Components**:
    - **Todoist OAuth2 & Secure Token Storage**: Handles user authentication with Todoist and securely stores API tokens.
    - **Backend CRUD for Rules and User Preferences**: Manages user-defined rules and preferences via REST endpoints.
    - **Weather Clients**: Integrates with external weather APIs (e.g., OpenWeatherMap) and geocoding services.
    - **Rule Engine**: Evaluates weather conditions against user-defined `WeatherRule`s.
    - **Todoist Task Fetching, Filtering, and Updating**: Interacts with the Todoist API to read and modify tasks based on rules.
    - **Scheduled Runner**: A serverless function invoked on a schedule to automate daily operations for users.
    - **Rate Limiting, Retries, and Backoff**: Robust error handling for external API calls.
    - **Audit Log & Dry-Run Mode**: Logs rule evaluations and supports dry runs for testing changes.

### Settings & Onboarding App (Frontend)
- **Technologies**: Vanilla HTML, CSS, JavaScript.
- **Hosting**: Static site hosting.
- **Purpose**: Provides a user interface for Todoist OAuth2 authentication, `WeatherRule` management (create, edit, enable/disable, delete), and basic user preferences.

### Data Storage
- A simple key-value store or lightweight database (e.g., Firestore, DynamoDB, managed Postgres) is used to securely store Todoist API tokens, user-defined rules (`WeatherRule`, `IdleTimeRule`), and user preferences.

### Future Feature: Idle-Time Management
- **Mobile Companion App**: An Android application to detect user idleness and trigger task suggestions.
- **IdleTimeRule**: A new rule type to define criteria for task suggestions during idle times.
- **Suggest Task API Endpoint**: A backend endpoint called by the mobile app to provide task suggestions.
