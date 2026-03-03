using MainWebApp;
using MainWebApp.Auth;
using MainWebApp.Components;
using MainWebApp.Database;
using MainWebApp.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Shared;
using System.Text;
using WebUI.Client;

var builder = WebApplication.CreateBuilder(args);

var _config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

builder.Services.AddRazorComponents()
        .AddInteractiveServerComponents()
        .AddInteractiveWebAssemblyComponents(); //without this line you can't use razor components in the client project, app will crash

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

//security
builder.Services.AddScoped<IdentityRedirectManager>();


builder.Host.UseSerilog();
builder.Services.AddMemoryCache();

builder.Services.AddDbContext<ApplicationDbContext>
                (option =>
                option.UseSqlServer(_config.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IRepository, TodoRepository>();
builder.Services.AddScoped<TodoState>(); builder.Services.AddScoped<TodoState>();//add this to the program.cs of the webui client project
//auth

builder.Services.Configure<JwtSettings>(_config.GetSection("JwtSettings"));

var jwtSettings = new JwtSettings();
_config.GetSection(nameof(JwtSettings)).Bind(jwtSettings);


var googleAuthSettings = new GoogleAuthSettings();
_config.GetSection(nameof(GoogleAuthSettings)).Bind(googleAuthSettings);


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(o =>
{
    o.RequireHttpsMetadata = false; //set to true in production
    o.SaveToken = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.SigninKey)
        )
    };

});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITokenProvider, TokenProvider>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserContext, UserContext>();

//identity
builder.Services.AddIdentity<User, IdentityRole>(
    options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
        options.Lockout.MaxFailedAccessAttempts = 3;
        options.Lockout.AllowedForNewUsers = true;
    }).AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddCors(o => o.AddPolicy(Constants.CorsPolicy, builder =>
{
    builder.WithOrigins("*").AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
}));
builder.Services.AddHttpClient();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


var app = builder.Build();

await MigrationManager.ApplyMigrationsAsync(app.Services);
await Seeder.SeedAsync(app.Services);

app.UseCors(Constants.CorsPolicy);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseWebAssemblyDebugging();
}

app.UseStaticFiles();
app.UseAntiforgery();

//connect the client and server projects
//install Microsoft.AspNetCore.Components.WebAssembly.Server
//add the project reference to the client project in the server project
//add tthe project reference to the components library project in the server project


app.MapRazorComponents<App>()
        .AddInteractiveServerRenderMode()
        .AddInteractiveWebAssemblyRenderMode()
        .AddAdditionalAssemblies(
            typeof(WebUI.Client._Imports).Assembly,
            typeof(ComponentsLibrary._Imports).Assembly
        );

app.Run();
