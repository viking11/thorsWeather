using Microsoft.EntityFrameworkCore;
using ThorsWeather.Clients;
using ThorsWeather.Models;
using ThorsWeather.Options;
using ThorsWeather.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DMIContext>(opt =>
    opt.UseSqlite(builder.Configuration["ConnectionString"])
);
builder.Services.AddHttpClient<IDMIClient, DMIClient>(client =>
{
    var url = builder.Configuration["DMIUrl"];

    if (url == null)
        throw new Exception("ingen url");

    client.BaseAddress = new Uri(url);
});

builder.Services.Configure<DMIImportOptions>(
    builder.Configuration.GetSection(DMIImportOptions.SectionName)
);
builder.Services.AddScoped<DMIImportService>();
builder.Services.AddHostedService<DMIImportWorker>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        name: "_myAllowSpecificOrigins",
        builder =>
        {
            builder.WithOrigins("http://localhost:5173").AllowAnyMethod().AllowAnyHeader();
        }
    );
});

builder.Services.AddControllers();

var app = builder.Build();
app.UseCors("_myAllowSpecificOrigins");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DMIContext>();
    await db.Database.MigrateAsync();
}

app.MapControllers();

app.Run();
