using Microsoft.AspNetCore.Identity;

namespace IkawBahala.Models;

// USER
// the built-in login user, plus a display name so the lobby shows "Marc" instead of an email
public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = "";
}
