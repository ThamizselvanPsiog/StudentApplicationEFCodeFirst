using Microsoft.EntityFrameworkCore;
using SchoolMan.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SchoolMan.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Account> Accounts { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasIndex(a => a.Email).IsUnique(); 
            });
        }
    }
}
