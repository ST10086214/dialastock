using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace dialastock.Pages;

public class FaqModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;

    public FaqModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {

    }
}
