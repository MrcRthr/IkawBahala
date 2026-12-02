using System.ComponentModel.DataAnnotations;

namespace IkawBahala.Models;

// VENUE
// isang lugar na pwede i-swipe, galing sa Data/venues.csv
public class Venue
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    public Category Category { get; set; }

    // 1 = ₱, 2 = ₱₱, 3 = ₱₱₱
    [Range(1, 3)] public int PriceTier { get; set; }

    public double Lat { get; set; }
    public double Lng { get; set; }
    [StringLength(200)] public string Address { get; set; } = "";
    [StringLength(300)] public string? ImageUrl { get; set; }
}
