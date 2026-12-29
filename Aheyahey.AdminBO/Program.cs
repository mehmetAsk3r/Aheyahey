using Aheyahey.AdminBO.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
Aheyahey.Shared.HttpSecurity.AddHttpSecurity(builder, 10);

builder.AddAdminServices();

var app = builder.Build();

Aheyahey.Shared.HttpSecurity.UseHttpSecurity(app);

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets().AllowAnonymous();
Aheyahey.Shared.ApiConnection.MapProbe(app);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
