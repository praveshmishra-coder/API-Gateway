using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Load Ocelot config
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// Add JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer("JwtBearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("AssetNode-2024-Super-Secret-JWT-Key-With-Special-Characters-@#$%^&*123456789")) // MUST MATCH auth service key
        };
    });

builder.Services.AddAuthorization();

// Add Ocelot
builder.Services.AddOcelot();

var app = builder.Build();

app.UseHttpsRedirection();

// Use Authentication + Authorization BEFORE Ocelot
app.UseAuthentication();
app.UseAuthorization();

await app.UseOcelot();
app.Run();
