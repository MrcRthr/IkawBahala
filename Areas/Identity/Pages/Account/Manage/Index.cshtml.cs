using System.ComponentModel.DataAnnotations;
using IkawBahala.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IkawBahala.Areas.Identity.Pages.Account.Manage;

// PROFILE
// pinalitan natin yung built-in na profile page para mapalitan yung display name
// yung ibang manage pages (email, password) yung default pa rin ng identity
public class IndexModel : PageModel
{
    private readonly UserManager<AppUser> _users;
    private readonly SignInManager<AppUser> _signIn;

    public IndexModel(UserManager<AppUser> users, SignInManager<AppUser> signIn)
    {
        _users = users;
        _signIn = signIn;
    }

    // yung email, pang-display lang (sa ibang page pinapalitan)
    public string Email { get; set; } = "";

    // lumalabas sa taas ng form pag na-save na
    [TempData]
    public string? StatusMessage { get; set; }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Lagay mo yung pangalan mo.")]
        [StringLength(50, ErrorMessage = "Hanggang 50 characters lang.")]
        [Display(Name = "Display name")]
        public string DisplayName { get; set; } = "";
    }

    // GET /Identity/Account/Manage
    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return NotFound();

        Email = user.Email ?? "";
        Input.DisplayName = user.DisplayName;
        return Page();
    }

    // POST, i-save yung bagong display name
    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return NotFound();

        if (!ModelState.IsValid)
        {
            Email = user.Email ?? "";
            return Page();
        }

        user.DisplayName = Input.DisplayName.Trim();
        await _users.UpdateAsync(user);
        await _signIn.RefreshSignInAsync(user);

        StatusMessage = "Na-save na yung pangalan mo.";
        return RedirectToPage();
    }
}
