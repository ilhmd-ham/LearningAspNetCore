using Microsoft.EntityFrameworkCore;

namespace Ilham.Learning.AspNetCore.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Mahasiswa> Mahasiswas { get; set; }
    }
}
