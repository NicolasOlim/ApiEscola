using ApiEscola.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiEscola.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Escola> Salas { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
