using Microsoft.EntityFrameworkCore;
using RepairIT.CustomersService.Data;
using RepairIT.CustomersService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var chaineConnexion = builder.Configuration.GetConnectionString("CustomersDb")
    ?? throw new InvalidOperationException("La chaîne de connexion 'CustomersDb' est absente de la configuration.");
builder.Services.AddDbContext<CustomersContext>(options => options.UseSqlite(chaineConnexion));

builder.Services.AddScoped<IClientService, ClientService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();