# Event Routing

This stage adds Blazor routing for EventEase. Users can move from the home page to the event list, open a selected event, and reach a registration placeholder for that event. Full registration functionality is not implemented yet.

## Routes

| Page | Route | File |
| --- | --- | --- |
| Home | `/` | `Pages/Home.razor` |
| Event listing | `/events` | `Pages/Events.razor` |
| Event details | `/events/{Id}` | `Pages/EventDetails.razor` |
| Event registration | `/events/{Id}/register` | `Pages/EventRegistration.razor` |

`{Id}` is an integer route parameter. Sample events use IDs `1` through `6`.

## Blazor routing

Blazor uses a client-side router. `App.razor` contains a `Router` that inspects the current URL and renders the matching page component.

A page becomes routable when it has an `@page` directive:

```razor
@page "/events"
@page "/events/{Id:int}"
@page "/events/{Id:int}/register"
```

The `:int` constraint means the route matches only when the ID segment is an integer. `/events/1` matches the details page. `/events/abc` does not.

If no page matches, the router renders `Pages/NotFound.razor`.

Navigation inside the app uses Blazor links rather than full page reloads. `NavLink` is the usual choice for menus and page-to-page links. It can also apply an `active` CSS class when the current URL matches the link.

`NavigationManager` is used when C# code needs to change the URL. The details page injects `NavigationManager` and calls `NavigateTo` when the user clicks **Register for this event**.

## Route parameters

A route parameter captures a value from the URL and supplies it to the page component.

On the details page:

```razor
@page "/events/{Id:int}"

@code {
    [Parameter]
    public int Id { get; set; }
}
```

If the browser opens `/events/3`, Blazor sets `Id` to `3`. The page then loads the event with `EventCatalog.GetEventById(Id)`.

The registration page uses the same parameter in a longer route:

```razor
@page "/events/{Id:int}/register"
```

`OnParametersSet` reloads the selected event whenever the route parameter changes. That matters if the user moves from `/events/1` to `/events/2` without leaving the details component.

Each `EventCard` links to the matching details page:

```razor
<NavLink href="@($"events/{Event.Id}")">View details</NavLink>
```

## Programmatic navigation

Declarative navigation uses `NavLink` or an anchor. Programmatic navigation uses `NavigationManager`.

The details page keeps a **Register for this event** button. The click handler builds the registration URL from the current ID and navigates there:

```csharp
@inject NavigationManager Navigation

private void GoToRegistration()
{
    Navigation.NavigateTo($"events/{Id}/register");
}
```

This is useful when navigation happens after a button click or another C# action, rather than from a static link.

## Event lookup

`EventCatalog` now keeps one shared in-memory list. Listing, details, and registration pages all read from that list, so a details page can retrieve the selected event by ID. If no event has that ID, the details and registration pages show an **Event not found** message and a link back to `/events`.

## Navigation in the UI

- The sidebar uses `NavLink` for Home and Events.
- The home page uses `NavLink` to open `/events`.
- Each event card links to `/events/{Id}`.
- The details page links back to `/events` and navigates to `/events/{Id}/register`.
- The registration placeholder links back to the event details page and the event list.
- The not-found page links to Home and Events.

## How to test

1. Run the application with `dotnet run`.
2. Open `/` and use **View events** or the Events menu item.
3. From `/events`, open **View details** on a card and confirm the URL is `/events/{Id}` and the matching event is shown.
4. Click **Register for this event** and confirm the URL is `/events/{Id}/register` and the placeholder names that event.
5. Use the back links to return to details and the event list.
6. Open `/events/1`, then `/events/2`, and confirm the details page updates to the second event.
7. Enter an invalid event ID and record the result. See the investigation notes below.

## Invalid event ID behavior

Two different invalid cases were tested.

### Numeric ID that does not exist

Examples: `/events/99`, `/events/0`, `/events/-1`, or `/events/99/register`

The route still matches because the ID segment is an integer. The `:int` constraint also accepts `0` and negative numbers. The page loads, `GetEventById` returns no event, and EventEase shows **Event not found** with a link back to the event list. The registration placeholder is not shown for a missing event.

### ID that is not an integer

Example: `/events/abc` or `/events/abc/register`

The `:int` route constraint rejects the value, so neither the details page nor the registration page matches. Blazor renders the not-found page. The not-found page offers links to Home and Events.

## Out of scope

This stage does not add:

- A registration form or attendee storage
- Attendance tracking
- User sessions or authentication
- Persistent storage
