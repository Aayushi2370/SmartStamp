using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.EntityFrameworkCore;
using SmartStamp.Pages.Data;
using SmartStamp.Services;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddRazorPages();
builder.Services.AddControllers();

builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<NotificationService>();

// Session
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);

    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;

    // Security Review Fixes
    options.Cookie.SecurePolicy =
        CookieSecurePolicy.Always;

    options.Cookie.SameSite =
        SameSiteMode.Strict;
});

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// Global Exception Handler
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
else
{
    app.UseExceptionHandler("/Error");
}

// Security Headers
app.UseCookiePolicy(new CookiePolicyOptions
{
    Secure = CookieSecurePolicy.Always,
    MinimumSameSitePolicy = SameSiteMode.Strict
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session
app.UseSession();

app.UseAuthorization();

// Home Redirect
app.MapGet("/", context =>
{
    context.Response.Redirect("/Index");
    return Task.CompletedTask;
});

// Razor Pages
app.MapRazorPages();

// Save Stamp API
app.MapPost("/save-stamp", async (StampRequest req) =>
{
    try
    {
        if (string.IsNullOrEmpty(req.Image))
            return Results.BadRequest("No image");

        var base64 = req.Image.Split(',')[1];
        var bytes = Convert.FromBase64String(base64);

        var folder = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "stamps"
        );

        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        var fileName = Guid.NewGuid().ToString() + ".png";

        var path = Path.Combine(folder, fileName);

        await File.WriteAllBytesAsync(path, bytes);

        return Results.Ok(new
        {
            path = "/stamps/" + fileName
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

// Controllers
app.MapControllers();

app.Run();

public record StampRequest(string Image, string Type);