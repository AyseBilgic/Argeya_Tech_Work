using Microsoft.EntityFrameworkCore;
using IletisimProjesi.Models;

namespace IletisimProjesi.Data
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options) { }

        public DbSet<IletisimFormu> IletisimFormlari { get; set; }
    }
}