using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Outcome of an attempted attendance update.
/// </summary>
public sealed class AttendanceResult
{
    public bool Succeeded { get; init; }

    public string? ErrorMessage { get; init; }

    public AttendanceRecord? Record { get; init; }

    public static AttendanceResult Success(AttendanceRecord? record = null) =>
        new()
        {
            Succeeded = true,
            Record = record
        };

    public static AttendanceResult Failure(string errorMessage) =>
        new()
        {
            Succeeded = false,
            ErrorMessage = errorMessage
        };
}
