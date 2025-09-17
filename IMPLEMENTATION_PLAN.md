# Productive Life Manager - Implementation Plan

This document outlines the detailed plan for implementing the Productive Life Manager service, broken down into sequential phases with specific tasks.

## Table of Contents
- [Phase 0: Foundations & Infrastructure Setup](#phase-0-foundations--infrastructure-setup)
- [Phase 1a: Core Weather Service Backend](#phase-1a-core-weather-service-backend)
- [Phase 1b: Minimal Settings Web Application](#phase-1b-minimal-settings-web-application)
- [Phase 2: Idle-Time Management Feature (Future)](#phase-2-idle-time-management-feature-future)

---

## Phase 0: Foundations & Infrastructure Setup

This phase focuses on establishing the core infrastructure and foundational elements required for the service.

**Objectives:**
- Select the cloud platform and document the rationale.
- Set up the initial Infrastructure as Code (IaC) for serverless components and data storage.
- Establish a Python service skeleton with basic tooling.
- Implement a Continuous Integration/Continuous Deployment (CI/CD) pipeline.
- Define fundamental security and observability practices.

**Detailed Tasks:**

1.  **Platform Decision & Documentation:**
    *   **Task:** Evaluate AWS, Google Cloud, and Vercel for suitability based on cost, scalability, developer experience, and existing team expertise.
    *   **Output:** `PLATFORM_DECISION.md` documenting the chosen platform and reasoning.
2.  **Infrastructure as Code (IaC) Baseline:**
    *   **Task:** Using a suitable IaC tool (e.g., Google Cloud Deployment Manager, Serverless Framework, Terraform), provision on GCP (for backend):
        *   Cloud Functions/Cloud Run (for serverless compute).
        *   API Gateway (for HTTP endpoints).
        *   Cloud Scheduler (for scheduled invocations).
        *   Firestore (for data storage).
        *   Secret Manager (for API tokens and sensitive data).
            *   For static web app hosting (frontend): Vercel will be used, with CI/CD integrated via GitHub Actions.
    *   **Output:** IaC configuration files (e.g., `template.yaml`, `main.tf`, `serverless.yml`).
3.  **C# Service Skeleton:**
    *   **Task:** Initialize a C# project with:
        *   `.NET CLI` for dependency management and project creation.
        *   Configured for Google Cloud Functions or Cloud Run.
        *   Integrated linting/analysis via `.editorconfig` and IDE features.
        *   `xUnit` or `NUnit` for testing.
        *   Basic directory structure for handlers, clients, models.
    *   **Output:** `.csproj` file(s), initial `src/` directory, basic tests.
4.  **CI/CD Pipeline with GitHub Actions:**
    *   **Task:** Configure GitHub Actions workflows for:
        *   Linting and type checking on pull requests.
        *   Running unit and integration tests.
        *   Deploying the backend and frontend to the chosen cloud platform.
    *   **Output:** `.github/workflows/*.yml` files.
5.  **Security Baseline:**
    *   **Task:** Implement initial security best practices:
        *   Least privilege IAM/roles.
        *   Encryption at rest and in transit for data.
        *   Basic data retention and deletion policies.
        *   Input validation and sanitization.
    *   **Output:** IaC security configurations, initial code review for common vulnerabilities.
6.  **Observability:**
    *   **Task:** Set up structured logging, basic metrics, and alarms for:
        *   Function invocations and errors.
        *   API call durations and success rates.
        *   Database interactions.
    *   **Output:** IaC logging configurations, initial dashboard definitions.

---

## Phase 1a: Core Weather Service Backend

This phase builds the "headless" backend logic for the weather-based task modifications, implemented in C#/.NET.

**Objectives:**
- Implement Todoist OAuth2 for user authentication and secure token storage.
- Develop data models and CRUD operations for user rules and preferences.
- Integrate with weather APIs.
- Create a robust rule engine for evaluating weather conditions against user-defined criteria.
- Implement Todoist task fetching, filtering, and updating capabilities.
- Develop a scheduled runner to automate daily operations.

**Detailed Tasks:**

1.  **Todoist OAuth2 Backend & Secure Token Storage:**
    *   **Task:**
        *   Implement the OAuth2 flow (authorization, token exchange) with Todoist.
        *   Securely store user Todoist API tokens using cloud secret management (e.g., AWS KMS/Secrets Manager, GCP Secret Manager).
        *   Implement token refresh logic if supported and necessary.
    *   **Output:** OAuth callback endpoint, token storage/retrieval functions, `User` data model implementation.
2.  **Backend CRUD for Rules and User Preferences:**
    *   **Task:** Implement REST endpoints and database interactions for:
        *   `POST /rules`: Create a new rule.
        *   `GET /rules`: List user's rules.
        *   `GET /rules/{id}`: Retrieve a specific rule.
        *   `PUT /rules/{id}`: Update a rule.
        *   `DELETE /rules/{id}`: Delete a rule.
        *   `GET /me`: User profile/preference retrieval.
        *   `GET /auth/callback`: Todoist OAuth callback handling.
    *   **Output:** API handlers, `Rule` and `WeatherRule` data model implementations, database interaction layer.
3.  **Weather Clients:**
    *   **Task:**
        *   Implement a client to convert user-provided zip codes to latitude/longitude (e.g., using a free geocoding API or a pre-seeded database for MVP).
        *   Integrate with OpenWeatherMap One Call API 3.0 to fetch current and forecast weather data.
        *   Handle API key management and error cases.
    *   **Output:** `GeocodeClient.cs`, `OpenWeatherMapClient.cs`.
4.  **Rule Schema and Validation:**
    *   **Task:** Formalize the `WeatherRule` JSON schema, possibly using a library like `System.Text.Json` with data annotations for validation. Implement robust validation for triggers and actions.
    *   **Output:** `Models/RuleSchemas.cs`.
5.  **Rule Engine:**
    *   **Task:** Develop the core logic to evaluate weather conditions against a `WeatherRule`:
        *   Support `AND`/`OR` logical operators for conditions.
        *   Map rule `metric` fields (e.g., `temperature`, `precipitation_probability`) to OpenWeatherMap response fields.
        *   Handle unit conversions (e.g., Celsius to Fahrenheit, % to fraction).
        *   Implement comparison operators (`gt`, `lt`, `eq`, `contains`, etc.).
    *   **Output:** `RuleEngine.cs`.
6.  **Todoist Task Fetching and Filtering:**
    *   **Task:**
        *   Implement a Todoist API client to fetch all active tasks for a user.
        *   Develop in-memory filtering logic based on `taskFilter` (e.g., filtering by labels, project ID, priority).
    *   **Output:** `TodoistClient.cs`, `TaskFilterService.cs`.
7.  **Todoist Task Updater:**
    *   **Task:**
        *   Implement logic to update Todoist tasks based on `action.modification`.
        *   Support `set_priority`, `reschedule` (e.g., "tomorrow", "in 3 days"), `add_label`, `remove_label`.
        *   Implement idempotency to prevent redundant updates.
        *   Add basic audit logging for task modifications.
    *   **Output:** `TaskUpdateService.cs`.
8.  **Scheduled Runner:**
    *   **Task:**
        *   Develop a serverless function that is invoked by the scheduler (EventBridge/Cloud Scheduler).
        *   This function will fetch all active users, retrieve their rules, and execute the weather rule processing flow.
        *   Implement per-user timezone handling to run rules aligned with their local morning.
        *   Consider a run-window to prevent all users running at the exact same time.
    *   **Output:** `SchedulerHandler.cs`.
9.  **Rate Limiting, Retries, and Backoff:**
    *   **Task:** Implement robust error handling for external API calls (Todoist, OpenWeatherMap) including:
        *   Exponential backoff for transient errors.
        *   Retry mechanisms.
        *   Respecting API rate limits.
    *   **Output:** Decorators (Python) or middleware for API clients.
10. **Audit Log & Dry-Run Mode:**
    *   **Task:**
        *   Implement a detailed audit log (`AuditEntry` data model) for all rule evaluations and task modifications.
        *   Add a dry-run feature to rule execution, allowing users to see what changes *would* be made without actually committing them to Todoist.
    *   **Output:** `AuditService.cs`, `dryRunFlag` in rule execution.
11. **Comprehensive Testing Strategy:**
    *   **Task:** Develop and implement a testing suite:
        *   **Unit Tests:** For rule engine logic, client parsing, data models.
        *   **Integration Tests:** For API client interactions (mocking external APIs), database CRUD.
        *   **End-to-End Tests:** Against a Todoist sandbox account and mocked weather data to verify full workflow.
    *   **Output:** `tests/` directory with detailed test cases.
12. **Pilot Rollout Plan:**
    *   **Task:** Outline a plan for an initial invite-only pilot program:
        *   User invitation and onboarding flow.
        *   Feedback collection mechanisms.
        *   Monitor key metrics (rule execution success, task modification count, user engagement).
    *   **Output:** Internal `PILOT_PLAN.md` document.

---

## Phase 1b: Minimal Settings Web Application

This phase creates a simple frontend for users to manage their rules.

**Objectives:**
- Build a static web application for user onboarding and rule management.

**Detailed Tasks:**

1.  **HTML/CSS/JS Static Web App:**
    *   **Platform:** Vercel (recommended for superior developer experience and static site hosting).
*   **Technologies:** Vanilla HTML, CSS, JavaScript.
        *   **Authentication Flow:** Guide users through Todoist OAuth2.
        *   **Rule Editor:** A form-based interface to create, edit, enable/disable, and delete `WeatherRule`s.
        *   **User Preferences:** Basic settings (e.g., timezone, default location).
    *   **Output:** `public/index.html`, `public/style.css`, `public/script.js`.

---

## Phase 2: Idle-Time Management Feature (Future)

This phase outlines the next major feature, focusing on mobile interactivity.

**Objectives:**
- Develop a proof-of-concept Android companion app for idle detection.
- Extend the backend with an API endpoint for task suggestions.
- Implement rules for idle-time task suggestions.

**Detailed Tasks:**

1.  **Android POC (Mobile Companion App):**
    *   **Task:** Build an MVP Android application with:
        *   Minimal UI.
        *   A simplified idleness detection mechanism (e.g., a "Suggest Task" button in a persistent notification, or simple screen-on/app usage heuristics).
        *   Secure API calling to the backend.
        *   Displaying task suggestions as actionable notifications.
    *   **Output:** Android Studio project, `mobile/android/`.
2.  **New Data Model: `IdleTimeRule`:**
    *   **Task:** Define the `IdleTimeRule` schema and extend the backend CRUD to support its management.
    *   **Output:** `Models/IdleTimeRule.cs`, updated database schema.
3.  **New API Endpoint: `POST /suggest-task`:**
    *   **Task:**
        *   Implement a new backend endpoint.
        *   Logic: verify user, check suggestion frequency, fetch `IdleTimeRule`, filter Todoist tasks, select a task (e.g., highest priority short task), return suggestion to mobile app.
    *   **Output:** `SuggestTaskHandler.cs`.
4.  **Suggestion State Tracking & Notification UX:**
    *   **Task:** Implement logic to track when suggestions were last made (`suggestionControl` in `IdleTimeRule`) and design the mobile notification experience.
    *   **Output:** Updated `IdleTimeRule` logic, mobile app notification code.
