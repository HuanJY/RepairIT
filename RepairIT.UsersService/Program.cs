using RepairIT.UsersService.Data;
using RepairIT.UsersService.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

var chaineConnexion = builder.Configuration.GetConnectionString("UsersDb")
    ?? throw new InvalidOperationException("La chaîne de connexion 'UsersDb' est absente de la configuration.");
var optionsBase = builder.Configuration.GetSection(BaseDeDonneesOptions.Section).Get<BaseDeDonneesOptions>()
    ?? new BaseDeDonneesOptions();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<UsersContext>(options =>
    options.UseNpgsql(chaineConnexion, npgsql => npgsql.EnableRetryOnFailure(optionsBase.NombreMaxTentatives)));


builder.Services.AddScoped<IUtilisateurService, UtilisateurService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<UsersContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    UsersDbInitializer.Initialiser(context, logger);
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();