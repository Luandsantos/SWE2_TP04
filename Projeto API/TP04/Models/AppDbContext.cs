using Microsoft.EntityFrameworkCore;

namespace TP04_API.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        public DbSet<Filme> Filmes { get; set; }
    }
}
