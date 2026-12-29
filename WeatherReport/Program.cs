using Application;
using Core.Helpers;
using Domain.IRepositories;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Weather;
using Microsoft.EntityFrameworkCore;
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

builder.Services.AddOpenWeatherClient(builder.Configuration);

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
