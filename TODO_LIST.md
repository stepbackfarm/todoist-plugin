# Productive Life Manager - TODO List

This document contains all TODO items found across the project files, organized by priority and component.

## 🔥 High Priority - Core Functionality

### OAuth & Authentication
- [ ] **Implement Todoist OAuth token exchange logic**
  - **File:** `src/ProductiveLifeManager.Functions/TodoistOAuthCallback.cs:36`
  - **Details:** Complete the token exchange process after receiving authorization code from Todoist
  - **Context:** Currently just a placeholder comment, needs full implementation

### API Client Implementations  
- [ ] **Implement actual Todoist API calls**
  - **File:** `src/ProductiveLifeManager.Core/Clients/TodoistClient.cs:21`
  - **Details:** Replace mock data with real GET /tasks API call
  - **File:** `src/ProductiveLifeManager.Core/Clients/TodoistClient.cs:32`
  - **Details:** Implement real POST /tasks/{id} API call for task updates

- [ ] **Implement OpenWeatherMap API integration**
  - **File:** `src/ProductiveLifeManager.Core/Clients/OpenWeatherMapClient.cs:20`
  - **Details:** Replace mock weather data with actual API call to OpenWeatherMap One Call API 3.0

- [ ] **Implement geocoding service**
  - **File:** `src/ProductiveLifeManager.Core/Clients/GeocodeClient.cs:9`
  - **Details:** Add real geocoding service to convert zip codes to latitude/longitude coordinates

### Core Business Logic
- [ ] **Implement main scheduler processing logic**
  - **File:** `src/ProductiveLifeManager.Functions/SchedulerHandler.cs:20`
  - **Details:** Complete the 7-step process:
    1. Fetch all active users
    2. For each user: fetch rules
    3. Fetch Todoist API token from Secret Manager
    4. Fetch weather data
    5. Evaluate rules against weather data  
    6. Fetch Todoist tasks
    7. Filter tasks and apply modifications

- [ ] **Implement robust task filtering**
  - **File:** `src/ProductiveLifeManager.Core/TaskFilterService.cs:14`
  - **Details:** Expand beyond simple label matching to support complex filter conditions

- [ ] **Implement actual task update logic**
  - **File:** `src/ProductiveLifeManager.Core/TaskUpdateService.cs:20`
  - **Details:** Connect to real Todoist API for task modifications

### CRUD Operations
- [ ] **Implement PUT method for rules**
  - **File:** `src/ProductiveLifeManager.Functions/RulesFunction.cs:33`
  - **Details:** Add rule update functionality

- [ ] **Implement DELETE method for rules**
  - **File:** `src/ProductiveLifeManager.Functions/RulesFunction.cs:36`
  - **Details:** Add rule deletion functionality

- [ ] **Replace mock data with database operations**
  - **File:** `src/ProductiveLifeManager.Functions/RulesFunction.cs:49`
  - **Details:** Implement Firestore integration for GET operations
  - **File:** `src/ProductiveLifeManager.Functions/RulesFunction.cs:67`  
  - **Details:** Implement Firestore integration for POST operations

## 🛠️ Infrastructure & Setup

### Google Cloud Platform
- [ ] **Enable billing for GCP project**
  - **File:** `PREP_WORK_CHECKLIST.md:16`
  - **Details:** Enable billing for project `productive-life-manager` to allow deployments
  - **Priority:** Required before any cloud deployments

### Frontend Deployment
- [ ] **Connect repository to Vercel**
  - **File:** `PREP_WORK_CHECKLIST.md:20`  
  - **Details:** Connect repository after frontend implementation, use "Other" framework preset
  - **Status:** Deferred until frontend is built

## 📚 Documentation & Planning

### Features & Enhancements
- [ ] **Design idle-time management feature**
  - **File:** `Productive Life Manager.md:158`
  - **Context:** From design document - mobile companion app for proactive task suggestions
  - **Details:** Requires Android app development and new API endpoints

## 🔧 Technical Debt & Improvements

### Error Handling
- [ ] **Add comprehensive error handling to all API clients**
  - **Priority:** Medium
  - **Details:** Add try-catch blocks, retry logic, and proper HTTP error responses

### Configuration Management  
- [ ] **Implement proper configuration management**
  - **Priority:** Medium
  - **Details:** Move hardcoded values to configuration files or environment variables

### Testing
- [ ] **Add unit tests for all core services**
  - **Priority:** Medium
  - **Details:** Create comprehensive test suite for business logic

### Logging & Monitoring
- [ ] **Enhance logging throughout the application**
  - **Priority:** Low
  - **Details:** Add structured logging and performance monitoring

---

## 📊 Summary

**Total TODOs:** 18 items
- **High Priority:** 11 items (core functionality)  
- **Infrastructure:** 2 items (required for deployment)
- **Documentation:** 1 item (future features)
- **Technical Debt:** 4 items (quality improvements)

## 🎯 Next Steps

1. **Phase 1:** Complete OAuth implementation and API client integrations
2. **Phase 2:** Implement core business logic and scheduler
3. **Phase 3:** Add CRUD operations and database integration  
4. **Phase 4:** Frontend development and Vercel deployment
5. **Phase 5:** Testing, monitoring, and technical debt cleanup

---

*Last updated: 2025-09-17*  
*Generated automatically from project source code*