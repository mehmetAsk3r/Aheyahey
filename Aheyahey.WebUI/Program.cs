var builder = WebApplication.CreateBuilder(args);
Aheyahey.Shared.HttpSecurity.AddHttpSecurity(builder, 10);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<Aheyahey.WebUI.Services.DiscoveryClient>();
Aheyahey.Shared.ApiConnection.Register(builder);

var app = builder.Build();

Aheyahey.Shared.HttpSecurity.UseHttpSecurity(app);

app.UseAuthorization();

app.MapStaticAssets();
Aheyahey.Shared.ApiConnection.MapProbe(app);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
