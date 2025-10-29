using Application.Services;
using Data;
using Data.Repositories;
using Domain.Interfaces;
using Domain.Models.Dbos;
using Domain.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine($"Args: {JsonConvert.SerializeObject(args, Formatting.Indented)}");

ConfigureAuth(builder);
ConfigureData(builder);

// Add services to the container.
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

builder.Services.AddScoped<IGroupRepository, GroupRepository>();
builder.Services.AddScoped<IActivityRepository, ActivityRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IDueService, DueService>();

AddDataRepositories();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>().AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Dashboard");
    options.Conventions.AuthorizeFolder("/Groups");
});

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

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();

void ConfigureAuth(WebApplicationBuilder builder)
{
    builder.Services.AddAuthentication();
    builder.Services.AddAuthorization();

    builder.Services.Configure<IdentityOptions>(options =>
    {
        // Default Password settings.
        options.SignIn.RequireConfirmedAccount = false;
        options.SignIn.RequireConfirmedEmail = false;
        options.SignIn.RequireConfirmedPhoneNumber = false;

        options.User.RequireUniqueEmail = true;

        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequiredLength = 6;
        options.Password.RequiredUniqueChars = 1;
    });
}

void ConfigureData(WebApplicationBuilder builder)
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    Console.WriteLine(connectionString);
    builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
    
    // builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase("AppDatabase"));
}

void AddDataRepositories()
{
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

    builder.Services.AddScoped<IDataRepository<ApplicationUser>, DataRepository<ApplicationUser>>();
    builder.Services.AddScoped<IDataRepository<Activity>, DataRepository<Activity>>();
    builder.Services.AddScoped<IDataRepository<Group>, DataRepository<Group>>();
    builder.Services.AddScoped<IDataRepository<Member>, DataRepository<Member>>();
    builder.Services.AddScoped<IDataRepository<Due>, DataRepository<Due>>();
    builder.Services.AddScoped<IDataRepository<Transaction>, DataRepository<Transaction>>();
    builder.Services.AddScoped<IDataRepository<DueTransaction>, DataRepository<DueTransaction>>();
}