using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Outcome of an attempted event registration.
/// </summary>
public sealed class RegistrationResult
{
    public bool Succeeded { get; init; }

    public string? ErrorMessage { get; init; }

    public Registration? Registration { get; init; }

    public static RegistrationResult Success(Registration registration) =>
        new()
        {
            Succeeded = true,
            Registration = registration
        };

    public static RegistrationResult Failure(string errorMessage) =>
        new()
        {
            Succeeded = false,
            ErrorMessage = errorMessage
        };
}
