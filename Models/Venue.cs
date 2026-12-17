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
    [Required(ErrorMessage = "Please enter a name.")]
    [StringLength(100, ErrorMessage = "Maximum of 100 characters.")]
    public string Name { get; set; } = "";

    public Category Category { get; set; }

    // 1 = ₱, 2 = ₱₱, 3 = ₱₱₱
    [Range(1, 3, ErrorMessage = "Price must be 1, 2 or 3.")]
    [Display(Name = "Price")]
    public int PriceTier { get; set; }

    [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90.")]
    [Display(Name = "Latitude")]
    public double Lat { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180.")]
    [Display(Name = "Longitude")]
    public double Lng { get; set; }

    [Required(ErrorMessage = "Please enter an address.")]
    [StringLength(200, ErrorMessage = "Maximum of 200 characters.")]
    public string Address { get; set; } = "";

    // maikling kwento tungkol sa place, lumalabas sa solo list
    [Required(ErrorMessage = "Please enter a description.")]
    [StringLength(500, ErrorMessage = "Maximum of 500 characters.")]
    public string Description { get; set; } = "";

    [StringLength(300, ErrorMessage = "Maximum of 300 characters.")]
    [Display(Name = "Photo (path or link)")]
    public string? ImageUrl { get; set; }

    // website o facebook page, ito yung binubuksan ng "Webpage" button
    [StringLength(300, ErrorMessage = "Maximum of 300 characters.")]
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
