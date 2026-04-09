using System.Diagnostics;
using Zirve.Sdk;
using Zirve.Sdk.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add Zirve SDK
builder.Services.AddZirve();

var app = builder.Build();

app.MapGet("/healthz", () => Results.Ok("OK"));

app.MapGet("/api/sdk-status", async (ZirveClient zirve) =>
{
    var statuses = new List<object>();

    // PostgreSQL
    var dbSw = Stopwatch.StartNew();
    var dbHealth = await zirve.Db.HealthAsync();
    statuses.Add(new { service = "PostgreSQL", status = dbHealth, latency_ms = $"{dbSw.ElapsedMilliseconds}ms" });

    // Redis
    var cacheSw = Stopwatch.StartNew();
    var cacheHealth = await zirve.Cache.HealthAsync();
    statuses.Add(new { service = "Redis", status = cacheHealth, latency_ms = $"{cacheSw.ElapsedMilliseconds}ms" });

    // MinIO
    var storageSw = Stopwatch.StartNew();
    var storageHealth = await zirve.Storage.HealthAsync();
    statuses.Add(new { service = "MinIO", status = storageHealth, latency_ms = $"{storageSw.ElapsedMilliseconds}ms" });

    return Results.Ok(statuses);
});

app.Run();
