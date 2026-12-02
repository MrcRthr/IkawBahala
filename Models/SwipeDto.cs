namespace IkawBahala.Models;

// SWIPE DTO
// what the browser sends (via fetch) for one swipe in a room
public record SwipeDto(string Code, int VenueId, bool Liked);
