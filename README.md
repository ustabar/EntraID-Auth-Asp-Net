# ASP.NET Core Razor Pages Sample App with Microsoft Entra ID Authentication

This sample demonstrates a secure frontend using ASP.NET Core Razor Pages and Microsoft Entra ID (Azure AD) authentication.

## Configuration
- Tenant ID: 16b3c013-d300-468d-ac64-7eda0820b6d3
- Client ID: 12d6236f-c1b6-4525-93d2-def664fd5ca7
- API URI: api://7b29e5c5-84d9-4f6d-8fbe-555df8683eb5

## Features
- Secure login/logout via Entra ID
- Session management
- Protected routes/pages
- Token acquisition for API calls
- Security best practices

## How to Run
1. Ensure .NET SDK is installed.
2. Update `appsettings.json` with your Entra ID values if needed.
3. Run the app:
   ```pwsh
   dotnet run
   ```
4. Access the app in your browser.

## References
- [Microsoft Identity Platform Documentation](https://learn.microsoft.com/en-us/azure/active-directory/develop/)
- [ASP.NET Core Authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
