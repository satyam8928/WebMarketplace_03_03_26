using Microsoft.EntityFrameworkCore;
using WebMarketplace.Models;

namespace WebMarketplace.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Template> Templates { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Category>().HasData(
        new Category { Id = 1, Name = "Business Website" },
        new Category { Id = 2, Name = "E-commerce Website" },
        new Category { Id = 3, Name = "Blog Website" },
        new Category { Id = 4, Name = "Education Website" },
        new Category { Id = 5, Name = "Restaurant Website" },
        new Category { Id = 6, Name = "Portfolio Website" },
        new Category { Id = 7, Name = "Fitness Website" },
        new Category { Id = 8, Name = "Real Estate Website" },
        new Category { Id = 9, Name = "Hospital Website" },
        new Category { Id = 10, Name = "Travel Website" }
    );
}
    }
}