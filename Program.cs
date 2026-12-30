using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.DependencyInjection;
using UrlShortener.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddUrlShortenerApi(builder.Configuration);
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IShortCodeGenerator, ShortCodeGenerator>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseHttpsRedirection();

app.UseResponseCaching();
app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program;
