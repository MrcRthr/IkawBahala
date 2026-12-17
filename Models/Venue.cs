using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IkawBahala.Models;

// VENUE
// isang place (kainan, tambayan), galing sa Data/venues.csv
public class Venue
{
    public int Id { get; set; }

    // VALIDATION
    // itong mga [Required], [StringLength], [Range] din yung ginagamit ng admin form para sa error messages
    [Required(ErrorMessage = "Lagay mo yung pangalan.")]
    [StringLength(100, ErrorMessage = "Hanggang 100 characters lang.")]
    public string Name { get; set; } = "";

    public Category Category { get; set; }

    // 1 = ₱, 2 = ₱₱, 3 = ₱₱₱
    [Range(1, 3, ErrorMessage = "1, 2 o 3 lang.")]
    [Display(Name = "Price")]
    public int PriceTier { get; set; }

    [Range(-90, 90, ErrorMessage = "Latitude dapat -90 hanggang 90.")]
    [Display(Name = "Latitude")]
    public double Lat { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude dapat -180 hanggang 180.")]
    [Display(Name = "Longitude")]
    public double Lng { get; set; }

    [Required(ErrorMessage = "Lagay mo yung address.")]
    [StringLength(200, ErrorMessage = "Hanggang 200 characters lang.")]
    public string Address { get; set; } = "";

    // maikling kwento tungkol sa place, lumalabas sa solo list
    [Required(ErrorMessage = "Lagay mo yung description.")]
    [StringLength(500, ErrorMessage = "Hanggang 500 characters lang.")]
    public string Description { get; set; } = "";

    [StringLength(300, ErrorMessage = "Hanggang 300 characters lang.")]
    [Display(Name = "Photo (path or link)")]
    public string? ImageUrl { get; set; }

    // website o facebook page, ito yung binubuksan ng "Webpage" button
    [StringLength(300, ErrorMessage = "Hanggang 300 characters lang.")]
    [Display(Name = "Webpage link")]
    public string? Webpage { get; set; }

    // PHOTO
    // placeholder pag walang photo o hindi totoong path (hal. "Jollibee" lang yung nakalagay)
    [NotMapped]
    public string PhotoUrl =>
        ImageUrl is { } u && (u.StartsWith('/') || u.StartsWith("http://") || u.StartsWith("https://"))
            ? u : "/images/placeholder.svg";

    // WEBPAGE LINK
    // totoong link kung meron (hal. "kfc.com.ph" -> https://kfc.com.ph)
    // kung pangalan lang ng page yung nasa csv (hal. "Facebook"), google search na lang ng place
    // para laging may mabubuksan yung "Webpage" button
    [NotMapped]
    public string WebpageUrl => RealWebpage() ?? "https://www.google.com/search?q=" + Uri.EscapeDataString($"{Name} {Address}");

    private string? RealWebpage()
    {
        var w = Webpage?.Trim();
        if (string.IsNullOrEmpty(w) || w.Contains(' ')) return null;
        if (!w.StartsWith("http://") && !w.StartsWith("https://"))
        {
            if (!w.Contains('.')) return null;
            w = "https://" + w;
        }
        return Uri.TryCreate(w, UriKind.Absolute, out var uri) ? uri.ToString() : null;
    }
}
