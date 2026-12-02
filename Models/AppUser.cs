using Microsoft.AspNetCore.Identity;

namespace IkawBahala.Models;

// USER
// yung built-in na login user, may dagdag lang na display name
// para "Marc" yung lalabas sa lobby imbes na email
public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = "";
}
