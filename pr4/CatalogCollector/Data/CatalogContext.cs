using CatalogCollector.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogCollector.Data;

public class CatalogContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Book> Books => Set<Book>();

    public static string DbPath
    {
        get
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "data");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "catalog.db");
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Настраиваем преобразование нашего типа StarRating <-> int для хранения в SQLite
        modelBuilder.Entity<Book>()
            .Property(b => b.Rating)
            .HasConversion(
                rating => rating.Value,          // при записи в БД
                value => new StarRating(value)); // при чтении из БД
    }
}