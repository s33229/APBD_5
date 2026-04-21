using System.ComponentModel.DataAnnotations;

namespace APBD_5.Models;

public class Room
{
    [Range(1, int.MaxValue)]
    public int? Id { get; set; }

    [Required(ErrorMessage = "Name cannot be empty.")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Building code cannot be empty.")]
    public string? BuildingCode { get; set; }

    [Required(ErrorMessage = "Floor must be specified.")]
    [Range(-1, 10, ErrorMessage = "Floor number must be in range [-1, 10]")]
    public int? Floor { get; set; }

    [Required(ErrorMessage = "Capacity must be specified.")]
    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than 0.")]
    public int? Capacity { get; set; }

    [Required(ErrorMessage = "Projector presence must be specified.")]
    public bool HasProjector { get; set; }

    [Required(ErrorMessage = "Avaliability of room must be specified.")]
    public bool IsActive { get; set; }
}