namespace IkawBahala.Models;

// TIED VENUE
// a tied place plus how far it is from the room's location
public record TiedVenue(Venue Venue, double DistanceKm);

// RESULT PAGE
// everything the result page needs
public class ResultViewModel
{
    public Room Room { get; set; } = null!;

    // only filled when it's a tie (Tie or TieEnded)
    public List<TiedVenue> Tied { get; set; } = new();

    public bool IsHost { get; set; }
}
