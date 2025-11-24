using BookmasterServer.Data;
using BookmasterServer.Repository;
using BookmasterServer.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers();
builder.Services.AddControllersWithViews()
    .AddNewtonsoftJson(options =>
    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore
);
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Bookmaster API", Version = "alpha" });

    options.AddSecurityDefinition("JWT", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement {
   {
     new OpenApiSecurityScheme
     {
       Reference = new OpenApiReference
       {
         Type = ReferenceType.SecurityScheme,
         Id = "JWT"
       }
      },
      new string[] { }
    }
  });
});

builder.Services.AddCors();

builder.Services.AddDbContext<BookmasterServerContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), options => options.EnableRetryOnFailure()));

builder.Services.AddScoped<IBookRepository>(factory => new BookRepository(factory.GetService<BookmasterServerContext>()));
builder.Services.AddScoped<ICustomerRepository>(factory => new CustomerRepository(factory.GetService<BookmasterServerContext>()));
builder.Services.AddScoped<IIssueRepository>(factory => new IssueRepository(factory.GetService<BookmasterServerContext>()));

builder.Services.AddScoped<ICatalogService>(factory => new CatalogService(factory.GetService<IBookRepository>()));
builder.Services.AddScoped<ICustomerService>(factory => new CustomerService(factory.GetService<ICustomerRepository>()));
builder.Services.AddScoped<ICirculationService>(factory => new CirculationService(
    factory.GetService<IIssueRepository>(),
    factory.GetService<IBookRepository>(),
    factory.GetService<ICatalogService>(), 
    factory.GetService<ICustomerService>()
   ));
builder.Services.AddScoped<IReportsService>(factory => new ReportsService(
    factory.GetService<IIssueRepository>(),
    factory.GetService<IBookRepository>()
   ));

builder.Services.AddScoped<IAuthService>(factory => new AuthService());

builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = AuthOptions.ISSUER,
            ValidateAudience = true,
            ValidAudience = AuthOptions.AUDIENCE,
            ValidateLifetime = true,
            IssuerSigningKey = AuthOptions.GetSymmetricSecurityKey(),
            ValidateIssuerSigningKey = true,
        };
    });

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

