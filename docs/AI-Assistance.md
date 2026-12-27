# AI Assistance

This document records how AI assistants contributed to EventEase. It separates **Cursor** usage from **GitHub Copilot** usage.

## Tools used

| Tool | Used on this project? | Role |
| --- | --- | --- |
| Cursor | Yes | Primary AI coding assistant for planning, implementation, debugging, testing, and documentation |
| GitHub Copilot | No | Copilot was not used to generate, edit, debug, or document this repository |

GitHub Copilot is the AI tool named in the Coursera course. This project was developed in Cursor. The summaries below describe the Cursor work that actually happened. They do not attribute any file, fix, or document to Copilot.

The student directed each stage, reviewed the generated code, ran the application, and requested the commits. Cursor proposed code and documentation, then applied the accepted changes in the workspace.

## Development activities

### 1. Foundational Event Card generation

**Cursor contribution**

- Created the `Event` model and the in-memory sample catalog
- Generated the reusable `EventCard` component with name, date, and location fields
- Added two-way binding, `[Parameter]`, and `EventCallback` so card edits reached the events page
- Created the `/events` listing page and the first Event Card documentation

**GitHub Copilot contribution**

- None

**Related files**

- `Models/Event.cs`
- `Data/EventCatalog.cs`
- `Components/EventCard.razor`
- `Pages/Events.razor`
- `docs/01-Event-Card.md`

### 2. Routing implementation

**Cursor contribution**

- Added `@page` routes for `/`, `/events`, `/events/{Id:int}`, and `/events/{Id:int}/register`
- Wired `NavLink` navigation and `NavigationManager` for the details-page registration button
- Looked up the selected event by route ID from the shared catalog
- Added not-found handling for missing IDs and unmatched routes

**GitHub Copilot contribution**

- None

**Related files**

- `App.razor`
- `Pages/Home.razor`
- `Pages/Events.razor`
- `Pages/EventDetails.razor`
- `Pages/EventRegistration.razor`
- `Pages/NotFound.razor`
- `docs/02-Routing.md`

### 3. Debugging and performance optimization

**Cursor contribution**

- Tested the running application and recorded actual binding, validation, and routing problems
- Moved card editors onto local values so invalid input no longer overwrote the stored event
- Added a shared not-found component
- Paginated the listing at six cards per page and measured a 500-event dataset
- Later final testing found stale editor values and stale session event names after a catalog switch; those defects were fixed in `EventCard`, `EventCatalog`, and `SessionPanel`

**GitHub Copilot contribution**

- None

**Related files**

- `Components/EventCard.razor`
- `Components/EventNotFound.razor`
- `Pages/Events.razor`
- `Data/EventCatalog.cs`
- `Components/SessionPanel.razor`
- `docs/03-Debugging-and-Optimization.md`
- `docs/07-Final-Testing.md`

### 4. Registration form development

**Cursor contribution**

- Created the `Registration` model and DataAnnotations rules
- Built the `EditForm` page with field messages and invalid-submit handling
- Added `RegistrationService` for in-memory storage and duplicate email checks
- Updated event cards and details pages to show registration counts

**GitHub Copilot contribution**

- None

**Related files**

- `Models/Registration.cs`
- `Models/NotWhiteSpaceAttribute.cs`
- `Services/RegistrationService.cs`
- `Pages/EventRegistration.razor`
- `docs/04-Registration.md`

### 5. State management

**Cursor contribution**

- Added `UserSessionService`, `BrowserSessionStorage`, and `sessionStorage.js`
- Registered the state services in `Program.cs`
- Displayed the current session on every page through `SessionPanel`
- Restored session and registration data after refresh and added **Clear session**

**GitHub Copilot contribution**

- None

**Related files**

- `Models/UserSession.cs`
- `Services/UserSessionService.cs`
- `Services/BrowserSessionStorage.cs`
- `wwwroot/js/sessionStorage.js`
- `Components/SessionPanel.razor`
- `Program.cs`
- `docs/05-State-Management.md`

### 6. Attendance tracking

**Cursor contribution**

- Added the attendance model, status values, and `AttendanceService`
- Built `/attendance` for event selection, check-in, correction, and statistics
- Prevented duplicate attendance records
- Persisted attendance in session storage and included it in session restore and clearing

**GitHub Copilot contribution**

- None

**Related files**

- `Models/AttendanceRecord.cs`
- `Models/AttendanceStatus.cs`
- `Services/AttendanceService.cs`
- `Pages/Attendance.razor`
- `docs/06-Attendance-Tracker.md`

### 7. Testing and documentation

**Cursor contribution**

- Ran a final browser review of rendering, binding, routing, validation, performance, registration, session state, attendance, and responsive layout
- Removed unused code, unused Bootstrap assets, and confirmed that application debug logging was absent
- Ran Debug and Release builds and published the application
- Wrote stage notes, the final testing report, this AI assistance summary, the updated README, and the Coursera submission checklist

**GitHub Copilot contribution**

- None

**Related files**

- `docs/07-Final-Testing.md`
- `docs/AI-Assistance.md`
- `README.md`
- `submission/Submission.md`

## Review approach

Generated code was checked against the running application. When a later test found a real defect, the fix was applied and retested. Stage documents describe the work completed at that point in the project. The current behavior of the finished application is summarized in `README.md` and `docs/07-Final-Testing.md`.
