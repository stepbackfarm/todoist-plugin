# Phase 1a: Core Weather Service Backend

This phase builds the "headless" backend logic for the weather-based task modifications.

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
    *   **Output:** `geocode_client.py`, `openweathermap_client.py`.
4.  **Rule Schema and Validation:**
    *   **Task:** Formalize the `WeatherRule` JSON schema using a library like Pydantic or equivalent. Implement robust validation for triggers (metrics, operators, values, units) and actions (task filters, modifications).
    *   **Output:** `models/rule_schemas.py`.
5.  **Rule Engine:**
    *   **Task:** Develop the core logic to evaluate weather conditions against a `WeatherRule`:
        *   Support `AND`/`OR` logical operators for conditions.
        *   Map rule `metric` fields (e.g., `temperature`, `precipitation_probability`) to OpenWeatherMap response fields.
        *   Handle unit conversions (e.g., Celsius to Fahrenheit, % to fraction).
        *   Implement comparison operators (`gt`, `lt`, `eq`, `contains`, etc.).
    *   **Output:** `rule_engine.py`.
6.  **Todoist Task Fetching and Filtering:**
    *   **Task:**
        *   Implement a Todoist API client to fetch all active tasks for a user.
        *   Develop in-memory filtering logic based on `taskFilter` (e.g., filtering by labels, project ID, priority).
    *   **Output:** `todoist_client.py`, `task_filter_service.py`.
7.  **Todoist Task Updater:**
    *   **Task:**
        *   Implement logic to update Todoist tasks based on `action.modification`.
        *   Support `set_priority`, `reschedule` (e.g., "tomorrow", "in 3 days"), `add_label`, `remove_label`.
        *   Implement idempotency to prevent redundant updates.
        *   Add basic audit logging for task modifications.
    *   **Output:** `task_업데이트_service.py`.
8.  **Scheduled Runner:**
    *   **Task:**
        *   Develop a serverless function that is invoked by the scheduler (EventBridge/Cloud Scheduler).
        *   This function will fetch all active users, retrieve their rules, and execute the weather rule processing flow.
        *   Implement per-user timezone handling to run rules aligned with their local morning.
        *   Consider a run-window to prevent all users running at the exact same time.
    *   **Output:** `scheduler_handler.py`.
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
    *   **Output:** `audit_service.py`, `dry_run_flag` in rule execution.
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
