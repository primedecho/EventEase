using EventEase.Data;
using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Stores registrations in memory for the current browser session.
/// </summary>
public class RegistrationService
{
    private readonly List<Registration> registrations = [];
    private int nextId = 1;

    public IReadOnlyList<Registration> GetRegistrationsForEvent(int eventId) =>
        registrations
            .Where(registration => registration.EventId == eventId)
            .ToList();

    public int GetRegistrationCount(int eventId) =>
        registrations.Count(registration => registration.EventId == eventId);

    public bool IsRegistered(int eventId, string email)
    {
        var normalizedEmail = email.Trim();
        return registrations.Any(registration =>
            registration.EventId == eventId
            && string.Equals(registration.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase));
    }

    public RegistrationResult Register(Registration registration)
    {
        if (EventCatalog.GetEventById(registration.EventId) is null)
        {
            return RegistrationResult.Failure("The selected event could not be found.");
        }

        var attendeeName = registration.AttendeeName.Trim();
        var email = registration.Email.Trim();

        if (IsRegistered(registration.EventId, email))
        {
            return RegistrationResult.Failure("This attendee is already registered for this event.");
        }

        var savedRegistration = new Registration
        {
            Id = nextId++,
            EventId = registration.EventId,
            AttendeeName = attendeeName,
            Email = email,
            RegistrationDate = DateTime.Now
        };

        registrations.Add(savedRegistration);
        return RegistrationResult.Success(savedRegistration);
    }
}
