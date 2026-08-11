using Microsoft.EntityFrameworkCore;
using APIFilmes.Models;

namespace APIFilmes.Infra.Data
{
    public class FilmeContext : DbContext
    {
        public FilmeContext(DbContextOptions<FilmeContext> opts)
        : base(opts)
        {

        }

        public DbSet<Filmes> Filmes { get; set; }
    }
}
