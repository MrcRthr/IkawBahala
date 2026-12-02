namespace IkawBahala.Models;

// CATEGORY
// dapat eksaktong ganito yung spelling sa csv
public enum Category { Cafe, FastFood, Restaurant, MilkTea, Hangout }

// ROOM STATUS
// lobby -> swiping -> matched / nomatch / tie
// pag tie, balik sa swiping (vote ulit) o tapos na as tieended (wala nang botohan)
public enum RoomStatus { Lobby, Swiping, Matched, NoMatch, Tie, TieEnded }
