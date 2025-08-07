
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Identity.Web;
using System.Security.Claims;

namespace SampleApp.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;

    // Page-level properties for user info
    public string? UserPrincipalName { get; private set; }
    public string? DisplayName { get; private set; }
    public string? ObjectId { get; private set; }
    public string? Email { get; private set; }
    public string? TenantId { get; private set; }

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
        if (User?.Identity?.IsAuthenticated == true)
        {
            var claimsPrincipal = User;

            // Use Microsoft.Identity.Web extension methods for best practices
            UserPrincipalName = claimsPrincipal.GetLoginHint();
            DisplayName = claimsPrincipal.GetDisplayName();
            ObjectId = claimsPrincipal.GetObjectId();
            Email = claimsPrincipal.FindFirstValue(ClaimTypes.Email);
            // Use the correct claim type for TenantId
            TenantId = claimsPrincipal.FindFirstValue("http://schemas.microsoft.com/identity/claims/tenantid");

            // Null checking and fallback
            if (string.IsNullOrEmpty(UserPrincipalName))
                UserPrincipalName = claimsPrincipal.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrEmpty(DisplayName))
                DisplayName = claimsPrincipal.Identity?.Name;
        }
        else
        {
            // Handle unauthenticated scenario
            UserPrincipalName = DisplayName = ObjectId = Email = TenantId = null;
        }
    }
}
