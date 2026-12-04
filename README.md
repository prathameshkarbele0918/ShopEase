# ShopEase — Blazor e-commerce learning starter

## Run locally
Requires .NET 8 SDK. In the project directory run `dotnet dev-certs https --trust` (if your Linux distribution does not support trust, follow the browser/OS certificate trust instructions for local development), `dotnet restore`, `dotnet build`, `dotnet run`. Open https://localhost:7048. SQLite database is created automatically. Use fictional credentials only.

## Architecture
Interactive Server Razor components run C# on the server and communicate UI updates through Blazor's SignalR circuit. A singleton read-only catalog supplies sample products; a scoped CartState handles quantities and totals using the server catalog. Browser localStorage stores product IDs and quantities only; it is not trusted for pricing or authentication. Static SSR account forms use ASP.NET Core cookie authentication and EF Core SQLite. Checkout is authorized and is a simulation, not a payment or order system.

## Security and limits
Server-side DataAnnotations, EF Core parameterized operations, unique email index, ASP.NET Core PasswordHasher (salted PBKDF2), HttpOnly Secure SameSite=Lax cookie, HTTPS, form antiforgery, generic login errors and Razor output encoding. No payment data is collected. This is not production-ready: add rate limiting/lockout, email verification, account recovery, production secret/key management, security tests and durable order storage. Browser cart is shared by users of that browser profile and should not contain personal information. Local storage may be unavailable; cart then works only in memory. Review current package servicing versions before deployment.

## Test checklist (perform yourself)
- Build and launch over HTTPS; browse, search and filter products.
- Add, remove and change quantities; verify totals and refresh/browser restart persistence.
- Register with fictional credentials, reject invalid email and short password, test duplicate registration and invalid login.
- Verify checkout requires authentication, invalid checkout fields show errors, demo checkout clears cart.
- Verify logout, keyboard navigation and responsive layouts at mobile/tablet/desktop widths.
- Use browser dev tools to inspect network and render behavior. No benchmark results are supplied.

## Copilot activity and reflection
Starter generated with ChatGPT; do not describe it as Copilot-generated. In VS Code use Copilot to review CartState, form validation, authentication, and CSS. Record actual suggestions, changes, and test outcomes. Explain three features, challenges and fixes, server/client communication, security, state persistence and any measured performance improvements in your own reflection.

## GitHub
Create a public repository only after checking no credentials or database files are included. This server-side application cannot run on GitHub Pages; use local execution for review or a .NET-compatible host if required. The visible assignment asks for reflection, not a hosted URL.
# ShopEase
