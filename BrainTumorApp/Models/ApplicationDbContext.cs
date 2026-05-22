using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BrainTumorApp.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<ScanResult> ScanResults { get; set; }
    }
}