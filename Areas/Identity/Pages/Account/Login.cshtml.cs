using System.ComponentModel.DataAnnotations;
using IkawBahala.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IkawBahala.Areas.Identity.Pages.Account;

// LOGIN
// pinalitan natin yung built-in na login page para email + password lang
// (walang google/facebook login, kaya wala na rin yung "no external authentication services" na message)
[AllowAnonymous]
public class LoginModel : PageModel
{
    private readonly SignInManager<AppUser> _signIn;

    public LoginModel(SignInManager<AppUser> signIn) => _signIn = signIn;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    // kung saan babalik pagkatapos mag-login (hal. galing sa invite link ng room)
    public string? ReturnUrl { get; set; }

    // FORM FIELDS
    public class InputModel
    {
        [Required(ErrorMessage = "Please enter your email.")]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Please enter your password.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }

    // GET /Identity/Account/Login
    public void OnGet(string? returnUrl = null) => ReturnUrl = returnUrl;

    // POST
    // tama yung email + password? login tapos balik sa returnUrl
    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return Page();

        var result = await _signIn.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            // iisang message lang para di malaman ng iba kung may account ba yung email
            ModelState.AddModelError(string.Empty, "Incorrect email or password.");
            return Page();
        }

        // LocalRedirect para di ma-redirect sa ibang website gamit yung returnUrl
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "~/");
    }
}
