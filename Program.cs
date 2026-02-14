using Microsoft.EntityFrameworkCore;
// Os usings devem seguir o nome que aparece no erro: ControleDeProducao
using ControleDeProducao.Data;   
using ControleDeProducao.Models; 

var builder = WebApplication.CreateBuilder(args);

// Configuração da Connection String para MySQL (Porta 3306)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();