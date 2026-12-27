# EventEase

EventEase is a standalone Blazor WebAssembly application. It is being built as a Coursera practice project and will be developed in stages across three practice activities.

The application currently lists fictional corporate and social events with a reusable event card. Users can edit an event name, date, and location through two-way data binding. Registration, attendance tracking, and session management are not included yet.

## Features

- Display an in-memory list of corporate and social events
- Render each event with a reusable `EventCard` component
- Show event ID, name, date, location, and description
- Edit event name, date, and location with two-way data binding
- Notify the parent events page of changes through `EventCallback`

Event data is not saved after the browser session ends. The project does not use a database, user accounts, or extra NuGet packages.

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

Open **Events** in the navigation menu, or go to `/events`. Edit a card's name, date, or location to see the bound values and the parent status message update.

## Project structure

```text
EventEase/
├── App.razor                    # Root router
├── Program.cs                   # Blazor WebAssembly host
├── EventEase.csproj
├── README.md
├── .gitignore
├── Components/
│   ├── EventCard.razor          # Reusable event card with two-way binding
│   └── EventCard.razor.css
├── Data/
│   └── EventCatalog.cs          # In-memory sample events
├── Models/
│   └── Event.cs                 # Event model
├── Layout/                      # Main layout and navigation
├── Pages/
│   ├── Home.razor               # Home page
│   ├── Events.razor             # Event listing page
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
3. **Practice activities** — Remaining EventEase features will be added according to the Coursera practice activities.

## Documentation

- [Event Card](docs/01-Event-Card.md) — Razor components, parameters, `EventCallback`, two-way data binding, and test steps
