using Microsoft.EntityFrameworkCore;
using RepairIT.CustomersService.Data;
using RepairIT.CustomersService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<CustomersContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CustomersDb")));

builder.Services.AddScoped<IClientService, ClientService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();