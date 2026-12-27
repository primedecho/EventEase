# EventEase Coursera Submission

## Project title

EventEase

## Public GitHub repository

**URL:** [https://github.com/primedecho/EventEase](https://github.com/primedecho/EventEase)

The repository was verified as public on December 27, 2026. The default branch is `main`.

Clone the project with:

```bash
git clone https://github.com/primedecho/EventEase.git
```

## Course

Coursera: **Blazor for Front-End Development**  
Peer-reviewed final project covering the three EventEase activities:

1. Generate foundational Blazor code
2. Debug and optimize the application
3. Add advanced features and prepare the completed project

## Grading checklist

The six peer-review criteria below are the EventEase submission criteria used for this course project. Each item lists the files that demonstrate the requirement.

### 1. GitHub repository creation

- [x] Public GitHub repository exists at `https://github.com/primedecho/EventEase`
- [x] Source is on `main` and can be cloned without authentication
- [x] README explains setup, features, and usage
- [x] `.gitignore` excludes build output
- [x] Repository contains no credentials, secrets, or private account data

**Evidence**

- Public repository: `https://github.com/primedecho/EventEase`
- `README.md`
- `.gitignore`
- `EventEase.csproj`

### 2. Event Card component with data binding

- [x] Reusable event card displays event name, date, and location
- [x] Mock event data is supplied from an in-memory catalog
- [x] Two-way data binding is implemented for the editable event fields
- [x] Parent-child communication uses parameters and `EventCallback`

**Evidence**

- `Components/EventCard.razor`
- `Components/EventCard.razor.css`
- `Models/Event.cs`
- `Data/EventCatalog.cs`
- `Pages/Events.razor`
- `docs/01-Event-Card.md`

### 3. Routing implementation and debugging

- [x] Users can move between the event list, event details, and registration pages
- [x] Details and registration routes receive an integer event ID
- [x] Missing numeric IDs show an event-not-found page
- [x] Unknown routes show a page-not-found experience

**Evidence**

- `App.razor`
- `Pages/Home.razor`
- `Pages/Events.razor`
- `Pages/EventDetails.razor`
- `Pages/EventRegistration.razor`
- `Pages/NotFound.razor`
- `Components/EventNotFound.razor`
- `Layout/NavMenu.razor`
- `docs/02-Routing.md`

### 4. Performance optimization and validation

- [x] Event card validation rejects empty names, missing locations, and invalid dates
- [x] Invalid editor values stay out of the stored event
- [x] Large collections are paginated
- [x] Listing performance was measured with `/events?count=500`

**Evidence**

- `Components/EventCard.razor`
- `Pages/Events.razor`
- `Data/EventCatalog.cs`
- `docs/03-Debugging-and-Optimization.md`
- `docs/07-Final-Testing.md`

### 5. Advanced features: registration, state management, and attendance

- [x] Registration form validates name and email
- [x] Duplicate registrations for the same event and email are rejected
- [x] Session state survives navigation and refresh
- [x] Attendance can be marked, corrected, and summarized

**Evidence**

- `Pages/EventRegistration.razor`
- `Models/Registration.cs`
- `Services/RegistrationService.cs`
- `Services/UserSessionService.cs`
- `Services/BrowserSessionStorage.cs`
- `Components/SessionPanel.razor`
- `Pages/Attendance.razor`
- `Services/AttendanceService.cs`
- `docs/04-Registration.md`
- `docs/05-State-Management.md`
- `docs/06-Attendance-Tracker.md`

### 6. AI development process summary

- [x] AI assistance is documented for Event Card generation, routing, debugging and optimization, registration, state management, attendance tracking, and testing
- [x] Cursor usage is described
- [x] GitHub Copilot is not credited, because Copilot was not used on this project

**Evidence**

- `docs/AI-Assistance.md`

## How to run

```bash
dotnet restore
dotnet build
dotnet run
```

Then open the local URL shown in the terminal. Full instructions are in `README.md`.

## Notes for reviewers

- EventEase is a client-side educational application. Session and attendance data are stored in the current browser tab.
- Sample catalog edits are in-memory only and reset after a full page reload.
- Final test results and known limitations are in `docs/07-Final-Testing.md`.
