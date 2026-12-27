namespace EventEase.Models;

/// <summary>
/// Basic client-side session information for the current browser tab.
/// This is educational state, not a verified user identity.
/// </summary>
public class UserSession
{
    public string DisplayName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public List<int> RegisteredEventIds { get; set; } = [];

    public DateTime? StartedAt { get; set; }

    public bool HasUser =>
        !string.IsNullOrWhiteSpace(DisplayName) && !string.IsNullOrWhiteSpace(Email);
}
