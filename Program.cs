using Microsoft.EntityFrameworkCore;
using Rusu_Tudor_Lab2.Data; // Acest namespace a fost creat de scaffolding

var builder = WebApplication.CreateBuilder(args);

// Adaugă această linie pentru a configura baza de date
builder.Services.AddDbContext<Rusu_Tudor_Lab2Context>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Rusu_Tudor_Lab2Context")));

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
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

app.Run();