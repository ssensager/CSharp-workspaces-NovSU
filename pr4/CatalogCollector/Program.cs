using System.Globalization;
using System.Text;
using CatalogCollector.Models;
using CatalogCollector.Services;
using Newtonsoft.Json;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var catalogService = new CatalogService();
var jsonService = new JsonCatalogService(catalogService);
using var scraper = new BookScraper();

await catalogService.InitializeAsync();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("================ СБОРЩИК КАТАЛОГА КНИГ ================");
    Console.WriteLine("1. Загрузить данные с сайта (books.toscrape.com)");
    Console.WriteLine("2. Разобрать сохранённую первую страницу без сети");
    Console.WriteLine("3. Показать первые 100 книг (с выбором сортировки)");
    Console.WriteLine("4. Уникальные значения поля (категории / рейтинги)");
    Console.WriteLine("5. Поиск книг (по названию и диапазону цены)");
    Console.WriteLine("6. Сводка по категориям (кол-во книг, средняя цена)");
    Console.WriteLine("7. Удаление данных (книга / категория / всё)");
    Console.WriteLine("8. Экспорт в JSON");
    Console.WriteLine("9. Импорт из JSON");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите пункт: ");

    string? choice = Console.ReadLine()?.Trim();
    Console.WriteLine();

    try
    {
        switch (choice)
        {
            case "1":
                await HandleScrapeAsync();
                break;
            case "2":
                await HandleOfflineParseAsync();
                break;
            case "3":
                await HandleShowTopBooksAsync();
                break;
            case "4":
                await HandleUniqueValuesAsync();
                break;
            case "5":
                await HandleSearchAsync();
                break;
            case "6":
                await HandleSummaryAsync();
                break;
            case "7":
                await HandleDeleteAsync();
                break;
            case "8":
                await HandleExportJsonAsync();
                break;
            case "9":
                await HandleImportJsonAsync();
                break;
            case "0":
                Console.WriteLine("Работа завершена.");
                return;
            default:
                Console.WriteLine("Неизвестный пункт меню. Введите число от 0 до 9.");
                break;
        }
    }
    catch (FileNotFoundException ex)
    {
        Console.WriteLine($"Ошибка файла: {ex.Message}");
    }
    catch (JsonException ex)
    {
        Console.WriteLine($"Ошибка формата JSON: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Произошла ошибка: {ex.Message}");
    }
}

// --- Обработчики пунктов меню ---

async Task HandleScrapeAsync()
{
    Console.Write("Сколько категорий загрузить (по умолчанию 5, это ~100+ книг): ");
    string? input = Console.ReadLine()?.Trim();
    int maxCategories = int.TryParse(input, out int n) && n > 0 ? n : 5;

    var categories = await scraper.ScrapeCatalogAsync(maxCategories: maxCategories, maxPagesPerCategory: 2);
    int totalParsed = categories.Sum(c => c.Books.Count);

    if (totalParsed == 0)
    {
        Console.WriteLine("Не удалось загрузить ни одной книги.");
        return;
    }

    var (added, skipped) = await catalogService.SaveCatalogAsync(categories);
    Console.WriteLine($"\nГотово! Разобрано: {totalParsed} | Добавлено в БД: {added} | Пропущено дублей: {skipped}");
}

async Task HandleOfflineParseAsync()
{
    var category = await scraper.ParseSavedFirstPageAsync();
    if (category is null)
    {
        Console.WriteLine("Сохранённый файл первой страницы не найден. Сначала выполните пункт 1.");
        return;
    }

    Console.WriteLine($"Разбор локального файла (без сети): {BookScraper.FirstPageHtmlPath}");
    Console.WriteLine($"Категория: {category.Name} | Найдено книг: {category.Books.Count}\n");

    foreach (var book in category.Books)
    {
        Console.WriteLine($"  {book.Rating} | £{book.Price,6:F2} | {(book.InStock ? "В наличии" : "Нет      ")} | {book.Title}");
    }
}

async Task HandleShowTopBooksAsync()
{
    Console.WriteLine("Сортировать по:");
    Console.WriteLine("  1 — Названию (А–Я)");
    Console.WriteLine("  2 — Цене (по возрастанию)");
    Console.WriteLine("  3 — Цене (по убыванию)");
    Console.WriteLine("  4 — Рейтингу (сначала высокие)");
    Console.WriteLine("  5 — Категории");
    Console.Write("Ваш выбор (Enter — по ID): ");

    string sortOption = Console.ReadLine()?.Trim() ?? "";
    var books = await catalogService.GetTopBooksAsync(sortOption);

    PrintBooks(books);
}

async Task HandleUniqueValuesAsync()
{
    Console.WriteLine("Какие уникальные значения показать?");
    Console.WriteLine("  1 — Уникальные названия категорий");
    Console.WriteLine("  2 — Уникальные значения рейтинга");
    Console.Write("Ваш выбор: ");

    string? choice = Console.ReadLine()?.Trim();
    if (choice == "1")
    {
        var names = await catalogService.GetUniqueCategoriesAsync();
        if (names.Count == 0) { Console.WriteLine("В базе пока нет категорий."); return; }

        Console.WriteLine($"Уникальных категорий ({names.Count}):");
        foreach (string name in names)
            Console.WriteLine($"  • {name}");
    }
    else if (choice == "2")
    {
        var ratings = await catalogService.GetUniqueRatingsAsync();
        if (ratings.Count == 0) { Console.WriteLine("В базе пока нет книг."); return; }

        Console.WriteLine($"Уникальных рейтингов ({ratings.Count}):");
        foreach (var r in ratings)
            Console.WriteLine($"  • {r} ({r.Value}/5)");
    }
    else
    {
        Console.WriteLine("Некорректный выбор.");
    }
}

