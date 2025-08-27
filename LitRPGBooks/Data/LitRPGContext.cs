using LitRPGBooks.Models;
using Microsoft.EntityFrameworkCore;

namespace LitRPGBooks.Data
{
    public class LitRPGContext : DbContext
    {
        public LitRPGContext(DbContextOptions<LitRPGContext> options) : base(options)
        {
        }
        // Define DbSets for your entities
        // public DbSet<Book> Books { get; set; }
        // public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Book>().HasData(
                    new Book { Id = 1, Title = "The Gam3", Author = "Cosimo Yap", Description = "A thrilling LitRPG adventure where the protagonist is trapped in a virtual reality game." },
                    new Book { Id = 2, Title = "Ready Player One", Author = "Ernest Cline", Description = "A dystopian future where people escape their harsh realities by entering a virtual world called the OASIS." },
                    new Book { Id = 3, Title = "Sword Art Online", Author = "Reki Kawahara", Description = "Players of a virtual reality MMORPG find themselves trapped in the game, where dying in the game means dying in real life." }
                );

        }
        public DbSet<Book> Books { get; set; }
    }
}
