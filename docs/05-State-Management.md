# State Management and Session Tracking

This stage adds shared client-side state for EventEase. The application now tracks a simple browser-tab session, remembers the current user's registered events, and restores that state after a refresh. This is educational session management. It is not authentication, and browser storage does not verify identity.

## What was added

| File | Purpose |
| --- | --- |
| `Models/UserSession.cs` | Display name, email, registered event IDs, and session start time |
| `Services/BrowserSessionStorage.cs` | JSON access to `sessionStorage` through JavaScript interop |
| `Services/UserSessionService.cs` | Current session state, registration tracking, and session clearing |
| `Services/RegistrationService.cs` | Registration list now restores from session storage |
| `wwwroot/js/sessionStorage.js` | Small JavaScript helpers for `sessionStorage` |
| `Components/SessionPanel.razor` | Shows the current session and a **Clear session** button |
| `Layout/MainLayout.razor` | Displays the session panel on every page |

## Service registration

Services are registered in `Program.cs` before the Blazor host starts:

```csharp
builder.Services.AddScoped<BrowserSessionStorage>();
builder.Services.AddScoped<RegistrationService>();
builder.Services.AddScoped<UserSessionService>();
```

A component asks for a service with `@inject`:

```razor
@inject UserSessionService UserSessionService
```

Blazor creates the service and supplies the same instance to every component that requests it during the current app lifetime.

## Dependency injection

Dependency injection means a component does not construct its own session or registration store. It receives the shared service from Blazor.

That is what allows the registration page, details page, event cards, and session panel to see the same state. When the registration page saves a registration, the other components can read the updated service data.

## Service lifetime

Blazor supports singleton, scoped, and transient lifetimes.

- **Singleton** creates one instance for the whole application.
- **Scoped** creates one instance for the current scope. In Blazor WebAssembly, a scoped service lasts for the browser tab's running application.
- **Transient** creates a new instance every time the service is requested.

EventEase registers the state services as scoped. That matches the usual Blazor WebAssembly pattern and keeps one shared session while the user navigates between pages.

A page refresh restarts the WebAssembly application, so the in-memory scoped services start empty. Session storage is used to restore the previous state after that restart.

## Shared state

`UserSessionService` keeps:

- the current display name
- the current email address
- the event IDs registered in this session
- the time the session started

`RegistrationService` keeps the registration records used by event counts and attendee lists.

When either service changes, it raises `OnChange`. Components that display shared state subscribe to that event and call `StateHasChanged`. `SessionPanel`, the events page, the details page, and the registration page all refresh this way.

The session panel also initializes both services after the first render, because JavaScript interop is not available until the browser is ready.

## Browser session storage

`sessionStorage` keeps data for the current browser tab. Closing the tab clears it. Refreshing the tab keeps it.

Blazor cannot call `sessionStorage` directly from C#, so EventEase uses JavaScript interop:

```javascript
window.eventEaseSessionStorage = {
    getItem: function (key) { return sessionStorage.getItem(key); },
    setItem: function (key, value) { sessionStorage.setItem(key, value); },
    removeItem: function (key) { sessionStorage.removeItem(key); }
};
```

`BrowserSessionStorage` serializes C# objects to JSON and calls those functions.

Two keys are stored:

- `eventease.userSession` — current session name, email, and registered event IDs
- `eventease.registrations` — registration records needed to restore attendee counts
- `eventease.attendance` — attendance records restored with the registration list

No passwords, tokens, or other credentials are stored.

## Session process

1. The app starts and `SessionPanel` restores session storage.
2. The user registers for an event.
3. `RegistrationService` saves the registration and `UserSessionService` records the current user and event ID.
4. Both services write the updated state to session storage and notify subscribers.
5. Navigation keeps the same scoped services, so the session panel and event pages stay in sync.
6. A refresh restarts the app, then session storage restores the session and registrations.
7. **Clear session** empties the session, registration, and attendance services and removes the stored keys.

## How to test

1. Run `dotnet run`.
2. Confirm the session panel says there is no active session.
3. Register for an event and confirm the panel shows the attendee name, email, and registered event.
4. Navigate to Home, Events, and the event details page. The session panel should keep the same information.
5. Refresh the browser. The session panel, attendee count, and registered-event message should return.
6. Click **Clear session**. The panel should return to the empty state, and the restored registration data should disappear.
7. Refresh again and confirm the cleared session stays empty.

## Limitations

- This is client-side state for one browser tab. It is not a secure login.
- Anyone using the same tab can see or clear the stored session data.
- Session storage is not a database and is not shared across browsers or devices.
- Event catalog edits made on the listing page are still in-memory only and are not part of session storage.
