using Microsoft.EntityFrameworkCore;
using ControleDeProducao.Models;

namespace ControleDeProducao.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Transformador> Transformadores { get; set; }
}