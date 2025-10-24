using Microsoft.EntityFrameworkCore;

namespace NguyenVanThanh_231230903_de02.Models
{
    public class NvtDbContext : DbContext
    {
        public NvtDbContext(DbContextOptions<NvtDbContext> options)
            : base(options)
        {
        }

        public DbSet<NvtCatalog> NvtCatalog { get; set; }
    }
}
