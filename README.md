# EventEase

EventEase is a standalone Blazor WebAssembly application for browsing fictional corporate and social events, registering attendees, tracking a browser-tab session, and recording local attendance. It was built as the final project for the Coursera course **Blazor for Front-End Development**.

The application is client-side only. Event, registration, session, and attendance data stay in the current browser tab. There is no database, password login, or server-side account system.

## Project overview

EventEase lets a user:

- Browse a catalog of sample events
- Open event details and register attendees
- Edit event name, date, and location with validation
- Keep a simple session while moving between pages and after a refresh
- Mark attendance and review participation counts

The default catalog contains six sample events. A larger generated dataset is available at `/events?count=500` for listing and pagination checks.

## Technologies used

| Technology | Role |
| --- | --- |
| .NET 11 | Application SDK and runtime |
| Blazor WebAssembly | Client-side UI framework |
| C# and Razor | Components, pages, models, and services |
| HTML, CSS, and Bootstrap 5.3 CSS | Layout, forms, and responsive presentation |
| DataAnnotations | Registration field validation |
| Browser `sessionStorage` | Tab-scoped persistence through JavaScript interop |
| Git and GitHub | Source control and public project repository |

The project uses the Blazor WebAssembly template packages only:

- `Microsoft.AspNetCore.Components.WebAssembly`
- `Microsoft.AspNetCore.Components.Gateway`

No extra NuGet packages were added.

## Application features

- Reusable `EventCard` component showing event ID, name, date, location, description, registration count, and attendance count
- Two-way editing of event name, date, and location
- Validation that rejects empty names, missing locations, and invalid dates
- Event listing, details, and registration routes with integer IDs
- Friendly not-found pages for missing events and unknown routes
- Pagination for large event collections
- Registration form with required fields, email checks, and duplicate prevention
- Session panel that shows the current attendee and registered events
- Session restore after a browser refresh, plus a **Clear session** action
- Attendance tracker for registered, attended, and not-yet-attended statuses
- Attendance correction and matching statistics on the details and attendance pages
- Responsive layout for desktop and narrow viewports

## Project architecture

```text
Browser
  └── Blazor WebAssembly host (Program.cs, App.razor, MainLayout)
        ├── Pages: Home, Events, EventDetails, EventRegistration, Attendance, NotFound
        ├── Components: EventCard, SessionPanel, EventNotFound, layout helpers
        ├── Data: EventCatalog (in-memory sample and synthetic events)
        ├── Models: Event, Registration, UserSession, AttendanceRecord
        └── Services (scoped DI)
              ├── RegistrationService
              ├── UserSessionService
              ├── AttendanceService
              └── BrowserSessionStorage  →  wwwroot/js/sessionStorage.js
```

`Program.cs` registers the scoped services. Pages and components inject those services instead of creating their own stores. `EventCatalog` is a shared in-memory list so listing, details, registration, and attendance pages can look up the same events by ID.

```text
EventEase/
├── App.razor
├── Program.cs
├── EventEase.csproj
├── README.md
├── Components/
│   ├── EventCard.razor
│   ├── EventNotFound.razor
│   ├── SessionPanel.razor
│   └── ...
├── Data/EventCatalog.cs
├── Models/
├── Services/
├── Layout/
├── Pages/
├── wwwroot/
├── docs/
└── submission/Submission.md
```

`bin/`, `obj/`, and publish output are ignored by Git.

## Installation and running instructions

### Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download)

### Clone, restore, and run

```bash
git clone https://github.com/primedecho/EventEase.git
cd EventEase
dotnet restore
dotnet build
dotnet run
```

Open the URL shown in the terminal, typically `https://localhost:7019` or `http://localhost:5265`.

### Suggested walkthrough

1. Open **Events** or go to `/events`.
2. Edit an event name, date, or location and confirm the card updates.
3. Open **View details**, then **Register for this event**.
4. Submit an empty or invalid registration, then register with a valid name and email.
5. Confirm the session panel shows the attendee and registered event.
6. Open **Attendance**, mark an attendee present, then correct the check-in.
7. Refresh the browser and confirm the session, registrations, and attendance return.
8. Open `/events?count=500` to review pagination.

### Release build and publish

```bash
dotnet build -c Release
dotnet publish -c Release
```

Published files need a host that falls back unknown routes to `index.html`.

## Blazor routing implementation

`App.razor` hosts the Blazor `Router`. A page is routable when it has an `@page` directive.

| Page | Route | File |
| --- | --- | --- |
| Home | `/` | `Pages/Home.razor` |
| Event listing | `/events` | `Pages/Events.razor` |
| Event details | `/events/{Id:int}` | `Pages/EventDetails.razor` |
| Event registration | `/events/{Id:int}/register` | `Pages/EventRegistration.razor` |
| Attendance tracker | `/attendance` | `Pages/Attendance.razor` |
| Large dataset test | `/events?count=500` | `Pages/Events.razor` |
| Not found | unmatched routes | `Pages/NotFound.razor` |

