# EventEase

EventEase is a standalone Blazor WebAssembly application. It is being built as a Coursera practice project and will be developed in stages across three practice activities.

The application lists fictional corporate and social events with a reusable event card. Users can edit event name, date, and location with validation, open event details from a card, and register for an event with a validated form. Attendance tracking and session management are not included yet.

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

Event and registration data are not saved after the browser session ends. The project does not use a database, user accounts, or extra NuGet packages.

## Routes

| Page | Route |
| --- | --- |
| Home | `/` |
| Event listing | `/events` |
| Event details | `/events/{id}` |
| Event registration | `/events/{id}/register` |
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

Open **Events** in the navigation menu, or go to `/events`. Use **View details** on a card to open that event, then **Register for this event** to open the registration form. Enter an attendee name and a valid email address to save a registration.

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
│   └── EventNotFound.razor      # Shared not-found experience
├── Data/
│   └── EventCatalog.cs          # Shared in-memory sample and synthetic events
├── Models/
│   ├── Event.cs                 # Event model
│   ├── Registration.cs          # Registration model with validation attributes
│   └── NotWhiteSpaceAttribute.cs
├── Services/
│   ├── RegistrationService.cs   # In-memory registration storage and duplicate checks
│   └── RegistrationResult.cs
├── Layout/                      # Main layout and navigation
├── Pages/
│   ├── Home.razor               # Home page at /
│   ├── Events.razor             # Event listing page at /events
│   ├── EventDetails.razor       # Event details page at /events/{id}
│   ├── EventRegistration.razor  # Registration form at /events/{id}/register
│   ├── NotFound.razor           # Invalid route page
│   ├── Counter.razor
│   └── Weather.razor
├── Properties/
├── wwwroot/                     # Static files and host page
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
6. **Practice activities** — Remaining EventEase features will be added according to the Coursera practice activities.

## Documentation

- [Event Card](docs/01-Event-Card.md) — Razor components, parameters, `EventCallback`, two-way data binding, and test steps
- [Routing](docs/02-Routing.md) — Blazor routing, route parameters, programmatic navigation, and invalid ID behavior
- [Debugging and Optimization](docs/03-Debugging-and-Optimization.md) — Actual problems, fixes, performance measurements, and limitations
- [Registration](docs/04-Registration.md) — EditForm, validation, model binding, and the registration process
