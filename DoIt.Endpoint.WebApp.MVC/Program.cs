using DoIt.Domain.AppServices.User;
using DoIt.Domain.Core.UserAgg.AppServices;
using DoIt.Domain.Core.UserAgg.Data;
using DoIt.Domain.Core.UserAgg.Services;
using DoIt.Domain.Services.User;
using DoIt.Infra.DA.Refos.EF;
using DoIt.Infra.DB.SqlServer.EF;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Database Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

// Dependency Injection for AppServices
builder.Services.AddScoped<IUserAppServices, UserAppServices>();

// Dependency Injection for Services
builder.Services.AddScoped<IUserServices, UserServices>();
builder.Services.AddScoped<IPasswordHasherServices, PasswordHasherServices>();


// Dependency Injection for Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();


// Add services to the container.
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
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Authentication}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();
