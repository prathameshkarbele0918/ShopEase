using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ShopEase.Components;
using ShopEase.Data;
using ShopEase.Services;
using ShopEase.Models;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o => { o.LoginPath = "/login"; o.Cookie.HttpOnly = true; o.Cookie.SameSite = SameSiteMode.Lax; o.Cookie.SecurePolicy = CookieSecurePolicy.Always; o.ExpireTimeSpan = TimeSpan.FromMinutes(30); o.SlidingExpiration = true; });
builder.Services.AddAuthorization();
builder.Services.AddAntiforgery();
builder.Services.AddDbContextFactory<ShopDb>(o => o.UseSqlite("Data Source=shop.db"));
builder.Services.AddScoped<IPasswordHasher<Customer>, PasswordHasher<Customer>>();
builder.Services.AddSingleton<Catalog>();
builder.Services.AddScoped<CartState>();
var app = builder.Build();
using (var scope = app.Services.CreateScope()) { var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ShopDb>>(); using var db = factory.CreateDbContext(); db.Database.EnsureCreated(); }
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/error"); app.UseHsts(); }
app.UseHttpsRedirection(); app.UseStaticFiles(); app.UseAuthentication(); app.UseAuthorization(); app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
