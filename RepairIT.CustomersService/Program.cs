using Microsoft.EntityFrameworkCore;
using RepairIT.CustomersService.Data;
using RepairIT.CustomersService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var chaineConnexion = builder.Configuration.GetConnectionString("CustomersDb")
    ?? throw new InvalidOperationException("La chaîne de connexion 'CustomersDb' est absente de la configuration.");
var optionsBase = builder.Configuration.GetSection(BaseDeDonneesOptions.Section).Get<BaseDeDonneesOptions>()
    ?? new BaseDeDonneesOptions();

builder.Services.AddDbContext<CustomersContext>(options =>
    options.UseNpgsql(chaineConnexion, npgsql => npgsql.EnableRetryOnFailure(optionsBase.NombreMaxTentatives)));

builder.Services.AddScoped<IClientService, ClientService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CustomersContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    CustomersDbInitializer.Initialiser(context, logger, optionsBase.ChargerJeuDeDonnees);
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();