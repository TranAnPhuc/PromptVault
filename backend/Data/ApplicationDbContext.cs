using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // public DbSet<prompt> prompts { get; set; }
        // public DbSet<category> categories { get; set; }
        // public DbSet<user> users { get; set; }
        // public DbSet<usage_log> usage_Logs { get; set; }
    }
}