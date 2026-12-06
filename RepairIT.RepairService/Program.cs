using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var chaineConnexion = builder.Configuration.GetConnectionString("RepairDb")
    ?? throw new InvalidOperationException("La chaîne de connexion 'RepairDb' est absente de la configuration.");
var optionsBase = builder.Configuration.GetSection(BaseDeDonneesOptions.Section).Get<BaseDeDonneesOptions>()
    ?? new BaseDeDonneesOptions();

builder.Services.AddDbContext<RepairContext>(options =>
    options.UseNpgsql(chaineConnexion, npgsql => npgsql.EnableRetryOnFailure(optionsBase.NombreMaxTentatives)));

builder.Services.AddScoped<IReparationService, ReparationService>();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RepairContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    RepairDbInitializer.Initialiser(context, logger, optionsBase.ChargerJeuDeDonnees);
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
