using Microsoft.EntityFrameworkCore;
using EAD._19._09._25.Models;

namespace EAD._19._09._25.Data
{
    public class FilmeContext : DbContext
    {
        public FilmeContext(DbContextOptions<FilmeContext> options) : base(options) { }

        public DbSet<Filme> Filmes { get; set; }
    }
}
