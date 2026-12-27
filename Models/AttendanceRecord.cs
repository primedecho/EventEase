namespace EventEase.Models;

/// <summary>
/// One attendance check-in for a registration.
/// Duplicate records for the same registration are not allowed.
/// </summary>
public class AttendanceRecord
{
    public int RegistrationId { get; set; }

    public int EventId { get; set; }

    public DateTime AttendedAt { get; set; }
}
