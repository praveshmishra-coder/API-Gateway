using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Load Ocelot configuration file
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// Register Ocelot
builder.Services.AddOcelot();

var app = builder.Build();

// Optional: redirect HTTP → HTTPS
app.UseHttpsRedirection();

// Run Ocelot Gateway
await app.UseOcelot();

app.Run();
