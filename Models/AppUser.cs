using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace IkawBahala.Models;

// USER
// yung built-in na login user, may dagdag lang na display name
// para "Marc" yung lalabas sa lobby imbes na email
public class AppUser : IdentityUser
{
    // nilalagay sa register page, max 50 para kasya sa lobby tsaka navbar
    [StringLength(50)] public string DisplayName { get; set; } = "";
}
