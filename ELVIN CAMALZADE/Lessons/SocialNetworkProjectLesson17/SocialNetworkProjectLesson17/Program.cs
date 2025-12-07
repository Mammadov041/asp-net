using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SocialNetworkProjectLesson17.Data;
using SocialNetworkProjectLesson17.Entities;
using SocialNetworkProjectLesson17.Hubs;
using SocialNetworkProjectLesson17.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// adding db context with options : 
var conn = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<SocialNetworkDBContext>(opt =>
{
    opt.UseSqlServer(conn);
});

// adding identity : 
builder.Services.AddIdentity<CustomIdentityUser, CustomIdentityRole>()
    .AddEntityFrameworkStores<SocialNetworkDBContext>()
        .AddDefaultTokenProviders();

// adding signalR :
builder.Services.AddSignalR();

builder.Services.AddScoped<IImageService,ImageService>();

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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<ChatHub>("/chathub");

app.Run();
