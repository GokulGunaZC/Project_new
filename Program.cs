using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Project_new.Data;
using Project_new.Mappings;
using Project_new.Repositories;
using Serilog;
using System.Net.NetworkInformation;
using System.Security.Claims;
using System.Text;
var builder = WebApplication.CreateBuilder(args);


//var logger = new LoggerConfiguration().WriteTo.Console().MinimumLevel.Information().CreateLogger();
//builder.Logging.ClearProviders();
//builder.Logging.AddSerilog(logger);

// Add services to the container.
builder.Services.AddAuthorization();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddHttpContextAccessor();

// like hiding the implementation and giving only the required data(DTOs)
builder.Services.AddScoped<IRegionRepository, SqlRepository>();
builder.Services.AddScoped<IWalkRepository, SQLWalkRepository>();
builder.Services.AddScoped<IDifficultiesRepository, SQLDifficultiesRepository>();
builder.Services.AddScoped<ITokenGeneration, TokenRepository>();

builder.Services.AddScoped<IImageRepository,ImageRepository>();
// converion from DTO to Domain and Domain to DTO automatically
builder.Services.AddAutoMapper(map => { }, typeof(Program).Assembly);


// converion from DTO to Domain and Domain to DTO automatically
builder.Services.AddAutoMapper(cfg => { }, typeof(Program).Assembly);
//builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
//builder.Services.AddSwaggerGen();

// this is for configuring the database with the context of the fields being mentioned....
builder.Services.AddDbContext<ProjectDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Project_Db_Connection"));
});
builder.Services.AddDbContext<ProjectDBContextAuth>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Project_Db_Auth_Connection"));
});


//builder.Services.AddIdentityCore<IdentityUser>()
//    .AddRoles<IdentityRole>()
//    .AddTokenProvider<DataProtectorTokenProvider<IdentityUser>>("Project_new");

builder.Services.AddIdentityCore<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddTokenProvider<DataProtectorTokenProvider<IdentityUser>>("Project_new");

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ProjectDBContextAuth>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault();
            Console.WriteLine("TOKEN RECEIVED: " + token);
            return Task.CompletedTask;
        },
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine("AUTH FAILED: " + context.Exception.Message);
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine("TOKEN VALIDATED");
            return Task.CompletedTask;
        }
    };

    Console.WriteLine("AUDIENCE FROM CONFIG: " + builder.Configuration["Jwt:Audience"]);

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"], 
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});


builder.Services.AddAuthentication();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "openapi");
    });



}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(),"Images")),
    RequestPath = "/Images"
});

app.MapControllers();

app.Run();


//using Microsoft.EntityFrameworkCore;
//using Microsoft.AspNetCore.Identity;
//using Project_new.Data;
//using Project_new.Repositories;
//using Project_new.Mappings;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container
//builder.Services.AddControllers();

//builder.Services.AddOpenApi();
//builder.Services.AddEndpointsApiExplorer();

//// Repositories
//builder.Services.AddScoped<IRegionRepository, SqlRepository>();
//builder.Services.AddScoped<IWalkRepository, SQLWalkRepository>();
//builder.Services.AddScoped<IDifficultiesRepository, SQLDifficultiesRepository>();

//// AutoMapper
//builder.Services.AddAutoMapper(typeof(AutoMapperClass));

//// Main Database
//builder.Services.AddDbContext<ProjectDbContext>(options =>
//{
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("Project_Db_Connection"));
//});

//// Identity Authentication Database
//builder.Services.AddDbContext<ProjectDBContextAuth>(options =>
//{
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("Project_Db_Auth_Connection"));
//});

//// Identity Configuration
//builder.Services.AddIdentity<IdentityUser, IdentityRole>()
//    .AddEntityFrameworkStores<ProjectDBContextAuth>()
//    .AddDefaultTokenProviders();

//// Authorization
//builder.Services.AddAuthorization();

//var app = builder.Build();

//// Swagger
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//    app.UseSwaggerUI(options =>
//    {
//        options.SwaggerEndpoint("/openapi/v1.json", "openapi");
//    });
//}

//app.UseHttpsRedirection();

//// Authentication Middleware
//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();

