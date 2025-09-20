using Microsoft.EntityFrameworkCore;
using PF_LAB3_BSIT31A2_Ronan_Justine_Ga.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var greedConnectionString = builder.Configuration.GetConnectionString("GreedConnection") ?? throw new InvalidOperationException("Connection string 'GreedConnection' not found.");
builder.Services.AddDbContext<GreedDbContext>(options =>
    options.UseSqlServer(greedConnectionString));

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
