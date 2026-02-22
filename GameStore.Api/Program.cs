using GameStore.Api.Data;
using GameStore.Api.Endpoints;
using GameStore.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

// Add Validations of Inputs
builder.Services.AddValidation();

// SQLite Connection (and Seeding)
builder.SeedData();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    _ = app.MapOpenApi();
}

// Map our API Endpoints
app.MapGamesEndpoints();
app.MapGenresEndpoints();

// Perform Migration on Launch
app.MigrateDb();

app.Run();
