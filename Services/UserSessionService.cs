using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Tracks the current browser-tab session and the events registered in that session.
/// </summary>
public class UserSessionService
{
    public const string StorageKey = "eventease.userSession";

    private readonly BrowserSessionStorage sessionStorage;
    private bool initialized;

    public UserSessionService(BrowserSessionStorage sessionStorage)
    {
        this.sessionStorage = sessionStorage;
    }

    public UserSession Current { get; private set; } = new();

    public event Action? OnChange;

    public async Task InitializeAsync()
    {
        if (initialized)
        {
            return;
        }

        var storedSession = await sessionStorage.GetAsync<UserSession>(StorageKey);
        Current = storedSession ?? new UserSession();
        initialized = true;
        NotifyStateChanged();
    }

    public async Task RecordRegistrationAsync(Registration registration)
    {
        await InitializeAsync();

        Current.DisplayName = registration.AttendeeName;
        Current.Email = registration.Email;
        Current.StartedAt ??= DateTime.Now;

        if (!Current.RegisteredEventIds.Contains(registration.EventId))
        {
            Current.RegisteredEventIds.Add(registration.EventId);
        }

        await sessionStorage.SetAsync(StorageKey, Current);
        NotifyStateChanged();
    }

    public bool IsRegisteredForEvent(int eventId) =>
        Current.RegisteredEventIds.Contains(eventId);

    public async Task ClearAsync()
    {
        Current = new UserSession();
        await sessionStorage.RemoveAsync(StorageKey);
        initialized = true;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
