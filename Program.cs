using System.Text;
using BookmasterServer.API.Persistence;
using BookmasterServer.Data;
using BookmasterServer.Models.Interfaces;
using BookmasterServer.Repository;
using BookmasterServer.Service;
using BookmasterServer.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using IBookRepository = BookmasterServer.Repository.IBookRepository;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers();
builder.Services.AddControllersWithViews()
    .AddNewtonsoftJson(options =>
    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore
);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Bookmaster API", Version = "alpha" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement {
   {
     new OpenApiSecurityScheme
     {
       Reference = new OpenApiReference
       {
         Type = ReferenceType.SecurityScheme,
         Id = "Bearer"
       }
      },
      new string[] { }
    }
  });
});

builder.Services.AddCors();

builder.Services.AddScoped<IBookRepository>(factory => new BookRepository(factory.GetService<BookmasterServerSQLDBContext>()));
builder.Services.AddScoped<ICustomerRepository>(factory => new CustomerRepository(factory.GetService<BookmasterServerSQLDBContext>()));
builder.Services.AddScoped<IIssueRepository>(factory => new IssueRepository(factory.GetService<BookmasterServerSQLDBContext>()));

builder.Services.AddDbContext<BookmasterServerSQLDBContext>();

builder.Services.AddScoped<IBookRepository>(factory => new BookRepository(factory.GetService<BookmasterServerSQLDBContext>()));

builder.Services.AddScoped<ICatalogService>(factory => new CatalogService(factory.GetService<IBookRepository>()));
builder.Services.AddScoped<ICustomerService>(factory => new CustomerService(factory.GetService<ICustomerRepository>()));
builder.Services.AddScoped<ICirculationService>(factory => new CirculationService(
    factory.GetService<IIssueRepository>(),
    factory.GetService<IBookRepository>(),
    factory.GetService<ICatalogService>(), 
    factory.GetService<ICustomerService>()
   ));

builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<ITokenProvider, JWTTokenProvider>();
builder.Services.AddScoped<ICredentialRepository, CredentialRepository>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, 
            ValidIssuer =  builder.Configuration["jwtSettings:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["jwtSettings:Audience"],
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration["jwtSettings:Key"])),
            ValidateIssuerSigningKey = true,
        };
        
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                string COOKIES_KEY_AUTH_TOKEN = nameof(COOKIES_KEY_AUTH_TOKEN);
                
                context.Token = context.Request.Cookies[COOKIES_KEY_AUTH_TOKEN];
                
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseStaticFiles();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
            Path.Combine(builder.Environment.ContentRootPath, "StaticData")),
    RequestPath = "/staticdata"
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(builder => builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

