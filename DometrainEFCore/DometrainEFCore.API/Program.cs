using System.Text.Json.Serialization;
using DometrainEFCore.API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controller registrieren und JSON konfigurieren
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Swagger/OpenAPI registrieren
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext registrieren
builder.Services.AddDbContext<MoviesContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("MoviesContext");

    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.MaxBatchSize(2);
    });
});

var app = builder.Build();

// Prüfen, ob noch ausstehende Migrationen vorhanden sind
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MoviesContext>();

    var pendingMigrations = await context.Database.GetPendingMigrationsAsync();

    if (pendingMigrations.Any())
    {
        throw new Exception("Database is not fully migrated for MoviesContext.");
    }
}

// Swagger nur in der Entwicklungsumgebung aktivieren
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware konfigurieren
app.UseHttpsRedirection();

app.UseAuthorization();

// Controller-Routen aktivieren
app.MapControllers();

// Anwendung starten
app.Run();