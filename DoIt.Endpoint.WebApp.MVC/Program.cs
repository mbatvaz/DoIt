using DoIt.Domain.AppServices.Category;
using DoIt.Domain.AppServices.ToDo;
using DoIt.Domain.AppServices.User;
using DoIt.Domain.Core.CategoryAgg.AppServices;
using DoIt.Domain.Core.CategoryAgg.Data;
using DoIt.Domain.Core.CategoryAgg.Services;
using DoIt.Domain.Core.ToDoAgg.AppServices;
using DoIt.Domain.Core.ToDoAgg.Data;
using DoIt.Domain.Core.ToDoAgg.Services;
using DoIt.Domain.Core.UserAgg.AppServices;
using DoIt.Domain.Core.UserAgg.Data;
using DoIt.Domain.Core.UserAgg.Services;
using DoIt.Domain.Services.ToDo;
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
builder.Services.AddScoped<ICategoryAppServices, CategoryAppServices>();
builder.Services.AddScoped<IToDoAppServices, ToDoAppServices>();

// Dependency Injection for Services
builder.Services.AddScoped<IUserServices, UserServices>();
builder.Services.AddScoped<IPasswordHasherServices, PasswordHasherServices>();
builder.Services.AddScoped<ICategoryServices, CategoryServices>();
builder.Services.AddScoped<IToDoServices, ToDoServices>();


// Dependency Injection for Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IToDoRepository, ToDoRepository>();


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
