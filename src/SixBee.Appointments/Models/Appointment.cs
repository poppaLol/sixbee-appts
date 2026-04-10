using System.ComponentModel.DataAnnotations;

namespace SixBee.Appointments.Models;

public class Appointment
{
    public long Id { get; set; }

    [Required]
    [StringLength(255)]
    public string Name { get; set; } = string.Empty;

    public string? AppointmentReference { get; set; }

    [Required]
    [Display(Name = "Appointment Date and Time (UK time)")]
    public DateTime AppointmentDateTime { get; set; }

    [Required]
    [Display(Name = "Desc")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Contact Number")]
    [StringLength(50)]
    public string ContactNumber { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    public bool Approved { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public long? ApprovedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}