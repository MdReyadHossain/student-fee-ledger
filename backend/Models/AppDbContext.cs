using System;
using System.Linq;
using backend_asp_template.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace backend_asp_template.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            try
            {
                 //Database.Migrate();
            }
            catch (Exception ex)
            {
                // Log or handle exceptions here
                Console.WriteLine($"Error applying migrations: {ex.Message}");
            }
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Login> Logins { get; set; } = null!;
        public DbSet<VerificationEmail> VerificationEmails { get; set; }
    }
}