using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TheatreAds.Api.Data;
using TheatreAds.Api.Middleware;
using TheatreAds.Api.Services;

var builder = WebApplication.CreateBuilder(args);

var appDataDir = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(appDataDir);
AppDomain.CurrentDomain.SetData("DataDirectory", appDataDir);

// Persist Data Protection keys for encrypted SMTP credentials across IIS recycles
var keysFolder = Path.Combine(appDataDir, "DataProtectionKeys");
Directory.CreateDirectory(keysFolder);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysFolder))
    .SetApplicationName("TheatreAds.Api");

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var connStr = builder.Configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
var dbProvider = builder.Configuration["DatabaseProvider"] ?? string.Empty;
var usePostgres = dbProvider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase)
    || dbProvider.Equals("Postgres", StringComparison.OrdinalIgnoreCase)
    || connStr.Contains("Host=", StringComparison.OrdinalIgnoreCase)
    || connStr.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
    || connStr.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase);

if (usePostgres)
{
    builder.Services.AddDbContext<AppDbContext, PostgresDbContext>(options =>
        options.UseNpgsql(connStr));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(connStr));
}

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<ExcelService>();
builder.Services.AddScoped<PdfReportService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<ActivityLogService>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? "TheatreAds_SuperSecret_Dev_Key_Change_In_Prod_2026!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "TheatreAds.Api";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "TheatreAds.Client";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:5173", "http://127.0.0.1:5173" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Theatre Advertising Booking API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

var forwardedOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedOptions.KnownNetworks.Clear();
forwardedOptions.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedOptions);

app.UseMiddleware<GlobalExceptionMiddleware>();

// Ensure uploads directory exists
var webRoot = app.Environment.WebRootPath ?? Path.Combine(app.Environment.ContentRootPath, "wwwroot");
Directory.CreateDirectory(Path.Combine(webRoot, "uploads", "theatres"));
Directory.CreateDirectory(Path.Combine(webRoot, "uploads", "quotations"));
Directory.CreateDirectory(Path.Combine(webRoot, "uploads", "posters"));
Directory.CreateDirectory(Path.Combine(webRoot, "uploads", "formats"));

for (var attempt = 1; ; attempt++)
{
    try
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await DbInitializer.SeedAsync(db, appDataDir);
        break;
    }
    catch when (attempt < 5)
    {
        await Task.Delay(TimeSpan.FromSeconds(4));
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        if (ctx.File.Name.Equals("index.html", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
        }
    }
});
app.UseCors("FrontendPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", utc = DateTime.UtcNow }));
app.MapControllers();
app.MapFallbackToFile("index.html", new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
    }
});

app.Run();
