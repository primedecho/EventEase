using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

/// <summary>
/// Rejects empty or whitespace-only strings during DataAnnotations validation.
/// </summary>
public sealed class NotWhiteSpaceAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) =>
        value is string text && !string.IsNullOrWhiteSpace(text);
}
