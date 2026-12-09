using System.Globalization;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Лабораторная работа №1. Товары и LINQ");

        // Задания 1–2: описываем товар и заполняем его проверенными данными.
        Console.WriteLine("\nЗадание 1. Модель Product с данными товара.");
        Console.WriteLine("Задание 2. Заполнение объекта из консоли с проверкой.");
        Product entered = CreateProduct();
        // Задания 3–4: выводим карточку товара через ToString() из Main().
        Console.WriteLine("Задание 3. Полное представление объекта через ToString():");
        Console.WriteLine("Задание 4. Объект создан и выведен из Main():");
        Console.WriteLine(entered);

        // Задания 6–7: создаём случайный товар и выдаём товары по одному.
        Console.WriteLine("\nЗадание 6. Случайный товар:");
        Console.WriteLine(CreateRandomProduct());
        Console.WriteLine("\nЗадание 7. Первые три товара бесконечного генератора:");
        foreach (Product product in GenerateProducts().Take(3)) Console.WriteLine(product);

        // Задание 8: меняем список — добавляем, вставляем и удаляем товар.
        Console.WriteLine("\nЗадание 8. Список товаров и три операции изменения:");
        List<Product> products = GenerateProducts().Take(8).ToList();
        products.Add(CreateRandomProduct());
        products.Insert(1, CreateRandomProduct());
        products.RemoveAt(products.Count - 1);
        Console.WriteLine($"После операций в списке {products.Count} товаров.");

        // Задания 9–10: делим товары на два множества и сравниваем их состав.
        Console.WriteLine("\nЗадания 9–10. HashSet и операции над множествами:");
        HashSet<Product> expensive = products.Where(p => p.Price >= 50_000).ToHashSet();
        HashSet<Product> popular = products.Where(p => p.Quantity >= 40).ToHashSet();
        Console.WriteLine($"Дорогие: {expensive.Count}; популярные: {popular.Count}");
        Console.WriteLine($"Объединение: {expensive.Union(popular).Count()}; пересечение: {expensive.Intersect(popular).Count()}; только дорогие: {expensive.Except(popular).Count()}");

        // Задание 11: Stack хранит цены по порядку; Pop отменяет последнее изменение.
        Console.WriteLine("\nЗадание 11. История цены и отмена последнего изменения:");
        Product tracked = products[0];
        Dictionary<Product, Stack<decimal>> priceHistory = new() { [tracked] = new Stack<decimal>() };
        priceHistory[tracked].Push(tracked.Price);
        tracked.Price += 100;
        priceHistory[tracked].Push(tracked.Price);
        tracked.Price += 200;
        priceHistory[tracked].Push(tracked.Price);
        Console.WriteLine($"Цена до отмены: {tracked.Price:F2}");
        priceHistory[tracked].Pop();
        tracked.Price = priceHistory[tracked].Peek();
        Console.WriteLine($"Цена после Pop: {tracked.Price:F2}");

        // Задания 12–14: строим дерево товаров и обходим его в ширину и глубину.
        Console.WriteLine("\nЗадания 12–14. Иерархия и обходы в ширину/глубину:");
        Product root = CreateRandomProduct();
        Product childA = CreateRandomProduct();
        Product childB = CreateRandomProduct();
        Product grandchild = CreateRandomProduct();
        root.AddChild(childA); root.AddChild(childB); childA.AddChild(grandchild);
        Console.WriteLine("В ширину:");
        foreach (Product p in TraverseBreadthFirst(root)) Console.WriteLine($"  {p.Name}");
        Console.WriteLine("В глубину:");
        foreach (Product p in TraverseDepthFirst(root)) Console.WriteLine($"  {p.Name}");

        // Задания 15–16: считаем сводку и показываем обязательные методы LINQ.
        Console.WriteLine("\nЗадания 15–16. Статистика и LINQ:");
        Console.WriteLine($"Всего: {products.Count}; новейший: {products.MaxBy(p => p.CreatedAt)!.CreatedAt:dd.MM.yyyy}; старейший: {products.MinBy(p => p.CreatedAt)!.CreatedAt:dd.MM.yyyy}; сумма остатков: {products.Sum(p => p.Quantity)}");
        Console.WriteLine($"Where цена > 0: {products.Where(p => p.Price > 0).Count()}; OrderBy/ThenBy: {string.Join(", ", products.OrderBy(p => p.Category).ThenBy(p => p.Name).Take(3).Select(p => p.Name))}");
        Console.WriteLine($"Select названий: {string.Join(", ", products.Select(p => p.Name).Take(3))}; Distinct категории: {string.Join(", ", products.Select(p => p.Category).Distinct())}");
        Console.WriteLine($"First цена > 0: {products.First(p => p.Price > 0).Name}; Single введённый товар: {products.Append(entered).Single(p => ReferenceEquals(p, entered)).Name}");
        Console.WriteLine($"Count={products.Count}; Min цена={products.Min(p => p.Price):F2}; Max цена={products.Max(p => p.Price):F2}; Average цена={products.Average(p => p.Price):F2}; Sum остатков={products.Sum(p => p.Quantity)}");
        foreach (var group in products.GroupBy(p => p.Category))
            Console.WriteLine($"Группа {group.Key}: {group.Count()} шт.; цена min/max/avg = {group.Min(p => p.Price):F2}/{group.Max(p => p.Price):F2}/{group.Average(p => p.Price):F2}; товары: {string.Join(", ", group.Select(p => p.Name))}");

        // Задания 17–20: запускаем запросы для оценок, покупателей и покупок.
        Console.WriteLine("\nЗадания 17–20. Предметные LINQ-запросы:");
        RunSchoolGradesExample();
        RunStoreStreetExample();
        RunDiscountPurchasesExample();
        RunBirthYearPurchasesExample();
    }

    private static Product CreateProduct()
    {
        Product p = new();
        p.Name = ReadText("Название товара: ");
        p.Id = ReadInt("ID (целое положительное число): ", min: 1);
        p.Quantity = ReadInt("Количество (неотрицательное): ", min: 0);
        p.Price = ReadDecimal("Цена (неотрицательная): ", min: 0);
        p.CreatedAt = ReadDate("Дата создания (дд.мм.гггг): ");
        Console.WriteLine("Категории: Electronics, Food, Clothing, Furniture, Other");
        while (true)
        {
            Console.Write("Категория: ");
            if (Enum.TryParse(Console.ReadLine(), true, out ProductCategory category) && Enum.IsDefined(category)) { p.Category = category; break; }
            Console.WriteLine("Такой категории нет. Повторите ввод.");
        }
        Console.Write("Теги через запятую: ");
        p.Tags = (Console.ReadLine() ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return p;
    }

    private static string ReadText(string prompt) { Console.Write(prompt); return Console.ReadLine() ?? ""; }
    private static int ReadInt(string prompt, int min) { while (true) { Console.Write(prompt); if (int.TryParse(Console.ReadLine(), out int n) && n >= min) return n; Console.WriteLine($"Введите целое число не меньше {min}."); } }
    private static decimal ReadDecimal(string prompt, decimal min) { while (true) { Console.Write(prompt); if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal n) && n >= min) return n; Console.WriteLine("Введите корректное неотрицательное число."); } }
    private static DateTime ReadDate(string prompt) { while (true) { Console.Write(prompt); if (DateTime.TryParse(Console.ReadLine(), CultureInfo.CurrentCulture, out DateTime d)) return d; Console.WriteLine("Введите дату, например 09.12.2026."); } }

    private static Product CreateRandomProduct()
    {
        Random r = Random.Shared;
        string[] names = ["Смартфон", "Ноутбук", "Монитор", "Клавиатура", "Наушники", "Стол", "Кресло", "Куртка", "Хлеб", "Молоко"];
        string[] tags = ["Новинка", "Популярное", "Скидка", "Премиум", "Бюджетное"];
        ProductCategory[] categories = Enum.GetValues<ProductCategory>();
        return new Product { Id = r.Next(1, 1_000_000), Name = names[r.Next(names.Length)], Price = r.Next(100, 100_001), Quantity = r.Next(1, 101), CreatedAt = DateTime.Today.AddDays(-r.Next(0, 366)), Category = categories[r.Next(categories.Length)], Tags = [tags[r.Next(tags.Length)]] };
    }

    // IEnumerable<T> задаёт последовательность для перебора. yield return отдаёт
    // элемент и сохраняет место, чтобы продолжить метод при следующем запросе.
    private static IEnumerable<Product> GenerateProducts() { while (true) yield return CreateRandomProduct(); }

    private static IEnumerable<Product> TraverseBreadthFirst(Product root)
    {
        Queue<Product> queue = new(); queue.Enqueue(root);
        while (queue.Count > 0) { Product current = queue.Dequeue(); yield return current; foreach (Product child in current.Children) queue.Enqueue(child); }
    }
    private static IEnumerable<Product> TraverseDepthFirst(Product node)
    {
        yield return node;
        foreach (Product child in node.Children) foreach (Product nested in TraverseDepthFirst(child)) yield return nested;
    }

    private static void RunSchoolGradesExample()
    {
        List<Grade> data = [new(5, 9, "Иванов", "И.И.", "Алгебра"), new(5, 9, "Иванов", "И.И.", "Геометрия"), new(5, 9, "Иванов", "И.И.", "Информатика"), new(4, 9, "Петрова", "А.А.", "Алгебра"), new(5, 9, "Петрова", "А.А.", "Геометрия"), new(5, 9, "Петрова", "А.А.", "Информатика"), new(5, 10, "Сидоров", "П.П.", "Алгебра"), new(5, 10, "Сидоров", "П.П.", "Геометрия"), new(5, 10, "Сидоров", "П.П.", "Информатика")];
        var eligible = data.GroupBy(x => new { x.Class, x.LastName, x.Initials }).Where(g => g.All(x => x.Mark >= 4)).Select(g => new { g.Key.Class, g.Key.LastName, g.Key.Initials, Fives = g.Count(x => x.Mark == 5) }).Where(x => x.Fives > 0).ToList();
        var winners = eligible.GroupBy(x => x.Class).SelectMany(g => { int max = g.Max(x => x.Fives); return g.Where(x => x.Fives == max); }).OrderBy(x => x.Class).ThenBy(x => x.LastName).ThenBy(x => x.Initials).ToList();
        string text = winners.Count == 0 ? "Требуемые учащиеся не найдены" : string.Join(Environment.NewLine, winners.Select(x => $"{x.Class} класс, {x.LastName} {x.Initials}: {x.Fives} пятёрок"));
        Console.WriteLine(text); File.WriteAllText("Результат_задание17.txt", text);
    }
    private static void RunStoreStreetExample()
    {
        List<Customer> customers = [new(1990, 1, "Лесная"), new(1985, 2, "Лесная"), new(2000, 3, "Морская")];
        List<Discount> discounts = [new(1, "Север", 5), new(1, "Юг", 10), new(2, "Север", 0), new(3, "Север", 7)];
        var rows = from c in customers join d in discounts on c.Id equals d.CustomerId where d.Percent > 0 group c by new { d.Store, c.Street } into g orderby g.Key.Store, g.Key.Street select new { g.Key.Store, g.Key.Street, Count = g.Select(x => x.Id).Distinct().Count() };
        foreach (var row in rows) Console.WriteLine($"{row.Store}, улица {row.Street}: {row.Count}");
    }
    private static void RunDiscountPurchasesExample()
    {
        List<Discount> discounts = [new(1, "Север", 10), new(2, "Север", 0)];
        List<ItemPrice> prices = [new("A1", 199.99m, "Север"), new("A2", 250m, "Север")];
        List<Purchase> purchases = [new("A1", 1, "Север"), new("A2", 1, "Север"), new("A1", 2, "Север")];
        var rows = from p in purchases join d in discounts on new { p.CustomerId, p.Store } equals new { d.CustomerId, d.Store } join item in prices on new { p.Article, p.Store } equals new { item.Article, item.Store } where d.Percent > 0 group (p, d, item) by new { p.CustomerId, p.Store } into g orderby g.Key.CustomerId, g.Key.Store select new { g.Key.CustomerId, g.Key.Store, Discount = g.Sum(x => decimal.Floor(x.item.Price * x.d.Percent / 100m)) };
        foreach (var row in rows) Console.WriteLine($"Покупатель {row.CustomerId}, {row.Store}: скидка {row.Discount:F0} руб.");
    }
    private static void RunBirthYearPurchasesExample()
    {
        List<Customer> customers = [new(1990, 1, "Лесная"), new(2000, 2, "Морская")];
        List<Discount> discounts = [new(1, "Север", 10)];
        List<ItemPrice> prices = [new("A1", 199.99m, "Север"), new("A2", 250m, "Север")];
        List<Purchase> purchases = [new("A1", 1, "Север"), new("A2", 2, "Север")];
        var rows = from p in purchases join item in prices on new { p.Article, p.Store } equals new { item.Article, item.Store } join c in customers on p.CustomerId equals c.Id join d in discounts on new { p.CustomerId, p.Store } equals new { d.CustomerId, d.Store } into ds from d in ds.DefaultIfEmpty() group (item, d) by new { c.BirthYear, p.Store } into g orderby g.Key.BirthYear, g.Key.Store select new { g.Key.BirthYear, g.Key.Store, Total = g.Sum(x => x.item.Price - (x.d is null ? 0m : decimal.Floor(x.item.Price * x.d.Percent / 100m))) };
        foreach (var row in rows) Console.WriteLine($"{row.BirthYear}, {row.Store}: {row.Total:F2} руб.");
    }
}

internal sealed record Grade(int Mark, int Class, string LastName, string Initials, string Subject);
internal sealed record Customer(int BirthYear, int Id, string Street);
internal sealed record Discount(int CustomerId, string Store, decimal Percent);
internal sealed record ItemPrice(string Article, decimal Price, string Store);
internal sealed record Purchase(string Article, int CustomerId, string Store);
