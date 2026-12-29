using Aheyahey.Api.DependencyInjection;
using DataAccess.Identity;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
Aheyahey.Shared.HttpSecurity.AddHttpSecurity(builder, 30);
builder.Services.AddApiServices(builder.Configuration);

var app = builder.Build();
// Fail before touching SQL when production signing settings are missing.
_ = app.Services.GetRequiredService<Microsoft.IdentityModel.Tokens.SigningCredentials>();
await app.Services.SeedRolesAsync();
Aheyahey.Shared.HttpSecurity.UseHttpSecurity(app, api: true);
app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => options.WithTitle("Aheyahey API"));
}

app.UseAuthentication();
app.UseMiddleware<Aheyahey.Api.Security.AccessAuditMiddleware>();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
