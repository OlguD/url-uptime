
using Microsoft.EntityFrameworkCore;
using URLHealthMonitor.Infrastructure.Persistence;
using URLHealthMonitor.Application.Interfaces;
using URLHealthMonitor.Infrastructure.Repositories;
using URLHealthMonitor.Infrastructure.Services;
using URLHealthMonitor.API.BackgroundServices;
using URLHealthMonitor.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Register all infrastructure services (DbContext, repositories, services, etc.)
builder.Services.AddInfrastructureServices();

builder.Services.AddHostedService<UrlMonitorBackgroundService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
