using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace IkawBahala.Models;

// CATEGORY
// dapat eksaktong ganito yung spelling sa csv
// yung [Display] ay para lang sa pinapakita (dropdown, cards), di nito binabago yung nase-save sa db
public enum Category
{
    [Display(Name = "Fast Food")] FastFood,
    [Display(Name = "Study Hub")] StudyHub,
    Cafe,
    [Display(Name = "Activities")] Activity
}

public static class CategoryExtensions
{
    // DISPLAY NAME
    // FastFood -> "Fast Food", kung walang [Display] yung pangalan mismo
    public static string DisplayName(this Category c) =>
        typeof(Category).GetField(c.ToString())?.GetCustomAttribute<DisplayAttribute>()?.Name ?? c.ToString();
}

// ROOM STATUS
// lobby -> swiping -> matched / nomatch / tie
// pag tie, balik sa swiping (vote ulit) o tapos na as tieended (wala nang botohan)
public enum RoomStatus { Lobby, Swiping, Matched, NoMatch, Tie, TieEnded }
