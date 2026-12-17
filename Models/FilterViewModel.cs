namespace IkawBahala.Models;

// FILTER FORM
// yung sine-send ng filter form, gamit ng solo mode tsaka create room
public class FilterViewModel
{
    // pag empty, kahit anong category
    public Category? Category { get; set; }
    public int MaxPriceTier { get; set; } = 3;

    // 1, 3, 5 o 10 lang yung pagpipilian sa form
    // rooms lang gumagamit nito, walang distance limit sa solo
    public double RadiusKm { get; set; } = 5;

    // default sa pup sta. mesa, kung sakaling i-block ng user yung location
    public const double DefaultLat = 14.5986, DefaultLng = 121.0108;
    public double Lat { get; set; } = DefaultLat;
    public double Lng { get; set; } = DefaultLng;
}
