using System.ComponentModel.DataAnnotations;

namespace IkawBahala.Models;

// CATEGORY
// dapat eksaktong ganito yung spelling sa csv
// yung [Display] ay para lang sa dropdown, di nito binabago yung nase-save sa db
public enum Category
{
    Cafe,
    [Display(Name = "Fast Food")] FastFood,
    Restaurant,
    [Display(Name = "Milk Tea")] MilkTea,
    Hangout
}

// ROOM STATUS
// lobby -> swiping -> matched / nomatch / tie
// pag tie, balik sa swiping (vote ulit) o tapos na as tieended (wala nang botohan)
public enum RoomStatus { Lobby, Swiping, Matched, NoMatch, Tie, TieEnded }
