# Productive Life Manager

## Project Vision

Productive Life Manager is a "headless" cloud-based service that enhances the native Todoist experience by intelligently modifying tasks and using actionable notifications based on user-defined rules and real-time data like weather and location.

## Architecture: MVP (Weather Feature)

### Core Service (Headless Backend)

*   **Language:** Python
*   **Hosting:** Serverless Functions (e.g., AWS Lambda, Google Cloud Functions, Vercel Functions)
    *   **Reasoning:** This is a highly cost-effective and scalable model for an event-driven service. The logic will only run when needed (e.g., on a daily schedule to check the weather), minimizing idle resource costs.
*   **Core Logic:**
    1.  A serverless function runs on a schedule (e.g., every morning at 5 AM).
    2.  It fetches weather forecast data from a weather API (e.g., OpenWeatherMap, AccuWeather).
    3.  It retrieves a user's tasks from the Todoist API.
    4.  It applies the user's predefined rules (e.g., "If rain is forecast, prepend '@home' to all tasks tagged 'errands'").
    5.  It updates the relevant tasks in Todoist using their API.

### Settings & Onboarding App

*   **Framework:** Simple, static web application.
*   **Technologies:** HTML, CSS, JavaScript.
    *   **Reasoning:** An MVP for settings does not require a complex front-end framework. The primary goal is to allow users to authenticate with Todoist, define their weather-based rules, and save their preferences. This can be achieved with a straightforward web form.
*   **Hosting:** Static site hosting (e.g., GitHub Pages, Netlify, Vercel).
    *   **Reasoning:** Static hosting is fast, secure, and often free for small projects.

### Data Storage

*   **Database:** A simple key-value store or a lightweight database.
    *   **Examples:** Firestore, DynamoDB, or a managed Postgres instance (like Supabase).
    *   **Reasoning:** We need to store user-specific information:
        *   Todoist API token (securely encrypted).
        *   User-defined rules (e.g., weather conditions, task tags, desired modifications).
        *   Basic user preferences.

## Data Models

### User

This model stores the essential information for each user.

```json
{
  "userId": "user_12345",
  "todoistApiToken": "encrypted_token_string",
  "createdAt": "2025-09-14T10:00:00Z"
}
```

### Rule

This model defines a single rule a user can create. For the MVP, we will focus on a `WeatherRule`.

#### WeatherRule

This version of the rule allows for more specific and complex triggers.

```json
{
  "ruleId": "rule_abcde",
  "userId": "user_12345",
  "ruleType": "weather",
  "isEnabled": true,
  "location": "user_provided_zip_code",
  "trigger": {
    "logical_operator": "AND", // "AND" or "OR"
    "conditions": [
      {
        "metric": "temperature",
        "operator": "gt", // greater than
        "value": 85,
        "unit": "F"
      },
      {
        "metric": "precipitation_probability",
        "operator": "lt", // less than
        "value": 20,
        "unit": "%"
      }
    ]
  },
  "action": {
    "taskFilter": {
      "type": "tag",
      "value": "outside_work"
    },
    "modification": {
      "type": "set_priority",
      "value": 4 // p1 in Todoist
    }
  }
}
```

## API Interactions

For the MVP, the service needs to interact with two external APIs: a weather service and the Todoist API.

### 1. Weather API (OpenWeatherMap)

