namespace IkawBahala.Models;

// SWIPE DTO
// yung sine-send ng browser (gamit fetch) para sa isang swipe sa room
public record SwipeDto(string Code, int VenueId, bool Liked);
