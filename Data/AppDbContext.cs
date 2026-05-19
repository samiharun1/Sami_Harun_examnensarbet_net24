using Microsoft.EntityFrameworkCore;
using Sami_Harun_examnensarbet_net24.Models;

namespace Sami_Harun_examnensarbet_net24.Data

{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        
        public DbSet<Product> Products { get; set; }
    }
}