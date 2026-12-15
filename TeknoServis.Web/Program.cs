
    using Microsoft.EntityFrameworkCore;
    using TeknoServis.Infrastructure.Data;
    using TeknoServis.Infrastructure.Services;
    using TeknoServis.Application.Interfaces;
    using Microsoft.AspNetCore.Identity;
    using TeknoServis.Domain.Entities;

    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddControllersWithViews();

builder.Services.AddAuthorization();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<TeknoServisDbContext>()
    .AddDefaultTokenProviders();

    builder.Services.AddDbContext<TeknoServisDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")));


    builder.Services.AddScoped<ICustomerService, CustomerService>();

    builder.Services.AddScoped<IDeviceService, DeviceService>();

    builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();

    builder.Services.AddScoped<IDashboardService, DashboardService>();

    var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    string adminEmail = "admin@teknoservis.com";
    string adminPassword = "Admin123";

    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    if (!await roleManager.RoleExistsAsync("Customer"))
    {
        await roleManager.CreateAsync(new IdentityRole("Customer"));
    }

    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        var user = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Admin",
            LastName = "TeknoServis",
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, adminPassword);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "Admin");
        }
    }
    else if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
    {
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}


app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();