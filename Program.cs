using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ContactoFotografia.Data;
using ContactoFotografia.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

// Seed minimal data on startup if empty
using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
	if (!db.Categories.Any())
	{
		db.Categories.AddRange(
			new Models.Category { Name = "Sub-12" },
			new Models.Category { Name = "Sub-14" },
			new Models.Category { Name = "Primera" }
		);
	}
	if (!db.Teams.Any())
	{
		db.Teams.AddRange(
			new Models.Team { Name = "Contacto FC" },
			new Models.Team { Name = "Turquesa United" }
		);
	}
	if (!db.Photos.Any())
	{
		var cat = db.Categories.First();
		var team = db.Teams.First();
		db.Photos.AddRange(
			new Models.Photo { FilePath = "/images/sample1.jpg", TakenAt = DateTime.UtcNow.AddDays(-2), Caption = "Gol de cabeza", CategoryId = cat.Id, TeamId = team.Id, Price = 5 },
			new Models.Photo { FilePath = "/images/sample2.jpg", TakenAt = DateTime.UtcNow.AddDays(-1), Caption = "Atajada espectacular", CategoryId = cat.Id, TeamId = team.Id, Price = 5 }
		);
	}
	db.SaveChanges();
}

app.Run();
