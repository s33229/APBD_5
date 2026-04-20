using System.ComponentModel.DataAnnotations;

namespace APBD_5.Models;

public class Room
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name cannot be empty.")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "Building code cannot be empty.")]
    public required string BuildingCode { get; set; }

    [Required]
    [Range(-1, 10, ErrorMessage = "Floor number must be in range [-1, 10]")]
    public required int Floor { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than 0.")]
    public required int Capacity { get; set; }

    [Required(ErrorMessage = "Projector presence must be specified.")]
    public required bool HasProjector { get; set; }

    [Required(ErrorMessage = "Avaliability of room must be specified.")]
    public required bool IsActive { get; set; }
}