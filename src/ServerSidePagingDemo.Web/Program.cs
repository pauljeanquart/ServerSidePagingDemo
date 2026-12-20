using ServerSidePagingDemo.Data;

var builder = WebApplication.CreateBuilder(args);

// The SQLite file lives under the app's content root unless an absolute path is configured.
var databasePath = Path.Combine(
    builder.Environment.ContentRootPath,
    builder.Configuration["Database:Path"] ?? Path.Combine("App_Data", "galaxy.db"));

builder.Services.AddSingleton(new SqliteConnectionFactory(databasePath));
builder.Services.AddScoped<CharacterRepository>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Create the tables and load the test data the first time the app starts.
DatabaseInitializer.Initialize(app.Services.GetRequiredService<SqliteConnectionFactory>());

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

public partial class Program;
