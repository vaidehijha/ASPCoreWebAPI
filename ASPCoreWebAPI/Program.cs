using ASPCoreWebAPI.Models;
using ASPCoreWebAPI.Repositories;
using ASPCoreWebAPI.Middleware;
using ASPCoreWebAPI.Filters;
using AspNetCoreRateLimit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Diagnostics;
using System.Text;



Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Serilog as primary logger (replaces default logging)
    builder.Host.UseSerilog((context, configuration) =>
        configuration.ReadFrom.Configuration(context.Configuration)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", "SchoolManagementAPI"));

    // DBContext (unchanged)
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    // CORS (unchanged)
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod());
    });

    // 🔥 UPDATED: Controllers + GLOBAL ACTION FILTER!
    builder.Services.AddControllers(options =>
    {
        options.Filters.Add<ApiLogActionFilter>();  // SAB controllers pe lagega!
    });

    // 🔥 NEW: API Key Configuration
    builder.Services.Configure<ASPCoreWebAPI.Middleware.ApiKeyOptions>(
        builder.Configuration.GetSection("ApiKey"));

    // 🔥 NEW: DDOS PROTECTION (Memory Cache - No Database!)
    builder.Services.AddMemoryCache();
    builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
    builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
    builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
    builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
    builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();

    // Repositories (unchanged)
    builder.Services.AddScoped<IStudentRepository, StudentRepository>();
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

    // JWT Authentication (unchanged)
    var jwtSection = builder.Configuration.GetSection("Jwt");
    var jwtKey = jwtSection["Key"];

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSection["Issuer"],
                ValidAudience = jwtSection["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey))
            };
        });

    // 🔥 UPDATED: Swagger + JWT + API KEY + Rate Limit!
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "School API",
            Version = "v1"
        });

        // JWT Bearer
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "JWT Authorization header using the Bearer scheme."
        });

        // API Key Header
        c.AddSecurityDefinition("XApiKey", new OpenApiSecurityScheme
        {
            Name = "X-API-Key",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Description = "API Key needed. Value: SchoolAPI-SecretKey-2025-V1"
        });

        // 🔥 NEW: Rate Limit Info
        c.AddSecurityDefinition("RateLimit", new OpenApiSecurityScheme
        {
            Name = "RateLimit",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Description = "Rate Limited: 100/min general, 5/5min login"
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            },
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "XApiKey"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    var app = builder.Build();

    // 🔥 ULTIMATE SECURITY ORDER!
    app.UseIpRateLimiting();                        // 1️⃣ DDOS BLOCK (FIRST!)
    app.UseMiddleware<ExceptionMiddleware>();       // 2️⃣ Global Errors
    app.UseMiddleware<ApiKeyAuthMiddleware>();      // 3️⃣ API Key Check
    app.UseMiddleware<AccessLogMiddleware>();       // 4️⃣ Request Logs
    app.UseSerilogRequestLogging(opts =>            // 5️⃣ Serilog
    {
        opts.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("UserId", httpContext.User?.Identity?.Name ?? "Anonymous");
            diagnosticContext.Set("UserRoles", httpContext.User?.FindAll("role")?.Select(r => r.Value) ?? Array.Empty<string>());
            diagnosticContext.Set("ClientIP", httpContext.Connection.RemoteIpAddress?.ToString() ?? "-");
            diagnosticContext.Set("ApiKeyValid", httpContext.Items.ContainsKey("ApiKeyValid") ? "Yes" : "No");
        };
    });

    // Middleware pipeline
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "School API v1");
        });
    }

    app.UseHttpsRedirection();
    app.UseRouting();
    app.UseCors("AllowAll");
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
