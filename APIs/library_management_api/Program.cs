using AuthenticationService;
using helpers.Database.Models;
using helpers.Engine;
using helpers.Models;
using helpers.postgres;
using LibraryService;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
var config = builder.Configuration;

List<Connection> databaseConnections = [];

builder.Configuration.Bind("Databases", databaseConnections);


var logDB = databaseConnections.FirstOrDefault(x => x.Name == "MongoLogs");


builder.Services
    .AddHttpContextAccessor()
    .AddLibraryService()
    .AddAuthenticationService()
    .AddCors()
    .AddAppDependencies(builder.Configuration, o =>
    {
        o.SetLanguageKey = (urlPath, endpoint, httpRequest) =>
        {
            httpRequest.Headers.TryGetValue("Lang", out var langHeader);
            var lang = langHeader.FirstOrDefault() ?? "EN";

            return lang;
        };
        o.CustomErrorResponse = (statusCode, message) => new ApiResponse
            { Success = false, ResponseMessage = message, Data = new { StatusCode = statusCode } };
        o.LoggerConfiguration = c =>
        {
            c.WriteTo.Seq("http://localhost:8888");

            if (logDB != null)
            {
                c.WriteTo.MongoDBBson(logDB.ConnectionString, cappedMaxSizeMb: 1024);
            }
        };
    })
    .RegisterPostgresService()
    .AddSingleton(x => builder.Services);


builder.Services.AddControllers();


var app = builder.Build();


// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Start Background Service 
app.Services.GetRequiredService<BackgroundRunner>();

// Configure CORS
app.UseCors(o =>
{
    var allowedOrigins = builder.Configuration.GetSection("AllowedHosts").Get<string[]>();
    if (allowedOrigins != null && allowedOrigins.Length > 0)
    {
        o.WithOrigins(allowedOrigins)
            .AllowCredentials()
            .AllowAnyMethod()
            .AllowAnyHeader();
    }
    else
    {
        o.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    }
});


app.UseGenericApiLayer(o => { o.UseBackgroundRunner = true; });

app.MapControllers();

app.Run();