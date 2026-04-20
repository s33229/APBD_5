using System.ComponentModel.DataAnnotations;
using APBD_5.Enums;

namespace APBD_5.Models;

public class Reservation : IValidatableObject
{
    public int Id { get; set; }
    public int RoomId { get; set; }

    [Required(ErrorMessage = "Organizer name should not be empty")]
    public required string OrganizerName { get; set; }

    [Required(ErrorMessage = "Topic should not be empty")]
    public required string Topic { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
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