namespace IkawBahala.Models;

// FILTER FORM
// what the filter form sends, used by solo mode and create room
public class FilterViewModel
{
    // empty means any category
    public Category? Category { get; set; }
    public int MaxPriceTier { get; set; } = 3;

    // the form gives 1, 3, 5 or 10
    public double RadiusKm { get; set; } = 5;

    // defaults to pup sta. mesa in case the user blocks location
    public double Lat { get; set; } = 14.5986;
    public double Lng { get; set; } = 121.0108;
}
