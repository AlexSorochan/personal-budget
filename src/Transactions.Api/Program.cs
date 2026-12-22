using Transactions.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

builder.Services.AddSingleton<ISingletonId, RequestIdProvider>();
builder.Services.AddScoped<IScopedId, RequestIdProvider>();
builder.Services.AddTransient<ITransientId, RequestIdProvider>();

var app = builder.Build();

app.MapHealthChecks("/health");

app.MapGet("/debug/lifetimes", (
    ISingletonId singletonId, 
    IScopedId scoped1, 
    IScopedId scoped2, 
    ITransientId transient1, 
    ITransientId transient2) => 
{
    return new
    {
        SingletonId = singletonId.Id,
        Scoped1Id = scoped1.Id,
        Scoped2Id = scoped2.Id,
        Transient1Id = transient1.Id,
        Transient2Id = transient2.Id
    };
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();
