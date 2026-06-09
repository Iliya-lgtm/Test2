using Microsoft.EntityFrameworkCore;
using PracticeTest1.Entities;
using PracticeTest1.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers (attribute-routed API endpoints).
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// EF Core Database First context, configured via DI (no OnConfiguring in the scaffolded context).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dedicated database-access layer.
builder.Services.AddScoped<IPreservationService, PreservationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
