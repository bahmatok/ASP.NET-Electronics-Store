using Microsoft.EntityFrameworkCore;
using WEB_353503_BAHMAT.Domain.Entities;

namespace WEB_353503_BAHMAT.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Electronics> Electronics { get; set; }
    }
}