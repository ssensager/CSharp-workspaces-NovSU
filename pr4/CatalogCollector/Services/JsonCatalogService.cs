using CatalogCollector.Data;
using CatalogCollector.Models;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace CatalogCollector.Services;

public class JsonCatalogService
{
    private readonly CatalogService _catalogService;

    private static readonly JsonSerializerSettings SerializerSettings = new()
    {
        Formatting = Formatting.Indented,
        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
    };

    public JsonCatalogService(CatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    /// <summary>
    /// Выгружает все категории с вложенными книгами в JSON-файл.
    /// Каталог создаётся автоматически при необходимости.
    /// </summary>
    public async Task<(string FullPath, int CategoriesCount, int BooksCount)> ExportAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Путь к файлу не может быть пустым.");

        string fullPath = Path.GetFullPath(filePath);
        string? directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrWhiteSpace(directory))
            Directory.CreateDirectory(directory);

        await using var db = new CatalogContext();
        var categories = await db.Categories
            .Include(c => c.Books)
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        string json = JsonConvert.SerializeObject(categories, SerializerSettings);
        await File.WriteAllTextAsync(fullPath, json);

        int booksCount = categories.Sum(c => c.Books.Count);
        return (fullPath, categories.Count, booksCount);
    }

    /// <summary>
    /// Загружает категории и книги из JSON-файла с валидацией и защитой от дублей.
    /// Возвращает число добавленных, пропущенных (дубли) и некорректных записей.
    /// </summary>
    public async Task<(int Added, int Skipped, int Invalid)> ImportAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Путь к файлу не может быть пустым.");

        string fullPath = Path.GetFullPath(filePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Файл не найден: {fullPath}");

        string json = await File.ReadAllTextAsync(fullPath);

        var importedCategories = JsonConvert.DeserializeObject<List<Category>>(json, SerializerSettings);
        if (importedCategories is null)
            throw new JsonSerializationException("Файл пуст или не содержит массив категорий.");

        var validCategories = new List<Category>();
        int invalid = 0;

        foreach (var cat in importedCategories)
        {
            // Проверяем корректность родительской записи
            if (cat is null || string.IsNullOrWhiteSpace(cat.Name))
            {
                invalid += Math.Max(1, cat?.Books?.Count ?? 0);
                continue;
            }

            var cleanCategory = new Category
            {
                Name = cat.Name.Trim(),
                Url = cat.Url?.Trim() ?? ""
            };

            foreach (var book in cat.Books ?? Enumerable.Empty<Book>())
            {
                if (!IsValidBook(book))
                {
                    invalid++;
                    continue;
                }

                cleanCategory.Books.Add(new Book
                {
                    Title = book.Title.Trim(),
                    Url = book.Url.Trim(),
                    Price = book.Price,
                    Rating = book.Rating,
                    InStock = book.InStock,
                    ImageUrl = book.ImageUrl?.Trim() ?? ""
                });
            }

            if (cleanCategory.Books.Count > 0)
                validCategories.Add(cleanCategory);
        }

        var (added, skipped) = await _catalogService.SaveCatalogAsync(validCategories);
        return (added, skipped, invalid);
    }

    private static bool IsValidBook(Book? book)
    {
        if (book is null)
            return false;

        if (string.IsNullOrWhiteSpace(book.Title))
            return false;

        if (string.IsNullOrWhiteSpace(book.Url) || !Uri.TryCreate(book.Url, UriKind.Absolute, out _))
            return false;

        if (book.Price < 0 || double.IsNaN(book.Price) || double.IsInfinity(book.Price))
            return false;

        // Если поле Rating в JSON отсутствовало, у структуры Value останется 0
        if (book.Rating.Value < 1 || book.Rating.Value > 5)
            return false;

        return true;
    }
}