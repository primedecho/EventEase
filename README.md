# EventEase

EventEase is a standalone Blazor WebAssembly application. It is being built as a Coursera practice project and will be developed in stages across three practice activities.

This repository currently contains the starter application created from the Blazor WebAssembly Standalone template. Event management features have not been added yet.

## Status

The project is initialized. The default Blazor pages are in place so the app can be built and run. Event listing, registration, and related EventEase functionality will be added in later stages.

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

## Project structure

```text
EventEase/
├── App.razor                    # Root router
├── Program.cs                   # Blazor WebAssembly host
├── EventEase.csproj
├── README.md
├── .gitignore
├── Layout/                      # Main layout and navigation
├── Pages/                       # Starter pages: Home, Counter, Weather
├── Properties/
├── wwwroot/                     # Static files and host page
└── docs/                        # Course notes and activity documentation
```

`bin/` and `obj/` are build output folders. They are ignored by Git and are not part of the published source.

## Development stages

The project will be built in separate stages. Each stage will be committed and pushed on its own.

1. **Repository setup** — Created the Blazor WebAssembly application, Git repository, `.gitignore`, README, and `docs` folder.
2. **Practice activities** — Event management features will be added according to the three Coursera practice activities.

## Documentation

Course notes and activity documentation will be added to the [`docs`](docs/) directory as the project progresses.
