# Event Registration

This stage replaces the registration placeholder with a working form. Attendees can register for a selected event. Registrations stay in memory for the current browser session. Attendance tracking and user sessions are still out of scope.

## What was added

| File | Purpose |
| --- | --- |
| `Models/Registration.cs` | Registration ID, event ID, attendee name, email address, and registration date |
| `Models/NotWhiteSpaceAttribute.cs` | Rejects whitespace-only name and email values |
| `Services/RegistrationService.cs` | Saves registrations, counts attendees, and blocks duplicates |
| `Services/RegistrationResult.cs` | Success or failure result returned by the service |
| `Pages/EventRegistration.razor` | EditForm registration page |
| `Pages/EventDetails.razor` | Shows the registered attendee count and names |
| `Components/EventCard.razor` | Shows the registered attendee count on each card |

## Registration model

`Registration` stores:

- `Id` — unique registration ID assigned by the service
- `EventId` — ID of the selected event
- `AttendeeName` — attendee name entered on the form
- `Email` — attendee email address entered on the form
- `RegistrationDate` — date and time assigned when the registration is saved

The form binds only the name and email. The service sets the registration ID, event ID, and registration date.

## EditForm

`EditForm` is the Blazor form component. It creates an edit context for a model and decides whether a submit is valid.

```razor
<EditForm Model="registration" OnValidSubmit="HandleValidSubmit" OnInvalidSubmit="HandleInvalidSubmit">
    <DataAnnotationsValidator />
    ...
</EditForm>
```

- `Model` is the `Registration` object being edited
- `OnValidSubmit` runs only when validation succeeds
- `OnInvalidSubmit` runs when validation fails, so the page can refuse the submission and show a form-level message

`DataAnnotationsValidator` connects the form to the validation attributes on `Registration`.

## Input components and model binding

The form uses Blazor input components instead of plain HTML inputs:

```razor
<InputText id="attendee-name" @bind-Value="registration.AttendeeName" />
<InputText id="attendee-email" @bind-Value="registration.Email" />
```

`@bind-Value` is two-way model binding. Typing in the input updates the `Registration` property, and the property value is shown in the input. Because the inputs belong to `EditForm`, Blazor also marks fields as modified and runs validation as the user edits them.

## Validation

`Registration` uses DataAnnotations:

- `[Required]` and `[NotWhiteSpace]` require a real attendee name and email
- `[MinLength(2)]` rejects a one-character name
- `[EmailAddress]` requires a valid email format
- `[StringLength]` keeps the values within a reasonable length

Field-level messages come from:

```razor
<ValidationMessage For="@(() => registration.AttendeeName)" />
<ValidationMessage For="@(() => registration.Email)" />
```

If the form is invalid, `HandleInvalidSubmit` runs and the registration is not saved.

## Registration process

1. The user opens `/events/{id}/register`.
2. The page loads the selected event and shows its current details and attendee count.
3. The user enters a name and email, then submits the form.
4. `EditForm` validates the model. Invalid submissions stop here.
5. A valid submission calls `RegistrationService.Register`.
6. The service rejects a missing event or a duplicate email for the same event.
7. A new registration receives the next ID and the current date and time, then is stored in memory.
8. The page shows a success message, clears the form, and refreshes the attendee count and registration list.
9. The event details page and event card read the same service, so the registered event information stays consistent.

Duplicate checks compare event ID and email address, ignoring email letter case. The same email can register for a different event.

## How to test

1. Run `dotnet run`.
2. Open `/events/1/register`.
3. Submit the empty form. Name and email messages should appear, and no registration should be saved.
4. Enter a name and an invalid email such as `not-an-email`. The email message should appear, and the form should not save.
5. Enter a valid name and email. The page should show a success message, clear the form, and list the new registration.
6. Open `/events/1` and confirm the attendee count and name are updated.
7. Return to `/events` and confirm the event card shows the new attendee count.
8. Register the same email for the same event again. The page should reject the duplicate.
9. Register the same email for a different event. That registration should succeed.

## Out of scope

This stage does not add:

- Attendance tracking
- User accounts or sessions
- Persistent storage
- Email confirmation
