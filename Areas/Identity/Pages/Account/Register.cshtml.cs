using System.ComponentModel.DataAnnotations;
using IkawBahala.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IkawBahala.Areas.Identity.Pages.Account;

// REGISTER
// pinalitan natin yung built-in na register page para may display name
// pag nandito 'tong file, ito na yung gagamitin imbes na yung default ng identity
[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly UserManager<AppUser> _users;
    private readonly SignInManager<AppUser> _signIn;

    public RegisterModel(UserManager<AppUser> users, SignInManager<AppUser> signIn)
    {
        _users = users;
        _signIn = signIn;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    // kung saan babalik pagkatapos mag-register (hal. galing sa invite link ng room)
    public string? ReturnUrl { get; set; }

    // FORM FIELDS
    public class InputModel
    {
        [Required(ErrorMessage = "Lagay mo yung pangalan mo.")]
        [StringLength(50, ErrorMessage = "Hanggang 50 characters lang.")]
        [Display(Name = "Display name")]
        public string DisplayName { get; set; } = "";

        [Required, EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Required]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "At least 6 characters yung password.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = "";

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare(nameof(Password), ErrorMessage = "Hindi pareho yung password.")]
        public string ConfirmPassword { get; set; } = "";
    }

    // GET /Identity/Account/Register
    public void OnGet(string? returnUrl = null) => ReturnUrl = returnUrl;

    // POST
    // gawin yung account, i-login agad (walang email confirmation), tapos balik sa returnUrl
    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return Page();

        var user = new AppUser
        {
            UserName = Input.Email,
            Email = Input.Email,
            DisplayName = Input.DisplayName.Trim()
        };

        var result = await _users.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            // hal. gamit na yung email, o kulang sa password rules
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }

        await _signIn.SignInAsync(user, isPersistent: false);

        // LocalRedirect para di ma-redirect sa ibang website gamit yung returnUrl
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "~/");
    }
}
