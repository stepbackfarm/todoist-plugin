# Phase 2: Idle-Time Management Feature (Future)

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
    *   **Output:** `models/idle_time_rule.py`, updated database schema.
3.  **New API Endpoint: `POST /suggest-task`:**
    *   **Task:**
        *   Implement a new backend endpoint.
        *   Logic: verify user, check suggestion frequency, fetch `IdleTimeRule`, filter Todoist tasks, select a task (e.g., highest priority short task), return suggestion to mobile app.
    *   **Output:** `suggest_task_handler.py`.
4.  **Suggestion State Tracking & Notification UX:**
    *   **Task:** Implement logic to track when suggestions were last made (`suggestionControl` in `IdleTimeRule`) and design the mobile notification experience.
    *   **Output:** Updated `IdleTimeRule` logic, mobile app notification code.
