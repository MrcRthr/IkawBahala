using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IkawBahala.Models;

// VENUE
// isang place (kainan, tambayan), galing sa Data/venues.csv
public class Venue
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    public Category Category { get; set; }

    // 1 = ₱, 2 = ₱₱, 3 = ₱₱₱
    [Range(1, 3)] public int PriceTier { get; set; }

    public double Lat { get; set; }
    public double Lng { get; set; }
    [StringLength(200)] public string Address { get; set; } = "";

    // maikling kwento tungkol sa place, lumalabas sa solo list
    [StringLength(500)] public string Description { get; set; } = "";
    [StringLength(300)] public string? ImageUrl { get; set; }

    // website o facebook page, ito yung binubuksan ng "Webpage" button
    [StringLength(300)] public string? Webpage { get; set; }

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
