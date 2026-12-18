using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var chaineConnexion = builder.Configuration.GetConnectionString("SalesDb")
    ?? throw new InvalidOperationException("La chaîne de connexion 'SalesDb' est absente de la configuration.");
var optionsBase = builder.Configuration.GetSection(BaseDeDonneesOptions.Section).Get<BaseDeDonneesOptions>()
    ?? new BaseDeDonneesOptions();

builder.Services.AddDbContext<SalesContext>(options =>
    options.UseNpgsql(chaineConnexion, npgsql => npgsql.EnableRetryOnFailure(optionsBase.NombreMaxTentatives)));

 
var adresseCatalogue = builder.Configuration["Services:CatalogueUrl"]
    ?? throw new InvalidOperationException("L'adresse 'Services:CatalogueUrl' est absente de la configuration.");
builder.Services.AddHttpClient<ICatalogueClient, CatalogueClient>(client => client.BaseAddress = new Uri(adresseCatalogue));

 
builder.Services.AddScoped<IVenteService, VenteService>();

builder.Services.Configure<TableauDeBordOptions>(builder.Configuration.GetSection(TableauDeBordOptions.Section));

var app = builder.Build();
 
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SalesContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    SalesDbInitializer.Initialiser(context, logger, optionsBase.ChargerJeuDeDonnees);
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();