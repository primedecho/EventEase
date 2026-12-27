# Attendance Tracker

This stage adds a local attendance tracker for EventEase. After attendees register, the tracker can show who is registered, who has attended, and who has not yet attended. Attendance is a demonstration feature for the current browser tab. It is not a production multi-user administration system.

## What was added

| File | Purpose |
| --- | --- |
| `Models/AttendanceRecord.cs` | Registration ID, event ID, and check-in time |
| `Models/AttendanceStatus.cs` | Registered, attended, and not-yet-attended statuses |
| `Services/AttendanceService.cs` | Marks attendance, corrects check-ins, blocks duplicates, and restores state |
| `Services/AttendanceResult.cs` | Success or failure result returned by the service |
| `Pages/Attendance.razor` | Attendance page at `/attendance` |
| `Layout/NavMenu.razor` | Main navigation link to the attendance page |

## Data model

A `Registration` still represents someone who signed up for an event.

An `AttendanceRecord` represents a check-in:

- `RegistrationId` — the registration being marked present
- `EventId` — the event for that registration
- `AttendedAt` — date and time assigned when attendance is recorded

Attendance is stored separately from registration. A person must already be registered before they can be marked as attended.

## Statuses

Each attendee row shows three related statuses:

- **Registered** — the attendee has a saved registration
- **Attended** — an attendance record exists for that registration
- **Not yet attended** — the attendee is registered and has no attendance record

The page also shows participation statistics for the selected event:

- total registrations
- attended count
- not-yet-attended count

## State changes

`AttendanceService` is registered as a scoped service, the same lifetime used by the other EventEase state services.

When attendance is marked:

1. The service confirms the registration exists.
2. It rejects the update if that registration already has an attendance record.
3. It saves one new `AttendanceRecord`.
4. It writes the attendance list to session storage.
5. It raises `OnChange` so the attendance page and related components refresh.

When attendance is corrected, the matching record is removed, storage is updated, and subscribers are notified.

The attendance page subscribes to both `RegistrationService.OnChange` and `AttendanceService.OnChange`. A new registration, a check-in, or a correction updates the attendee list and the counts immediately.

## Duplicate prevention

There can be only one attendance record per registration ID.

- The service refuses a second **Mark attended** action for the same registration.
- Restored storage data is filtered so a duplicate registration ID is kept only once.
- The interface hides **Mark attended** after a successful check-in and shows **Mark not attended** instead.

## Persistence

Attendance uses the same browser session storage approach as registrations and the user session.

The stored key is `eventease.attendance`.

On startup, `SessionPanel` restores registrations first, then attendance, then the current session. Attendance records that no longer match a restored registration are ignored.

**Clear session** now also clears attendance records and removes the attendance storage key.

A page refresh restarts the Blazor application. Session storage then restores registrations and attendance for the current tab.

## How to test

1. Run `dotnet run`.
2. Register at least one attendee for an event.
3. Open **Attendance** in the main navigation, or use **Track attendance** on the event details page.
4. Select the event and confirm the registered attendee appears as **Registered** and **Not yet attended**.
5. Click **Mark attended**. Confirm the status and attended count update.
6. Click **Mark not attended**. Confirm the attendee returns to **Not yet attended**.
7. Mark the attendee as attended again, then refresh the browser. The attended status should return.
8. Open the attendance page again and confirm a second attendance record is not created for the same registration.
9. Click **Clear session** and confirm the attendance list is empty after the registration data is cleared.

## Limitations

- Attendance is local to one browser tab and is not shared with other users or devices.
- Anyone using the same tab can mark or correct attendance.
- This is not a secure staff login or a production check-in system.
- Event catalog edits remain in-memory only and are not part of attendance storage.
