using EventEase.Data;
using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Stores registrations in memory and restores them from browser session storage.
/// </summary>
public class RegistrationService
{
    public const string StorageKey = "eventease.registrations";

    private readonly BrowserSessionStorage sessionStorage;
    private readonly List<Registration> registrations = [];
    private int nextId = 1;
    private bool initialized;

    public RegistrationService(BrowserSessionStorage sessionStorage)
    {
        this.sessionStorage = sessionStorage;
    }

    public event Action? OnChange;

    public async Task InitializeAsync()
    {
        if (initialized)
        {
            return;
        }

        var storedRegistrations = await sessionStorage.GetAsync<List<Registration>>(StorageKey);
        registrations.Clear();

        if (storedRegistrations is not null)
        {
            registrations.AddRange(storedRegistrations);
            nextId = registrations.Count == 0 ? 1 : registrations.Max(registration => registration.Id) + 1;
        }

        initialized = true;
        NotifyStateChanged();
    }

    public Registration? GetRegistrationById(int registrationId) =>
        registrations.FirstOrDefault(registration => registration.Id == registrationId);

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

    public async Task<RegistrationResult> RegisterAsync(Registration registration)
    {
        await InitializeAsync();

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
        await PersistAsync();
        NotifyStateChanged();
        return RegistrationResult.Success(savedRegistration);
    }

    public async Task ClearAsync()
    {
        registrations.Clear();
        nextId = 1;
        await sessionStorage.RemoveAsync(StorageKey);
        initialized = true;
        NotifyStateChanged();
    }

    private async Task PersistAsync()
    {
        await sessionStorage.SetAsync(StorageKey, registrations);
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
