using Microsoft.EntityFrameworkCore;
using RideLedger.Domain.Accounts;
using RideLedger.Domain.Common;
using RideLedger.Infrastructure.Persistence;
using RideLedger.Infrastructure.Persistence.Repositories;
using RideLedger.Application.Accounts.Commands;
using FluentValidation;
using Serilog;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using RideLedger.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<RideLedgerDbContext>(options =>
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        npgsqlOptions.CommandTimeout(30);
        npgsqlOptions.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorCodesToAdd: null);
    }));

// Repositories and Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Tenant ID (placeholder - should come from JWT in production)
builder.Services.AddScoped<TenantId>(_ => TenantId.Create(Guid.Parse("00000000-0000-0000-0000-000000000001")));

builder.Services.AddScoped<IAccountRepository, AccountRepository>();

// Handlers
builder.Services.AddScoped<CreateAccountHandler>();

// Validators
builder.Services.AddValidatorsFromAssemblyContaining<CreateAccountValidator>();

// OpenTelemetry
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddConsoleExporter())
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddConsoleExporter());

// Health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<RideLedgerDbContext>("database");

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

// Map endpoints
app.MapAccountEndpoints();

// Health check endpoints
app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

app.Run();
