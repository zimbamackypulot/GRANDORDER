using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.HttpOverrides;
using Web.Data;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

// Vercel tells the container which port to listen on.
string port = Environment.GetEnvironmentVariable("PORT") ?? "80";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddRazorPages(options =>
{
    foreach (string page in new[] { "/Book", "/Seats", "/Ticket", "/MyBookings", "/Profile", "/BoardingPass" })
        options.Conventions.AuthorizePage(page);
    options.Conventions.AuthorizeFolder("/Admin", "admin");
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = options.AccessDeniedPath = "/Login";
        options.Cookie.Name = "grandorder";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // Secure on https
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
        options.Events.OnValidatePrincipal = Security.Validate;
    });
builder.Services.AddAuthorizationBuilder().AddPolicy("admin", policy => policy.RequireRole("ADMIN"));

// The container's disk is thrown away, so the cookie keys live in the database.
builder.Services.AddDataProtection().SetApplicationName("grandorder");
builder.Services.Configure<KeyManagementOptions>(options => options.XmlRepository = new DbKeys());

// Slow down password and code guessing.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    {
        string path = context.Request.Path.Value?.TrimEnd('/').ToLowerInvariant() ?? "";
        bool sensitive = HttpMethods.IsPost(context.Request.Method) &&
                         (path is "/login" or "/register" or "/verify" or "/forgot" or "/reset" or "/assistant" or "/profile" or "/seats");
        if (!sensitive) return RateLimitPartition.GetNoLimiter("open");
        string ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(ip,
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 15, Window = TimeSpan.FromMinutes(1) });
    });
});

var app = builder.Build();

var forwarded = new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto };
forwarded.KnownNetworks.Clear();
forwarded.KnownProxies.Clear();
app.UseForwardedHeaders(forwarded);

app.UseExceptionHandler("/Error");
app.Use(Security.Headers);
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
