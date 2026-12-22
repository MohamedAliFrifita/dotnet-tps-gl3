using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using AspCoreFirstApp.Repositories;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection2")));

builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoDb"));

builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddSingleton<IReviewRepository, ReviewRepository>();


builder.Services.AddRepository<Genre, ApplicationDbContext>();
builder.Services.AddRepository<Customer, RentalDbContext>();
builder.Services.AddRepository<MembershipType, RentalDbContext>();
builder.Services.AddRepository<Rental, RentalDbContext>();

builder.Services.AddScoped(typeof(IUnitOfWork<>), typeof(UnitOfWork<>));

builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<ICustomerLinkService, CustomerLinkService>();

builder.Services.AddDbContext<AppIdentityDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection")));

builder.Services.AddDefaultIdentity<ApplicationUser>(o => o.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>();

builder.Services.Configure<IdentityOptions>(o =>
{
    o.Password.RequiredLength = 8;
    o.Password.RequireDigit = true;
    o.Password.RequireUppercase = true;
    o.Password.RequireLowercase = true;
    o.Password.RequireNonAlphanumeric = false;
});
builder.Services.AddRazorPages();

var app = builder.Build();

if (app.Environment.IsDevelopment())   // applique les migrations au démarrage
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>().Database.Migrate();
    scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.Migrate();
    scope.ServiceProvider.GetRequiredService<RentalDbContext>().Database.Migrate();
}
await IdentitySeeder.SeedAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();
