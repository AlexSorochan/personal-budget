using Transactions.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

builder.Services.AddSingleton<ISingletonId, RequestIdProvider>();
builder.Services.AddScoped<IScopeId, RequestIdProvider>();
builder.Services.AddTransient<ITransientId, RequestIdProvider>();

var app = builder.Build();

app.MapHealthChecks("/health");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();