async Task HandleSearchAsync()
{
    Console.Write("Подстрока в названии (Enter — пропустить): ");
    string? titleSub = Console.ReadLine();

    Console.Write("Минимальная цена в £ (Enter — без ограничения): ");
    double? minPrice = TryParseOptionalDouble(Console.ReadLine());

    Console.Write("Максимальная цена в £ (Enter — без ограничения): ");
    double? maxPrice = TryParseOptionalDouble(Console.ReadLine());

    if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
    {
        Console.WriteLine("Ошибка: минимальная цена больше максимальной.");
        return;
    }

    var found = await catalogService.SearchBooksAsync(titleSub, minPrice, maxPrice);
    Console.WriteLine($"\nНайдено книг: {found.Count}");
    PrintBooks(found);
}

async Task HandleSummaryAsync()
{
    var summary = await catalogService.GetCategorySummaryAsync();
    if (summary.Count == 0)
    {
        Console.WriteLine("База данных пуста.");
        return;
    }

    Console.WriteLine($"{"ID",-4} | {"Категория",-25} | {"Книг",6} | {"Средняя цена",13}");
    Console.WriteLine(new string('-', 58));

    int totalBooks = 0;
    foreach (var row in summary)
    {
        Console.WriteLine($"{row.Id,-4} | {Truncate(row.Name, 25),-25} | {row.BookCount,6} | £{row.AveragePrice,11:F2}");
        totalBooks += row.BookCount;
    }

    Console.WriteLine(new string('-', 58));
    Console.WriteLine($"Всего категорий: {summary.Count}, всего книг: {totalBooks}");
}

async Task HandleDeleteAsync()
{
    Console.WriteLine("Что удалить?");
    Console.WriteLine("  1 — Одну книгу по ID");
    Console.WriteLine("  2 — Все книги категории (по ID категории)");
    Console.WriteLine("  3 — Все данные в базе");
    Console.Write("Ваш выбор: ");

    string? choice = Console.ReadLine()?.Trim();
    switch (choice)
    {
        case "1":
            Console.Write("Введите ID книги (можно посмотреть в пункте 3): ");
            if (!int.TryParse(Console.ReadLine(), out int bookId))
            {
                Console.WriteLine("Некорректный ID.");
                return;
            }
            bool deleted = await catalogService.DeleteBookByIdAsync(bookId);
            Console.WriteLine(deleted ? $"Книга #{bookId} удалена." : $"Книга #{bookId} не найдена.");
            break;

        case "2":
            await HandleSummaryAsync();
            Console.Write("\nВведите ID категории для удаления её записей: ");
            if (!int.TryParse(Console.ReadLine(), out int catId))
            {
                Console.WriteLine("Некорректный ID.");
                return;
            }
            var (found, deletedBooks) = await catalogService.DeleteCategoryAsync(catId);
            Console.WriteLine(found
                ? $"Категория #{catId} и все её книги ({deletedBooks} шт.) удалены."
                : $"Категория #{catId} не найдена.");
            break;

        case "3":
            Console.Write("Точно удалить ВСЕ данные? (y/n): ");
            if (Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) == true)
            {
                var (cats, books) = await catalogService.DeleteAllAsync();
                Console.WriteLine($"База очищена. Удалено категорий: {cats}, книг: {books}.");
            }
            else
            {
                Console.WriteLine("Удаление отменено.");
            }
            break;

        default:
            Console.WriteLine("Некорректный выбор.");
            break;
    }
}

async Task HandleExportJsonAsync()
{
    Console.Write("Введите путь для сохранения (Enter — export/catalog.json): ");
    string? input = Console.ReadLine()?.Trim();
    string path = string.IsNullOrWhiteSpace(input)
        ? Path.Combine("export", "catalog.json")
        : input;

    var (fullPath, catCount, bookCount) = await jsonService.ExportAsync(path);
    Console.WriteLine($"Экспорт завершён! Файл: {fullPath}");
    Console.WriteLine($"Выгружено категорий: {catCount}, книг: {bookCount}.");
}

async Task HandleImportJsonAsync()
{
    Console.Write("Введите путь к JSON-файлу (Enter — export/catalog.json): ");
    string? input = Console.ReadLine()?.Trim();
    string path = string.IsNullOrWhiteSpace(input)
        ? Path.Combine("export", "catalog.json")
        : input;

    var (added, skipped, invalid) = await jsonService.ImportAsync(path);
    Console.WriteLine($"Импорт завершён! Добавлено: {added} | Пропущено дублей: {skipped} | Некорректных: {invalid}");
}

// --- Вспомогательные функции вывода и ввода ---

void PrintBooks(List<Book> books)
{
    if (books.Count == 0)
    {
        Console.WriteLine("Записей не найдено.");
        return;
    }

    Console.WriteLine($"{"ID",-4} | {"Рейт.",-5} | {"Цена",8} | {"Категория",-18} | Название");
    Console.WriteLine(new string('-', 85));

    foreach (var b in books)
    {
        string catName = Truncate(b.Category?.Name ?? "-", 18);
        string title = Truncate(b.Title, 40);
        Console.WriteLine($"{b.Id,-4} | {b.Rating,-5} | £{b.Price,7:F2} | {catName,-18} | {title}");
    }

    Console.WriteLine($"Показано записей: {books.Count}");
}

double? TryParseOptionalDouble(string? raw)
{
    if (string.IsNullOrWhiteSpace(raw))
        return null;

    string normalized = raw.Trim().Replace(',', '.');
    if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
        return val;

    throw new FormatException($"Не удалось распознать число: '{raw}'");
}

string Truncate(string text, int maxLen)
    => text.Length <= maxLen ? text : text[..(maxLen - 1)] + "…";