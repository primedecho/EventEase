using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

/// <summary>
/// Represents one attendee registration for an event.
/// </summary>
public class Registration
{
    public int Id { get; set; }

    public int EventId { get; set; }

    [Required(ErrorMessage = "Attendee name is required.")]
    [NotWhiteSpace(ErrorMessage = "Attendee name is required.")]
    [MinLength(2, ErrorMessage = "Attendee name must be at least 2 characters.")]
    [StringLength(100, ErrorMessage = "Attendee name cannot exceed 100 characters.")]
    public string AttendeeName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [NotWhiteSpace(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(200, ErrorMessage = "Email address cannot exceed 200 characters.")]
    public string Email { get; set; } = string.Empty;

    public DateTime RegistrationDate { get; set; }
}
