using System.ComponentModel.DataAnnotations;

namespace WebApplication2;

public class Room
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string BuildingCode { get; set; }
    public int Floor { get; set; }
    [Range(1, 500)]
    public int Capacity { get; set; }
    public bool HasProjector { get; set; }
    public bool IsActive { get; set; }
}