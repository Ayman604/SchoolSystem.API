using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using School.API.CustomMiddlewares;
using School.API.Extensions;
using School.Domain.Contracts;
using School.Domain.Entities.IdentityModule;
using School.Persistence.Data.DataSeed;
using School.Persistence.Data.DbContexts;
using School.Persistence.IdentityData.DataSeed;
using School.Persistence.Repositories;
using School.Presentation.Controllers;
using School.Services.Abstraction;
using School.Services.Services;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
#region Register Services 
#region Controllers & API & CORS
builder.Services.AddControllers()
                .AddApplicationPart(typeof(ApiBaseController).Assembly);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ECommerce.API", Version = "v1" });

    c.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Description =
                "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
        }
    );

    c.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer",
                    },
                },
                new string[] { }
            },
        }
    );
});
var clientUrl = builder.Configuration["URLs:ClientURL"]!;
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentPolicy",
        policy =>
        {
            policy
                .WithOrigins(clientUrl)
                .AllowCredentials()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});
#endregion
#region DataBase & DbContexts
builder.Services.AddDbContext<SchoolDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//builder.Services.AddDbContext<SchoolIdentityDbcontext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection")));
#endregion
#region Data initializer
builder.Services.AddKeyedScoped<IDataInitializer, DataInitializer>("Default");
builder.Services.AddKeyedScoped<IDataInitializer, IdentityDataInitializer>("Identity");
#endregion
#region Identity & Authentication
//Register User Repo
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{

    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddRoles<IdentityRole>()
.AddSignInManager<SignInManager<ApplicationUser>>() // come to see if neeeded
.AddEntityFrameworkStores<SchoolDbContext>()
.AddDefaultTokenProviders();
var jwtKey = builder.Configuration["JWTOptions:SecretKey"]
    ?? throw new InvalidOperationException("Jwt:Key is missing.");
var jwtIssuer = builder.Configuration["JWTOptions:Issuer"]
    ?? throw new InvalidOperationException("Jwt:Issuer is missing.");
var jwtAudience = builder.Configuration["JWTOptions:Audience"]
    ?? throw new InvalidOperationException("Jwt:Audience is missing.");
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = false;
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            context.Token = context.Request.Cookies["access_token"];

            return Task.CompletedTask;
        }
    };
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero

    };
});

#endregion
#region Repositories & Unit Of Work 
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
#endregion
#region Application Services 
builder.Services.AddScoped<IGalleryService, GalleryService>();
builder.Services.AddScoped<INewsService, NewsService>();
builder.Services.AddScoped<IOurPrideService, OurPrideService>();
builder.Services.AddScoped<IOurTeamService, OurTeamService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddHttpClient<IImageKitService, ImageKitService>();


builder.Services.AddScoped<IMediaService, MediaService>();
#endregion
#region Rate Limiter 
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddFixedWindowLimiter("FixedPolicy", limiter =>
    {
        limiter.PermitLimit = 10;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
        limiter.AutoReplenishment = true;
    });
});
#endregion
#endregion
var app = builder.Build();
#region Web Application Register 
await app.MigrateDataBaseAsync();

await app.SeedDataAsync();
await app.SeedIdentityDataAsync();
#endregion
#region Pipeline 
app.UseMiddleware<ExceptionHandlerMiddleware>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DisplayRequestDuration();
        options.EnableFilter();
        options.DocExpansion(DocExpansion.None);
    });
}
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseCors("DevelopmentPolicy");
app.UseMiddleware<OriginValidationMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
#endregion
app.Run();
