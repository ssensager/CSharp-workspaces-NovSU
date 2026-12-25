using CatalogCollector.Data;
using CatalogCollector.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogCollector.Services;

public class CategorySummary
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int BookCount { get; set; }
    public double AveragePrice { get; set; }
}

public class CatalogService
{
    public async Task InitializeAsync()
    {
        await using var db = new CatalogContext();
        await db.Database.EnsureCreatedAsync();
    }

    /// <summary>
    /// Сохраняет категории и книги без дублей по уникальному URL.
    /// Возвращает число добавленных и пропущенных книг.
    /// </summary>
    public async Task<(int Added, int Skipped)> SaveCatalogAsync(IEnumerable<Category> scrapedCategories)
    {
        await using var db = new CatalogContext();

        // Загружаем уже существующие URL в HashSet для быстрой проверки на дубли
        var existingUrls = (await db.Books
            .Select(b => b.Url)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        int added = 0;
        int skipped = 0;

        foreach (var scrapedCat in scrapedCategories)
        {
            foreach (var scrapedBook in scrapedCat.Books)
            {
                // HashSet.Add вернёт false, если такой URL уже есть в БД или встретился ранее в этой же пачке
                if (!existingUrls.Add(scrapedBook.Url))
                {
                    skipped++;
                    continue;
                }

                // Ищем категорию сначала среди только что добавленных (Local), потом в БД, иначе создаём новую
                Category category =
                    db.Categories.Local.FirstOrDefault(c => c.Name == scrapedCat.Name)
                    ?? await db.Categories.FirstOrDefaultAsync(c => c.Name == scrapedCat.Name)
                    ?? db.Categories.Add(new Category
                    {
                        Name = scrapedCat.Name,
                        Url = scrapedCat.Url
                    }).Entity;

                category.Books.Add(new Book
                {
                    Title = scrapedBook.Title,
                    Url = scrapedBook.Url,
                    Price = scrapedBook.Price,
                    Rating = scrapedBook.Rating,
                    InStock = scrapedBook.InStock,
                    ImageUrl = scrapedBook.ImageUrl
                });

                added++;
            }
        }

        if (added > 0)
            await db.SaveChangesAsync();

        return (added, skipped);
    }

    /// <summary>
    /// Возвращает первые 100 книг с выбранной сортировкой.
    /// </summary>
    public async Task<List<Book>> GetTopBooksAsync(string sortOption)
    {
        await using var db = new CatalogContext();

        IQueryable<Book> query = db.Books
            .Include(b => b.Category)
            .AsNoTracking();

        query = sortOption switch
        {
            "1" => query.OrderBy(b => b.Title),
            "2" => query.OrderBy(b => b.Price),
            "3" => query.OrderByDescending(b => b.Price),
            "4" => query.OrderByDescending(b => b.Rating).ThenBy(b => b.Price),
            "5" => query.OrderBy(b => b.Category.Name).ThenBy(b => b.Title),
            _ => query.OrderBy(b => b.Id)
        };

        return await query.Take(100).ToListAsync();
    }

    /// <summary>
    /// Уникальные названия категорий.
    /// </summary>
    public async Task<List<string>> GetUniqueCategoriesAsync()
    {
        await using var db = new CatalogContext();
        return await db.Categories
            .Select(c => c.Name)
            .Distinct()
            .OrderBy(name => name)
            .ToListAsync();
    }

    /// <summary>
    /// Уникальные значения рейтинга среди книг.
    /// </summary>
    public async Task<List<StarRating>> GetUniqueRatingsAsync()
    {
        await using var db = new CatalogContext();
        return await db.Books
            .Select(b => b.Rating)
            .Distinct()
            .OrderByDescending(r => r)
            .ToListAsync();
    }

    /// <summary>
    /// Поиск по подстроке в названии и/или по диапазону цены.
    /// </summary>
    public async Task<List<Book>> SearchBooksAsync(string? titleSubstring, double? minPrice, double? maxPrice)
    {
        await using var db = new CatalogContext();

        IQueryable<Book> query = db.Books
            .Include(b => b.Category)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(titleSubstring))
        {
            string pattern = titleSubstring.Trim().ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(pattern));
        }

        if (minPrice.HasValue)
            query = query.Where(b => b.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(b => b.Price <= maxPrice.Value);

        return await query
            .OrderBy(b => b.Price)
            .Take(100)
            .ToListAsync();
    }

    /// <summary>
    /// Сводка по родительской таблице (Категории): количество книг и средняя цена.
    /// </summary>
    public async Task<List<CategorySummary>> GetCategorySummaryAsync()
    {
        await using var db = new CatalogContext();

        return await db.Categories
            .Select(c => new CategorySummary
            {
                Id = c.Id,
                Name = c.Name,
                BookCount = c.Books.Count,
                AveragePrice = c.Books.Any() ? c.Books.Average(b => b.Price) : 0.0
            })
            .OrderByDescending(s => s.BookCount)
            .ToListAsync();
    }

    /// <summary>
    /// Удаление одной книги по её ID.
    /// </summary>
    public async Task<bool> DeleteBookByIdAsync(int bookId)
    {
        await using var db = new CatalogContext();
        int deleted = await db.Books
            .Where(b => b.Id == bookId)
            .ExecuteDeleteAsync();

        return deleted > 0;
    }

    /// <summary>
    /// Удаление всех книг выбранной категории (и самой категории).
    /// </summary>
    public async Task<(bool CategoryFound, int DeletedBooks)> DeleteCategoryAsync(int categoryId)
    {
        await using var db = new CatalogContext();

        bool exists = await db.Categories.AnyAsync(c => c.Id == categoryId);
        if (!exists)
            return (false, 0);

        int deletedBooks = await db.Books
            .Where(b => b.CategoryId == categoryId)
            .ExecuteDeleteAsync();

        await db.Categories
            .Where(c => c.Id == categoryId)
            .ExecuteDeleteAsync();

        return (true, deletedBooks);
    }

    /// <summary>
    /// Полная очистка базы данных.
    /// </summary>
    public async Task<(int DeletedCategories, int DeletedBooks)> DeleteAllAsync()
    {
        await using var db = new CatalogContext();

        int deletedBooks = await db.Books.ExecuteDeleteAsync();
        int deletedCategories = await db.Categories.ExecuteDeleteAsync();

        return (deletedCategories, deletedBooks);
    }
}