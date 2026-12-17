using System.ComponentModel.DataAnnotations;

namespace IkawBahala.Models;

// APP SETTING
// maliit na key/value table para sa mga bagay na kailangan tandaan ng app
// hal. "VenuesCsvHash" = fingerprint ng venues.csv nung huling sync
public class AppSetting
{
    [Key, StringLength(100)] public string Key { get; set; } = "";
    [StringLength(200)] public string Value { get; set; } = "";
}
