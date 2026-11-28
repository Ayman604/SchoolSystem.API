using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using School.API.Extensions;
using School.Domain.Contracts;
using School.Persistence.Data.DataSeed;
using School.Persistence.Data.DbContexts;
using School.Persistence.IdentityData.DbContexts;
using School.Domain.Entities.IdentityModule;
using School.Persistence.Repositories;
using School.Services.Abstraction;
using School.Services.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
#region Register Services 
#region Controllers & API & CORS
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentPolicy",
        builder =>
        {
            builder.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod();
        });
});
#endregion
#region DataBase & DbContexts
builder.Services.AddDbContext<SchoolDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDbContext<SchoolIdentityDbcontext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
})
.AddRoles<IdentityRole>()
.AddSignInManager<SignInManager<ApplicationUser>>()
.AddEntityFrameworkStores<SchoolIdentityDbcontext>()
.AddDefaultTokenProviders();
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is missing.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true, ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true, ValidAudience = builder.Configuration["Jwt:Audience"], ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});
#endregion
#region Data initializer
builder.Services.AddKeyedScoped<IDataInitializer, DataInitializer>("Default");
#endregion
#region Repositories & Unit Of Work 
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
#endregion
#region Application Services 
builder.Services.AddScoped<IGalleryService, GalleryService>();
builder.Services.AddScoped<INewsService, NewsService>();
builder.Services.AddScoped<IOurPrideService, OurPrideService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
#endregion
#endregion
var app = builder.Build();
#region Web Application Register 
await app.MigrateDataBaseAsync();

await app.SeedDataAsync();
#endregion
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseCors("DevelopmentPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
