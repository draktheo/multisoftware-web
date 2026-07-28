using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MultiSoftwareWeb.Models;

namespace MultiSoftwareWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<MediaFile> MediaFiles { get; set; }
    }
}
