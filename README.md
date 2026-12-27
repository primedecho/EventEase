# EventEase

EventEase is a standalone Blazor WebAssembly application. It is being built as a Coursera practice project and will be developed in stages across three practice activities.

The application lists fictional corporate and social events with a reusable event card. Users can edit event name, date, and location with validation, open event details from a card, and register for an event with a validated form. A simple browser-tab session tracks the current user and registered events. An attendance tracker records local check-ins for registered attendees.

## Features

- Display an in-memory list of corporate and social events
- Render each event with a reusable `EventCard` component
- Show event ID, name, date, location, description, and registration count
- Edit event name, date, and location with two-way data binding
- Reject empty names, missing locations, and invalid dates
- Notify the parent events page of valid changes through `EventCallback`
- Navigate between Home, event listing, event details, and registration routes
- Retrieve a selected event by ID from the shared in-memory catalog
- Show a user-friendly not-found experience for missing events and invalid routes
- Paginate large event collections
- Register attendees with `EditForm`, DataAnnotations validation, and duplicate checks
- Track the current session and registered events across navigation and page refresh
- Clear the current session from the session panel
- Select an event and track registered, attended, and not-yet-attended statuses
- Mark attendance, correct a check-in, and show registration and attendance counts
- Use a responsive layout with consistent navigation, accessible forms, and clear empty or not-found states

Event, registration, session, and attendance data stay in the current browser tab. The project does not use a database, passwords, user accounts, or extra NuGet packages. The session tracker and attendance tracker are educational client-side features, not secure authentication or a production administration system.

## Routes

| Page | Route |
| --- | --- |
| Home | `/` |
| Event listing | `/events` |
| Event details | `/events/{id}` |
| Event registration | `/events/{id}/register` |
| Attendance tracker | `/attendance` |
| Large dataset test | `/events?count=500` |

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download)

## Running instructions

Clone the repository and open the project folder:

```bash
git clone https://github.com/primedecho/EventEase.git
cd EventEase
```

Restore and build the application:

```bash
dotnet restore
dotnet build
```

Run the application:

```bash
dotnet run
```

Then open the URL shown in the terminal, typically `https://localhost:7019` or `http://localhost:5265`.

Open **Events** in the navigation menu, or go to `/events`. Use **View details** on a card to open that event, then **Register for this event** to open the registration form. After registering, the session panel shows the current user and registered events. Open **Attendance** to select an event, mark attendees as present, and review participation counts. Use **Clear session** to reset that state.

## Project structure

```text
EventEase/
├── App.razor                    # Root router
├── Program.cs                   # Blazor WebAssembly host and service registration
├── EventEase.csproj
├── README.md
├── .gitignore
├── Components/
│   ├── EventCard.razor          # Reusable event card with validation
│   ├── EventCard.razor.css
│   ├── EventNotFound.razor      # Shared not-found experience
│   ├── SessionPanel.razor       # Current session display and clearing
│   └── SessionPanel.razor.css
├── Data/
│   └── EventCatalog.cs          # Shared in-memory sample and synthetic events
├── Models/
│   ├── Event.cs                 # Event model
│   ├── Registration.cs          # Registration model with validation attributes
│   ├── AttendanceRecord.cs      # Attendance check-in model
│   ├── AttendanceStatus.cs      # Registered, attended, and not-yet-attended statuses
│   ├── UserSession.cs           # Client-side session model
│   └── NotWhiteSpaceAttribute.cs
├── Services/
│   ├── BrowserSessionStorage.cs # sessionStorage access through JS interop
│   ├── RegistrationService.cs   # Registration storage and duplicate checks
│   ├── RegistrationResult.cs
│   ├── AttendanceService.cs     # Attendance tracking and duplicate checks
│   ├── AttendanceResult.cs
│   └── UserSessionService.cs    # Shared session state
├── Layout/                      # Main layout and navigation
├── Pages/
│   ├── Home.razor               # Home page at /
│   ├── Events.razor             # Event listing page at /events
│   ├── EventDetails.razor       # Event details page at /events/{id}
│   ├── EventRegistration.razor  # Registration form at /events/{id}/register
│   ├── Attendance.razor         # Attendance tracker at /attendance
│   ├── NotFound.razor           # Invalid route page
│   ├── Counter.razor
│   └── Weather.razor
├── Properties/
├── wwwroot/
│   ├── js/sessionStorage.js     # Browser session storage helpers
│   └── ...                      # Static files and host page
└── docs/                        # Course notes and activity documentation
```

`bin/` and `obj/` are build output folders. They are ignored by Git and are not part of the published source.

## Development stages

The project is built in separate stages. Each stage is committed and pushed on its own.

1. **Repository setup** — Created the Blazor WebAssembly application, Git repository, `.gitignore`, README, and `docs` folder.
2. **Event Card** — Added the event model, reusable card, two-way data binding, and event listing page.
3. **Routing** — Added event details and registration routes, route parameters, and navigation between pages.
4. **Debugging and optimization** — Added validation, a shared not-found experience, pagination, and measured rendering improvements.
5. **Registration** — Added the registration model, validated EditForm, in-memory registration service, and updated event displays.
6. **State management** — Added shared session state, browser session storage, and session clearing.
7. **Attendance tracker** — Added local attendance tracking, status display, and participation counts.
8. **Interface polish** — Refined layout, navigation, event cards, forms, statistics, and responsive states.
9. **Final testing** — Reviewed the completed application, fixed issues found in testing, removed unused files, and verified Release build and publish.

## Documentation

- [Event Card](docs/01-Event-Card.md) — Razor components, parameters, `EventCallback`, two-way data binding, and test steps
- [Routing](docs/02-Routing.md) — Blazor routing, route parameters, programmatic navigation, and invalid ID behavior
- [Debugging and Optimization](docs/03-Debugging-and-Optimization.md) — Actual problems, fixes, performance measurements, and limitations
- [Registration](docs/04-Registration.md) — EditForm, validation, model binding, and the registration process
- [State Management](docs/05-State-Management.md) — Service registration, dependency injection, lifetimes, shared state, and session storage
- [Attendance Tracker](docs/06-Attendance-Tracker.md) — Attendance model, state changes, duplicate prevention, and test steps
- [Final Testing](docs/07-Final-Testing.md) — Final QA results, fixes, publish checks, limitations, and unverified scenarios
