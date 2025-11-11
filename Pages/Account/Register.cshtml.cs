using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace dialastock.Pages.Account
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public string FirstName { get; set; } = string.Empty;

        [BindProperty]
        public string LastName { get; set; } = string.Empty;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Phone { get; set; } = string.Empty;

        [BindProperty]
        public string Company { get; set; } = string.Empty;

        [BindProperty]
        public string UserType { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        [BindProperty]
        public bool Terms { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // For demo purposes - always redirect to Login
            // In a real app, you would create the user account here
            return RedirectToPage("/Account/Login");
        }
    }
}