namespace IkawBahala.Models;

// TIED VENUE
// yung place na tie, plus kung gaano kalayo siya sa location ng room
public record TiedVenue(Venue Venue, double DistanceKm);

// RESULT PAGE
// lahat ng kailangan ng result page
public class ResultViewModel
{
    public Room Room { get; set; } = null!;

    // may laman lang 'to pag tie (Tie o TieEnded)
    public List<TiedVenue> Tied { get; set; } = new();

    public bool IsHost { get; set; }
}
