# Event Card Component

This stage adds the first EventEase feature: a reusable event card, an in-memory event list, and an events page. Registration, attendance tracking, and session management are not included yet.

## What was added

| File | Purpose |
| --- | --- |
| `Models/Event.cs` | Event data: ID, name, date, location, and description |
| `Data/EventCatalog.cs` | In-memory collection of fictional corporate and social events |
| `Components/EventCard.razor` | Reusable card that displays one event and binds editable fields |
| `Components/EventCard.razor.css` | Card styling |
| `Pages/Events.razor` | Event listing page at `/events` |
| `Pages/Home.razor` | Home page now introduces EventEase and links to the events page |
| `Layout/NavMenu.razor` | Adds an Events navigation link |

## Event model

`Event` is a simple C# class. Each instance stores:

- `Id` — unique event ID
- `Name` — event name
- `Date` — event date
- `Location` — event location
- `Description` — short event description

The listing page loads six sample events from `EventCatalog`. Three are corporate events and three are social events. The data lives in memory for the current browser session.

## Razor components

A Razor component is a reusable UI building block. It combines HTML markup with C# code in a `.razor` file.

`EventCard` is a component. The events page does not repeat the card markup for every event. It renders `<EventCard>` once for each item in the list. If the card layout changes later, every event on the page picks up that change.

`Pages/Events.razor` is also a Razor component. It is a routable page because it has an `@page "/events"` directive.

## Component parameters

Component parameters pass data from a parent component to a child component.

On the events page, each card receives one event:

```razor
<EventCard Event="eventItem" EventChanged="HandleEventChanged" />
```

Inside `EventCard`, `[Parameter]` marks `Event` as a value the parent can set:

```csharp
[Parameter, EditorRequired]
public Event Event { get; set; } = default!;
```

`[EditorRequired]` tells the compiler the parent should supply `Event`. The card then reads `Event.Name`, `Event.Date`, `Event.Location`, and the other properties to render the UI.

Data flows **parent to child** through parameters.

## Two-way data binding

Two-way data binding keeps an input field and a C# value in sync.

`EventCard` binds three editable fields:

- Event name: `@bind="Event.Name"` with `@bind:event="oninput"`
- Event date: `@bind-Value="Event.Date"` on `InputDate`
- Location: `@bind="Event.Location"` with `@bind:event="oninput"`

`@bind:event="oninput"` updates the model as the user types, not only when the field loses focus. The card heading, date, and location text read those same properties, so the rendered UI changes immediately.

Because `Event` is a class, the parent and child share the same object. When a bound field updates `Event.Name`, the object in the parent list already contains the new name.

## EventCallback

`EventCallback` lets a child component notify its parent that something happened.

`EventCard` exposes:

```csharp
[Parameter]
public EventCallback<Event> EventChanged { get; set; }
```

After a bound field changes, `@bind:after="NotifyParentAsync"` calls `EventChanged.InvokeAsync(Event)`. The events page handles that callback:

```csharp
private void HandleEventChanged(Event updatedEvent)
{
    lastChangedEvent = updatedEvent;
}
```

The page then shows a status message with the latest name, date, location, and ID. That message is parent UI. It updates because the child sent the change upward.

The full flow is:

1. The parent passes an `Event` into `EventCard` through a parameter.
2. The user edits a bound field. Two-way binding writes the new value into the event object.
3. The card re-renders its own heading, date, and location from that object.
4. The card invokes `EventCallback`.
5. The parent stores the updated event and re-renders the status message.

## How to test

1. Run the application with `dotnet run`.
2. Open `/events`.
3. Confirm six event cards are shown, each with ID, name, date, location, description, and edit fields.
4. Change an event name. The card title should update as you type.
5. Change the date and location. The date and location text on the same card should update.
6. Confirm the **Last updated event** message at the top of the page shows the edited values. That message is updated by `EventCallback`.
7. Edit a second card and confirm the status message switches to that event.

## Out of scope

This stage does not add:

- Event registration
- Attendance tracking
- User sessions or authentication
- Persistent storage
