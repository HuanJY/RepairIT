using Microsoft.EntityFrameworkCore;
using RepairIT.CatalogService.Data;
using RepairIT.CatalogService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var chaineConnexion = builder.Configuration.GetConnectionString("CatalogDb")
    ?? throw new InvalidOperationException("La chaîne de connexion 'CatalogDb' est absente de la configuration.");
var optionsBase = builder.Configuration.GetSection(BaseDeDonneesOptions.Section).Get<BaseDeDonneesOptions>()
    ?? new BaseDeDonneesOptions();

builder.Services.AddDbContext<CatalogContext>(options =>
    options.UseNpgsql(chaineConnexion, npgsql => npgsql.EnableRetryOnFailure(optionsBase.NombreMaxTentatives)));

builder.Services.AddScoped<IOrdinateurService,OrdinateurService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CatalogContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    CatalogDbInitializer.Initialiser(context, logger);
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();