We will use the [OpenWeatherMap One Call API 3.0](https://openweathermap.org/api/one-call-api) to get current and forecast weather data.

**Endpoint:** `https://api.openweathermap.org/data/3.0/onecall`

**Request:**
The serverless function will make a GET request to the endpoint. This requires converting the user's zip code to latitude and longitude first (using a simple lookup or another free API).

*Sample Request:*
`GET https://api.openweathermap.org/data/3.0/onecall?lat={lat}&lon={lon}&exclude=minutely,hourly,alerts&appid={API_KEY}&units=imperial`

**Response (Snippet):**
The service will parse the `daily` array in the JSON response to evaluate the trigger conditions. We'll look at the first object in the array (`daily[0]`) for today's forecast.

```json
{
  // ... other data
  "daily": [
    {
      "dt": 1663160400,
      "temp": {
        "day": 75.05,
        "min": 65.25,
        "max": 76.12,
        // ...
      },
      "pressure": 1015,
      "humidity": 65,
      "wind_speed": 10.38,
      "weather": [
        {
          "id": 500,
          "main": "Rain",
          "description": "light rain",
          "icon": "10d"
        }
      ],
      "pop": 0.9, // Probability of precipitation
      "rain": 3.5 // Rain volume for the last hour, mm
    }
    // ... other days
  ]
}
```

Key fields for evaluating triggers:
*   `daily[0].temp.max` (for temperature checks)
*   `daily[0].pop` (for precipitation probability)
*   `daily[0].wind_speed`
*   `daily[0].weather[0].main` (for general conditions like "Rain", "Snow", "Clear")

### 2. Todoist API

We will use the [Todoist REST API](https://developer.todoist.com/rest/v2/#overview) to read and modify user tasks. All requests must be authenticated with the user's personal API token.

**Authentication:**
`Authorization: Bearer {USER_TODOIST_API_TOKEN}`

#### A. Fetching Tasks

Before modifying tasks, we need to retrieve all of the user's active tasks to find ones that match the `taskFilter` in the rule.

**Endpoint:** `GET /tasks`

**Logic:**
The service will fetch all active tasks. Then, within the Python script, it will iterate through the list and filter them based on the rule's `taskFilter` (e.g., does the task's `labels` array contain the value specified in `taskFilter.value`?).

*Sample Task Object from Response:*
```json
[
  {
    "id": "2995104339",
    "project_id": "2203306141",
    "content": "Pick up dry cleaning",
    "description": "",
    "is_completed": false,
    "labels": ["errands"],
    "priority": 1,
    // ... other fields
  }
]
```

#### B. Updating a Task

For each task that matches the filter, the service will send a request to update it according to the rule's `action.modification`.

**Endpoint:** `POST /tasks/{id}` (where `{id}` is the ID of the task to update)

**Logic:**
Based on the `modification.type`, the request body will be different.

*Example 1: Rescheduling a task*
If the rule's action is to reschedule and `modification.value` is `"tomorrow"`, the service would update the task's due date.

*Request Body for a task like "Pick up dry cleaning":*
```json
{
  "due_string": "tomorrow"
}
```

*Example 2: Setting priority*
If `modification.type` is `set_priority` and `modification.value` is `4` (p1),

*Request Body:*
```json
{
  "priority": 4
}
```

## Feature: Idle-Time Management

This feature proactively suggests Todoist tasks to the user when it detects they are idly using their phone.

### New Component: Mobile Companion App

This feature requires a native mobile application (or at least a background service) that is always running on the user's device.

*   **Platform:** Android would be a good starting point for an MVP, as its APIs for background processing and app usage monitoring are generally more flexible than iOS.
*   **Core Responsibilities:**
    1.  **Detect Idleness:** This is the most complex part. For an MVP, this could be simplified to a user-initiated trigger (e.g., a button in a persistent notification). A more advanced implementation could explore using APIs like Android's `UsageStatsManager` to identify patterns like rapid app switching or high screen-on time with low-engagement apps.
    2.  **Trigger Suggestion:** Once idleness is detected, the app makes a secure API call to our backend service.
    3.  **Display Suggestion:** The app receives a task from the backend and displays it as a high-priority, actionable notification.

### Architectural Changes

The introduction of a mobile client changes the trigger mechanism. Instead of a time-based schedule, the logic is initiated by an event-driven API call from the user's device.

### New Data Model: IdleTimeRule

This rule, configured in the web settings app, defines what kind of task is suitable to suggest during idle time.

```json
{
  "ruleId": "rule_fghij",
  "userId": "user_12345",
  "ruleType": "idle_time",
  "isEnabled": true,
  "taskFilter": {
    "logical_operator": "AND",
    "conditions": [
      {
        "field": "labels",
        "operator": "contains",
        "value": "anytime"
      },
      {
        "field": "duration", // Assumes tasks have duration metadata
        "operator": "lte", // less than or equal to
        "value": 15,
        "unit": "minutes"
      }
    ]
  },
  "suggestionControl": {
    "frequency_minutes": 60 // Don't suggest more than once an hour
  }
}
```

### New API Endpoint: Suggest Task

This endpoint is called by the mobile companion app to request a task suggestion.

**Endpoint:** `POST /suggest-task`

**Request Body:**
```json
{
  "userId": "user_12345"
}
```

**Logic:**
1.  The backend receives the request.
2.  It verifies the user and checks the `suggestionControl` to see if a suggestion was made recently.
3.  It fetches the user's `IdleTimeRule` and their active Todoist tasks.
4.  It filters the tasks according to the `taskFilter` in the rule.
5.  It selects one task (e.g., the highest priority one that matches).
6.  It sends the task back to the mobile app.

**Success Response Body (200 OK):**
```json
{
  "taskId": "2995104339",
  "content": "Water the plants"
}
```

**Success Response (No Task Found) (204 No Content):**
An empty response if no suitable tasks are found.
