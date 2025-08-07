Retrieve Microsoft Entra ID (Azure AD) user information in the current Razor Page for an authenticated user using the following requirements:

1. Access the authenticated user's claims from the current HTTP context
2. Extract essential user properties including:
   - User Principal Name (UPN)
   - Display Name
   - Object ID
   - Email address
   - Tenant ID
3. Store the retrieved user information in page-level properties for use in the Razor view
4. Implement proper null checking and error handling
5. Follow Microsoft identity platform best practices
6. Use Microsoft.Identity.Web namespace and related components
7. Handle the scenario when the user is not authenticated
8. Implement this in the OnGet/OnGetAsync method of the PageModel

Reference the official Microsoft Identity Platform documentation:
https://learn.microsoft.com/en-us/azure/active-directory/develop/microsoft-identity-web