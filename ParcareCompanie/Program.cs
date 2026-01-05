using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ParcareCompanie.Data;
using ParcareCompanie.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    // Doar Admin poate accesa aceste pagini
    options.Conventions.AuthorizeFolder("/Utilizatori", "AdminPolicy");
    options.Conventions.AuthorizeFolder("/TipVehicule", "AdminPolicy");

    // Trebuie să fii logat pentru Rezervări
    options.Conventions.AuthorizeFolder("/Rezervari");
});

// DbContext pentru entități (TipVehicul, LocParcare, Rezervare)
builder.Services.AddDbContext<ParcareContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ParcareContext")
        ?? throw new InvalidOperationException("Connection string 'ParcareContext' not found.")));

// DbContext pentru Identity (Utilizator)
builder.Services.AddDbContext<ParcareIdentityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ParcareContext")
        ?? throw new InvalidOperationException("Connection string 'ParcareContext' not found.")));

// Configurare Identity cu Roluri
builder.Services.AddDefaultIdentity<Utilizator>(options =>
    options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ParcareIdentityContext>();

// Politica AdminPolicy
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();