The `:int` constraint accepts only integer IDs. `/events/1` opens the details page. `/events/abc` does not match and shows the not-found page.

Route values are received as parameters:

```razor
@page "/events/{Id:int}"

[Parameter]
public int Id { get; set; }
```

The details page loads the event with `EventCatalog.GetEventById(Id)`. If the ID is missing, zero, negative, or unknown, the page shows `EventNotFound`.

Navigation uses `NavLink` for menus and in-app links. The details page also uses `NavigationManager.NavigateTo` for the **Register for this event** button.

## Two-way data binding implementation

`Pages/Events.razor` passes each catalog event into `EventCard`:

```razor
<EventCard Event="eventItem" EventChanged="HandleEventChanged" />
```

`EventCard` keeps local editor values and binds them to the input fields:

- Event name: `@bind="editName"` with `@bind:event="oninput"`
- Event date: `@bind-Value="editDate"` on `InputDate`
- Location: `@bind="editLocation"` with `@bind:event="oninput"`

The editor stays in sync with the typed or selected value. A value is copied onto the shared `Event` object only when it is valid. The card heading, date, and location then re-render from that object. After a valid change, `EventCallback<Event>` notifies the events page, which updates the **Last updated event** message.

Because the parent and child share the same `Event` instance, a later visit to `/events/{id}` shows the edited values during in-app navigation.

## Registration form validation

`Pages/EventRegistration.razor` uses `EditForm`, `DataAnnotationsValidator`, `InputText`, and `ValidationMessage`.

`Models/Registration.cs` requires:

- Attendee name: required, not whitespace, at least 2 characters, at most 100 characters
- Email: required, not whitespace, valid email format, at most 200 characters

`OnInvalidSubmit` refuses the save and shows a form-level message. A valid submit calls `RegistrationService.RegisterAsync`, which also rejects a missing event and a duplicate email for the same event. Duplicate checks ignore email letter case. A successful registration updates the attendee list, event counts, and session panel.

## State management

Shared state lives in scoped services registered in `Program.cs`:

- `UserSessionService` — current display name, email, and registered event IDs
- `RegistrationService` — registration records and duplicate checks
- `AttendanceService` — check-in records
- `BrowserSessionStorage` — JSON read and write through `sessionStorage`

In Blazor WebAssembly, a scoped service lasts for the running application in the current tab. Navigation keeps the same instances, so the session panel and event pages stay in sync. Each service raises `OnChange`. Subscribing components call `StateHasChanged`.

A refresh restarts the application, so `SessionPanel` restores:

- `eventease.userSession`
- `eventease.registrations`
- `eventease.attendance`

**Clear session** empties the in-memory services and removes those keys. This is educational tab state. It does not authenticate a user.

## Attendance tracking

`Pages/Attendance.razor` lets the user select an event, review registered attendees, mark attendance, and correct a check-in.

`AttendanceService` records one `AttendanceRecord` per registration. A second **Mark attended** action is refused. **Mark not attended** removes the check-in.

The attendance page and event details page show:

- total registrations
- attended count
- not-yet-attended count

Attendance is restored from session storage with the registration list. Records that no longer match a restored registration are ignored.

## Testing results and known limitations

Final browser testing is recorded in [docs/07-Final-Testing.md](docs/07-Final-Testing.md). The December 27, 2026 review passed event card rendering, two-way binding, routing, invalid ID handling, event and registration validation, duplicate prevention, session continuity, refresh restoration, attendance tracking, statistics, responsive layouts, Release build, and publish.

### Known limitations

- Event, registration, session, and attendance data are educational client-side state for one browser tab.
- Event catalog edits stay in memory. A full page reload restores the original sample names, dates, and locations.
- Registering another attendee replaces the session display name and email with the latest registration.
- `/events?count=500` replaces the in-memory catalog until `/events` is opened without that query, or until the page is reloaded.
- A host without SPA fallback can return 404 for a direct request to a client route such as `/events`.
- The session and attendance features are not a secure login or a multi-user administration system.

## Documentation

- [Event Card](docs/01-Event-Card.md) — component parameters, `EventCallback`, and the original binding stage
- [Routing](docs/02-Routing.md) — routes, route parameters, and invalid ID behavior
- [Debugging and Optimization](docs/03-Debugging-and-Optimization.md) — validation, not-found handling, and listing performance
- [Registration](docs/04-Registration.md) — `EditForm`, model binding, and duplicate checks
- [State Management](docs/05-State-Management.md) — dependency injection, lifetimes, and session storage
- [Attendance Tracker](docs/06-Attendance-Tracker.md) — check-in, correction, and participation counts
- [Final Testing](docs/07-Final-Testing.md) — final QA results, fixes, and unverified scenarios
- [AI Assistance](docs/AI-Assistance.md) — how AI assistants were used during development
- [Submission](submission/Submission.md) — repository URL and Coursera grading checklist

`docs/01-Event-Card.md` describes the first Event Card stage. Later validation work moved the editors onto local fields, as described in this README and in `docs/03-Debugging-and-Optimization.md`.
