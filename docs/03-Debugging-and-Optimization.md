# Debugging and Optimization

This stage reviews the existing EventEase application, fixes genuine problems found during testing, and measures listing performance with a larger synthetic dataset. No artificial bugs were added for this activity.

## Review method

The running application was tested in the browser before any optimization work. The review covered editable event fields, two-way binding, event IDs, routes, component rendering, and listing size.

The original sample list contains six events. That is enough to confirm behavior, but not enough to measure large-list rendering. A synthetic dataset was added so the same listing page can be loaded with 500 events at `/events?count=500`.

## Problems found

### Missing or invalid event names

Clearing an event name was accepted. The card heading became empty, the parent status message lost the name, and `/events/1` showed an empty title. A whitespace-only name was also accepted. No validation message was shown.

### Missing event locations

Clearing a location was accepted. The card displayed `Location:` with no value, and the parent status message also lost the location. No validation message was shown.

### Invalid dates

Clearing the date field left the input empty, but the card and parent status continued to show the previous date, `March 12, 2027`. The editor and the stored event disagreed. The non-nullable `DateTime` binding did not treat a cleared date as a value that needed validation.

### Incorrect data binding

Name and location binding updated the event immediately, including invalid empty values. Date binding failed to apply a cleared value, so the input and rendered date could diverge. Valid name, date, and location edits did update the card, which confirmed that two-way binding itself was working for valid input.

### Nonexistent event IDs

`/events/99`, `/events/0`, and `/events/99/register` already showed a basic **Event not found** message. The message was usable, but it did not match a shared not-found layout and did not offer a Home link.

### Invalid application routes

`/events/abc` and other unmatched routes already rendered the template not-found page. The page was brief and did not use the same not-found component as missing events.

### Unnecessary component rendering

Each valid keystroke on a card called `EventCallback`, which re-rendered the events page and every card. With six sample events this was hard to notice. With 500 cards, one name change took about the same time as the initial full-list render.

`EventCatalog.GetEventById` also scanned the list with `FirstOrDefault`. That lookup was not the main cost compared with rendering hundreds of cards, but ID lookup is now done through a dictionary.

### Performance with large event collections

The events page rendered every event card in one pass. There was no pagination or virtualization. A 500-event list created 500 cards and more than 12,000 DOM nodes.

## Fixes

### Validation

`EventCard` now keeps local editor values for name, date, and location. Two-way binding still updates those editor values as the user types or changes a field.

A value is copied onto the event only when it is valid:

- Name must contain non-whitespace characters
- Location must contain non-whitespace characters
- Date must be present and not the default `DateTime` value

Invalid values stay in the editor and show a message:

- `Event name is required.`
- `Location is required.`
- `Enter a valid event date.`

The card heading, date, and location continue to show the last valid event values. The details and registration pages therefore never receive an empty name or location from the editor.

### Date binding

The date editor now binds to `DateTime?`. A cleared date becomes `null`, the card shows **Enter a valid event date.**, and the stored event keeps its last valid date until the user picks another valid date.

### Not-found handling

`Components/EventNotFound.razor` provides one user-friendly not-found experience with Home and Events links.

- Missing or non-positive event IDs use this component on the details and registration pages
- Unmatched routes use the same component through `Pages/NotFound.razor`

### Rendering and large collections

The events page now paginates at six cards per page. Pagination was chosen instead of virtualization because each card is tall and contains edit fields.

Additional rendering changes:

- Cards use `@key="eventItem.Id"`
- `EventCard.ShouldRender` skips a card when neither the event nor the editor state changed
- The parent status banner stores the last displayed values and ignores duplicate callbacks
- The visible page is recalculated only when the page number or event count changes
- Event ID lookup uses a dictionary

The default six-event list still fits on one page, so the original listing layout remains familiar.

## Reproducible performance test

1. Run `dotnet run`.
2. Open `/events` and confirm the six sample events.
3. Open `/events?count=500`.
4. Confirm the page reports 500 events and renders one page of cards.
5. Use **Next** and **Previous** to move through the synthetic events.
6. Open a later event, such as `/events/7`, and confirm the details page finds that synthetic event.

Measurements below were taken in the Cursor browser after the WebAssembly app had already loaded. Each render measurement is the time from an in-app navigation to `/events?count=500` until the expected cards were present. Three runs were averaged.

### Before optimization

The unoptimized page rendered all 500 cards.

| Run | Render time | Cards in DOM | DOM nodes |
| --- | ---: | ---: | ---: |
| 1 | 548.4 ms | 500 | 12,050 |
| 2 | 551.5 ms | 500 | 12,050 |
| 3 | 557.1 ms | 500 | 12,050 |
| Average | 552.3 ms | 500 | 12,050 |

Updating one event name on that 500-card page took 539.2 ms.

### After optimization

The paginated page keeps 500 events in memory but renders 6 cards.

| Run | Render time | Cards in DOM | DOM nodes |
| --- | ---: | ---: | ---: |
| 1 | 7.4 ms | 6 | 199 |
| 2 | 6.3 ms | 6 | 199 |
| 3 | 6.2 ms | 6 | 199 |
| Average | 6.6 ms | 6 | 199 |

Updating one event name on the paginated 500-event page took 3.3 ms.

These numbers are from one local browser session. They show the rendering difference on this machine. They are not a general benchmark for every device or browser.

## Retest results

- Valid name, date, and location edits still update the card, parent status, details page, and registration placeholder.
- Empty or whitespace names, empty locations, and cleared dates show validation messages and do not overwrite the last valid event values.
- `/`, `/events`, `/events/1`, and `/events/1/register` still navigate correctly.
- `/events/99` and `/events/0` show **Event not found**.
- `/events/abc` shows **Page not found**.
- `/events?count=500` paginates the synthetic dataset, and `/events/7` loads the matching synthetic event.

## Limitations

- Event data is still stored only in memory for the current browser session.
- Validation runs in the browser. There is no server or database check.
- Pagination shows six cards at a time. Users must change pages to reach later events.
- The performance test uses generated names and locations. It measures listing and render cost, not real event content.
- The recorded timings include browser and automation overhead from one session and should be repeated if a more formal benchmark is needed.
- Registration remains a placeholder. Attendance tracking and session management are still out of scope.
