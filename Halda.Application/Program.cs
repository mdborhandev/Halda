using Halda.Application.Email;
using Halda.Application.Handler;
using Halda.Application.Services;
using Halda.Core.Converter;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories;
using Halda.DataAccess.Repositories.RawQueryHelper;
using Halda.DataAccess.Services.Interface.ICompany;
using Halda.DataAccess.Services.MobileService;
using Halda.DataAccess.Services.Repository.Company;
using Halda.Utilities.Email;
using Halda.Utilities.FileUpload;
using Halda.Utilities.Report;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);
RSACryptoServiceProvider provider1 = new RSACryptoServiceProvider();

// Add services to the container.
string publicPrivateKey1 = System.IO.File.ReadAllText("PublicPrivateKey.xml");
provider1.FromXmlString(publicPrivateKey1);

RsaSecurityKey rsaSecurityKey1 = new RsaSecurityKey(provider1);


builder.Services.AddDbContext<HaldaDbContext>(
    options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
    .UseLowerCaseNamingConvention());

builder.Services.AddDbContext<AuditLogDbContext>(
    options => options.UseNpgsql(builder.Configuration.GetConnectionString("AuditLogDbContext")));

builder.Services.AddSingleton(serviceProvider =>
{
    var config = serviceProvider.GetRequiredService<IConfiguration>();
    var connection = config.GetConnectionString("DefaultConnection") ??
                            throw new ApplicationException("Connection string Not Found");
    return new PSqlConnectionFactory(connection);
});

// Add services to the container.
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation(); 
builder.Services.AddScoped<IReportService, ReportService>(); // ✅ Add this
builder.Services.AddAuthentication("Chitra")
    .AddCookie("Chitra", options =>
    {
        options.LoginPath = "/Account/Login"; // Path to the login page
        options.AccessDeniedPath = "/Account/AccessDenied"; // Path to the access denied page
    }).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.RequireHttpsMetadata = true;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "GTRChitra",
            ValidAudience = "GTRChitra",
            IssuerSigningKey = rsaSecurityKey1,
            ClockSkew = TimeSpan.FromMinutes(10)
        };
    }); 



builder.Services.AddCors(p => p.AddPolicy("DomainPolicy", option =>
{
    option.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
}));



builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(24);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.Configure<JsonOptions>(options =>
{
    options.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter());
});
builder.Services.AddHostedService<DailyJobService>();


builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();



builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<HttpClientAuthorizationHandler>();
builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
builder.Services.AddTransient<ICompanyService, CompanyService>();
builder.Services.AddTransient<IRawQueryHelper, RawQueryHelper>();
builder.Services.Configure<SMTPConfigModel>(builder.Configuration.GetSection("SMTPConfig"));


builder.Services.AddSingleton<IFileService, FileService>();
builder.Services.AddSingleton<IEmailService, EmailService>();

builder.Services.AddScoped<IEmailComService, EmailComService>();
builder.Services.AddTransient<IReportService, ReportService>();
builder.Services.AddScoped<IDashBoardService, DashBoardService>();

//builder.Services.AddHttpClient("Halda", c =>
//{

//    c.BaseAddress = new Uri("https://localhost:7008/api/v1/"); // Development
//    //c.BaseAddress = new Uri("http://localhost:5016/"); // Development
//    //c.BaseAddress = new Uri("http://localhost:8080/api/v1/");   // Local IIS
//})
//.AddHttpMessageHandler<HttpClientAuthorizationHandler>();

//builder.Services.AddHttpClient("Chitra", c =>
//{
//    c.BaseAddress = new Uri("https://localhost:7074/api/");
//});

builder.Services.AddHttpClient("Chitra", c =>
{
    c.BaseAddress = new Uri("http://gtrbd.net/chitraupdateapi/api/");
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(swagger =>
{
    //This is to generate the Default UI of Swagger Documentation  
    swagger.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "GTR HALDA",
        Description = "Developed By GTR",

    });
    // To Enable authorization using Swagger (JWT)
    swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
    });
    swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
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
                            new string[] {}

                    }
                });




    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    swagger.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();

    
}
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

app.UseExceptionHandler();

app.UseStaticFiles();

app.UseRouting();
app.UseSession(new SessionOptions
{
    IdleTimeout = TimeSpan.FromHours(24)
    
});
app.UseCors("DomainPolicy");

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Index}"
 );

app.Run();

