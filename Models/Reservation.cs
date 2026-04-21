using System.ComponentModel.DataAnnotations;
using APBD_5.Enums;

namespace APBD_5.Models;

public class Reservation : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int? Id { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    [Required(ErrorMessage = "Organizer name should not be empty")]
    public string? OrganizerName { get; set; }

    [Required(ErrorMessage = "Topic should not be empty")]
    public string? Topic { get; set; }
    [Required(ErrorMessage = "Date should not be empty")]
    public DateOnly? Date { get; set; }

    [Required(ErrorMessage = "StartTime should not be empty")]
    public TimeOnly? StartTime { get; set; }

    [Required(ErrorMessage = "EndTime should not be empty")]
    public TimeOnly? EndTime { get; set; }

    [Required(ErrorMessage = "ReservationStatus should not be empty")]
    public ReservationStatus Status { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartTime >= EndTime)
        {
            yield return new ValidationResult(
                "Start Time must be earlier than End Time.",
                [nameof(StartTime)]
            );
        }
    }
}