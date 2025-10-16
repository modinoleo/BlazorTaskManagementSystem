using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        // ADD THIS CONSTRUCTOR - Required for DI
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Parameterless constructor for design-time/migrations (optional but useful)
        public ApplicationDbContext()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=DESKTOP-298KOV4\\SQLEXPRESS;Database=TaskManagementDb;Trusted_Connection=true;TrustServerCertificate=true");
            }

            //optionsBuilder.UseSqlServer("Server=DESKTOP-298KOV4\\SQLEXPRESS;Database=TaskManagementDb;Trusted_Connection=true;MultipleActiveResultSets=true");
        }

        // DbSet
        public DbSet<TaskItem> TaskItems => Set<TaskItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskItemConfiguration).Assembly)
                 .HasDefaultSchema("dbo");
        }
    }
}
