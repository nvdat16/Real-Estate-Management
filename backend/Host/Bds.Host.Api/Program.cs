using System.Text;
using Hangfire;
using Bds.BuildingBlocks.Infrastructure.Extensions;
using Bds.BuildingBlocks.Application.Extensions;
using Bds.BuildingBlocks.Application.Security;
using Bds.Host.Api.Errors;
using Bds.Presentation.Identity.Extensions;
using Bds.Presentation.RealEstate.Extensions;
using Bds.Presentation.Storage.Extensions;
using Bds.Host.Api.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer) && !string.IsNullOrWhiteSpace(o.Audience), "Jwt:Issuer and Jwt:Audience are required.")
    .Validate(o => o.SecretKey.Length >= 32, "Jwt:SecretKey must be at least 32 characters.")
    .ValidateOnStart();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
    {
        var jwt = jwtOptions.Value;
        bearer.MapInboundClaims = false;
        bearer.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Path.StartsWithSegments("/hangfire"))
                    context.Token = context.Request.Cookies["Bds.Hangfire"];
                return Task.CompletedTask;
            },
        };
        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
            NameClaimType = CustomClaimTypes.Name,
            RoleClaimType = CustomClaimTypes.Role,
            ClockSkew = TimeSpan.FromSeconds(30),
        };
    });
builder.Services.AddAuthorization(options => options.FallbackPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build());
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddBuildingBlocksApplication();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddRealEstateModule(builder.Configuration);
builder.Services.AddStorageModule();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.UseAuthentication();
app.UseAuthorization();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [new HangfireDashboardAuthorizationFilter()],
    DisplayStorageConnectionString = false,
});

app.MapPost("/api/v1/jobs/dashboard-session", (HttpContext context) =>
{
    var authorization = context.Request.Headers.Authorization.ToString();
    if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        return Results.Unauthorized();
    context.Response.Cookies.Append("Bds.Hangfire", authorization[7..], new CookieOptions
    {
        HttpOnly = true,
        Secure = context.Request.IsHttps,
        SameSite = SameSiteMode.Strict,
        Path = "/hangfire",
        MaxAge = TimeSpan.FromMinutes(15),
    });
    return Results.NoContent();
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

app.MapDelete("/api/v1/jobs/dashboard-session", (HttpContext context) =>
{
    context.Response.Cookies.Delete("Bds.Hangfire", new CookieOptions { Path = "/hangfire" });
    return Results.NoContent();
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

app.Services.ScheduleRealEstateJobs();

app.Run();

public partial class Program;
