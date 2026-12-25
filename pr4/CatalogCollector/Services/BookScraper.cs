using System.Globalization;
using CatalogCollector.Models;
using HtmlAgilityPack;

namespace CatalogCollector.Services;

// IDisposable - интерфейс, который позволяет корректно освобождать ресурсы. Удобен при работе с HttpClient (выгрузили - очистили)
public class BookScraper : IDisposable
{
    private const string BaseUrl = "https://books.toscrape.com/";
    private readonly HttpClient _http;

    // Пути для сохранения первой страницы (офлайн-разбор по заданию)
    public static string DataDir
    {
        get
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "data");
            Directory.CreateDirectory(dir);
            return dir;
        }
    }

    public static string FirstPageHtmlPath => Path.Combine(DataDir, "first_page.html");
    public static string FirstPageUrlPath => Path.Combine(DataDir, "first_page_url.txt");

    public BookScraper()
    {
        // Один HttpClient на всё время жизни с явным тайм-аутом и User-Agent
        _http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("StudentParser/1.0");
    }

    /// <summary>
    /// Загружает категории и книги с сайта (не менее 50 объектов).
    /// </summary>
    public async Task<List<Category>> ScrapeCatalogAsync(
        int maxCategories = 5,
        int maxPagesPerCategory = 2,
        int delayMs = 300)
    {
        var result = new List<Category>();
        var baseUri = new Uri(BaseUrl);

        Console.WriteLine($"Загрузка списка категорий с {BaseUrl}...");
        string mainHtml = await FetchHtmlAsync(baseUri);

        var mainDoc = new HtmlDocument();
        mainDoc.LoadHtml(mainHtml);

        // Ищем все ссылки категорий в левом меню
        var categoryNodes = mainDoc.DocumentNode
            .SelectNodes("//ul[@class='nav nav-list']/li/ul/li/a");

        if (categoryNodes is null || categoryNodes.Count == 0)
        {
            Console.WriteLine("Не удалось найти категории на главной странице.");
            return result;
        }

        bool firstPageSaved = false;
        int categoriesProcessed = 0;

        foreach (HtmlNode catNode in categoryNodes)
        {
            if (categoriesProcessed >= maxCategories)
                break;

            string href = catNode.GetAttributeValue("href", "");
            if (string.IsNullOrWhiteSpace(href))
                continue;

            var categoryUri = new Uri(baseUri, href);
            string fallbackName = HtmlEntity.DeEntitize(catNode.InnerText).Trim();

            var category = new Category
            {
                Name = fallbackName,
                Url = categoryUri.AbsoluteUri
            };

            Uri? currentPage = categoryUri;
            int pageNum = 0;

            while (currentPage is not null && pageNum < maxPagesPerCategory)
            {
                try
                {
                    await Task.Delay(delayMs); // Вежливая пауза между запросами
                    string pageHtml = await FetchHtmlAsync(currentPage);

                    // Сохраняем HTML самой первой страницы каталога на диск
                    if (!firstPageSaved)
                    {
                        await File.WriteAllTextAsync(FirstPageHtmlPath, pageHtml);
                        await File.WriteAllTextAsync(FirstPageUrlPath, currentPage.AbsoluteUri);
                        firstPageSaved = true;
                        Console.WriteLine($"Первая страница сохранена для офлайн-разбора: {FirstPageHtmlPath}");
                    }

                    var (parsedCategory, nextPage) = ParseCategoryPage(pageHtml, currentPage);

                    if (!string.IsNullOrWhiteSpace(parsedCategory.Name))
                        category.Name = parsedCategory.Name;

                    category.Books.AddRange(parsedCategory.Books);
                    Console.WriteLine($"  [{category.Name}] стр. {pageNum + 1}: найдено книг — {parsedCategory.Books.Count}");

                    currentPage = nextPage;
                    pageNum++;
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"  Ошибка HTTP на странице {currentPage}: {ex.Message} (пропускаем)");
                    break;
                }
                catch (TaskCanceledException)
                {
                    Console.WriteLine($"  Истёк тайм-аут при загрузке {currentPage} (пропускаем)");
                    break;
                }
            }

            if (category.Books.Count > 0)
            {
                result.Add(category);
                categoriesProcessed++;
            }
        }

        return result;
    }

    /// <summary>
    /// Разбирает ранее сохранённый HTML-файл первой страницы без выхода в сеть.
    /// </summary>
    public async Task<Category?> ParseSavedFirstPageAsync()
    {
        if (!File.Exists(FirstPageHtmlPath))
            return null;

        string html = await File.ReadAllTextAsync(FirstPageHtmlPath);

        string urlText = File.Exists(FirstPageUrlPath)
            ? (await File.ReadAllTextAsync(FirstPageUrlPath)).Trim()
            : BaseUrl;

        var pageUri = Uri.TryCreate(urlText, UriKind.Absolute, out var uri) ? uri : new Uri(BaseUrl);

        var (category, _) = ParseCategoryPage(html, pageUri);
        return category;
    }

    /// <summary>
    /// Чистый разбор HTML одной страницы категории (работает и для сети, и для локального файла).
    /// </summary>
    public (Category Category, Uri? NextPage) ParseCategoryPage(string html, Uri pageUri)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        string catName = HtmlEntity.DeEntitize(
            doc.DocumentNode.SelectSingleNode("//div[contains(@class,'page-header')]/h1")?.InnerText ?? "Unknown"
        ).Trim();

        var category = new Category
        {
            Name = catName,
            Url = pageUri.AbsoluteUri
        };

        var cards = doc.DocumentNode.SelectNodes("//article[@class='product_pod']");
        foreach (HtmlNode card in cards ?? Enumerable.Empty<HtmlNode>())
        {
            // Ошибка в одной карточке не должна ронять разбор всей страницы
            try
            {
                HtmlNode? linkNode = card.SelectSingleNode(".//h3/a");
                HtmlNode? priceNode = card.SelectSingleNode(".//p[@class='price_color']");
                HtmlNode? ratingNode = card.SelectSingleNode(".//p[contains(@class,'star-rating')]");
                HtmlNode? stockNode = card.SelectSingleNode(".//p[contains(@class,'instock')]");
                HtmlNode? imgNode = card.SelectSingleNode(".//div[@class='image_container']//img");

                // Если нет ключевых узлов — пропускаем неполную карточку
                if (linkNode is null || priceNode is null)
                    continue;

                string title = HtmlEntity.DeEntitize(linkNode.GetAttributeValue("title", "")).Trim();
                string relHref = linkNode.GetAttributeValue("href", "");
                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(relHref))
                    continue;

                // Превращаем относительную ссылку вида "../../../book/index.html" в абсолютную
                string bookUrl = new Uri(pageUri, relHref).AbsoluteUri;

                // Оставляем только цифры и точку, чтобы безопасно распарсить цену независимо от символа валюты
                string rawPrice = HtmlEntity.DeEntitize(priceNode.InnerText);
                string cleanPrice = new string(rawPrice.Where(c => char.IsDigit(c) || c == '.').ToArray());
                if (!double.TryParse(cleanPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out double price))
                    continue;

                // Достаём рейтинг из класса (например, "star-rating Four")
                int ratingInt = ParseRatingWord(ratingNode?.GetAttributeValue("class", "") ?? "");

                bool inStock = stockNode?.InnerText.Contains("In stock", StringComparison.OrdinalIgnoreCase) ?? false;

                string imgSrc = imgNode?.GetAttributeValue("src", "") ?? "";
                string imageUrl = string.IsNullOrWhiteSpace(imgSrc)
                    ? ""
                    : new Uri(pageUri, imgSrc).AbsoluteUri;

                category.Books.Add(new Book
                {
                    Title = title,
                    Url = bookUrl,
                    Price = price,
                    Rating = new StarRating(ratingInt),
                    InStock = inStock,
                    ImageUrl = imageUrl
                });
            }
            catch
            {
                // Пропускаем битую карточку и идём дальше
            }
        }

        // Проверяем наличие кнопки "next" для перехода на следующую страницу
        HtmlNode? nextNode = doc.DocumentNode.SelectSingleNode("//li[@class='next']/a");
        Uri? nextPage = nextNode is null
            ? null
            : new Uri(pageUri, nextNode.GetAttributeValue("href", ""));

        return (category, nextPage);
    }

    private async Task<string> FetchHtmlAsync(Uri uri)
    {
        using var response = await _http.GetAsync(uri);
        response.EnsureSuccessStatusCode(); // Выбросит HttpRequestException, если код не 2xx
        return await response.Content.ReadAsStringAsync();
    }

    private static int ParseRatingWord(string classAttr)
    {
        foreach (string part in classAttr.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            switch (part)
            {
                case "One": return 1;
                case "Two": return 2;
                case "Three": return 3;
                case "Four": return 4;
                case "Five": return 5;
            }
        }
        return 1; // Значение по умолчанию, если класс не распознан
    }

    public void Dispose() => _http.Dispose();
}