namespace IkawBahala.Models;

// CATEGORY
// the csv has to use these exact spellings
public enum Category { Cafe, FastFood, Restaurant, MilkTea, Hangout }

// ROOM STATUS
// lobby -> swiping -> matched / nomatch / tie
// a tie goes back to swiping (vote again) or ends as tieended (no more voting)
public enum RoomStatus { Lobby, Swiping, Matched, NoMatch, Tie, TieEnded }
