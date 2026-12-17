namespace IkawBahala.Models;

// SOLO PAGE
// filters (galing sa FilterViewModel) + yung list ng places na pasok
public class SoloViewModel : FilterViewModel
{
    public List<SoloPlace> Places { get; set; } = [];
}

// isang place sa list, kasama kung gaano kalayo sa user
public record SoloPlace(Venue Venue, double DistanceKm);
