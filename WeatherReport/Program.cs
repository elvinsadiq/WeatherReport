using Application;
using Core.Helpers;
using Core.Interfaces;
using Core.Options;
using Domain.IRepositories;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Weather;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WeatherReport.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnectionString")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnectionString' was not found.");

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseMySQL(connectionString);
});

builder.Services.Configure<OpenWeatherOptions>(
    builder.Configuration.GetSection(OpenWeatherOptions.SectionName));
builder.Services.AddHttpClient<IWeatherProvider, OpenWeatherClient>((sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<OpenWeatherOptions>>().Value;
    var baseUrl = string.IsNullOrWhiteSpace(options.BaseUrl)
        ? "https://api.openweathermap.org"
        : options.BaseUrl;
    client.BaseAddress = new Uri($"{baseUrl.TrimEnd('/')}/");
    client.Timeout = TimeSpan.FromSeconds(options.RequestTimeoutSeconds > 0 ? options.RequestTimeoutSeconds : 15);
});

builder.Services.AddScoped<IDistrictRepository, DistrictRepository>();
builder.Services.AddScoped<IWeatherReportRepository, WeatherReportRepository>();
builder.Services.AddHostedService<WeatherReportService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddApplicationServices();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

app.UseCors("AllowFrontend");
app.UseAuthorization();

app.MapControllers();
app.Run();

public partial class Program;
