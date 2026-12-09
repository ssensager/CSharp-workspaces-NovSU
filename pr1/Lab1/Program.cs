using System.Globalization;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Lab1Session session = new();
        while (true)
        {
            PrintMenu();
            Console.Write("Номер задания (0 — выход): ");
            string? input = Console.ReadLine();
            if (input is null or "0") return;
            if (!int.TryParse(input, out int taskNumber))
            {
                Console.WriteLine("Введите номер задания из меню.");
                continue;
            }

            bool knownTask = RunTask(taskNumber, session);
            if (!knownTask)
            {
                Console.WriteLine(taskNumber == 5
                    ? "В методичке первой лабораторной задания 5 нет."
                    : "Такого задания нет в меню.");
                continue;
            }

            Console.WriteLine("\nНажмите Enter, чтобы вернуться к выбору задания.");
            Console.ReadLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("\nЛабораторная работа №1. Выберите одно задание:");
        Console.WriteLine("1 — модель товара; 2 — ввод товара; 3 — ToString; 4 — вызов из Main");
        Console.WriteLine("6 — случайный товар; 7 — IEnumerable и генератор; 8 — List");
        Console.WriteLine("9 — два HashSet; 10 — операции над множествами; 11 — история цены");
        Console.WriteLine("12 — дерево; 13 — обход в ширину; 14 — обход в глубину; 15 — статистика дерева");
        Console.WriteLine("16 — LINQ; 17 — оценки; 18 — скидки по улице; 19 — скидки на покупки; 20 — покупки по году рождения");
        Console.WriteLine("Задания 5 в методичке нет.");
    }

    private static bool RunTask(int number, Lab1Session session)
    {
        if (number is not (1 or 2 or 3 or 4 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 14 or 15 or 16 or 17 or 18 or 19 or 20)) return false;
        Console.WriteLine($"\nЗапуск задания {number}.");
        switch (number)
        {
            case 1: RunTask1(); break;
            case 2: RunTask2(); break;
            case 3: RunTask3(); break;
            case 4: RunTask4(); break;
            case 6: RunTask6(); break;
            case 7: RunTask7(); break;
            case 8: RunTask8(session); break;
            case 9: RunTask9(session); break;
            case 10: RunTask10(session); break;
            case 11: RunTask11(); break;
            case 12: RunTask12(session); break;
            case 13: RunTask13(session); break;
            case 14: RunTask14(session); break;
            case 15: RunTask15(session); break;
            case 16: RunTask16(session); break;
            case 17: RunSchoolGradesExample(); break;
            case 18: RunStoreStreetExample(); break;
            case 19: RunDiscountPurchasesExample(); break;
            case 20: RunBirthYearPurchasesExample(); break;
            default: return false;
        }
        return true;
    }

    private static void RunTask1()
    {
        Console.WriteLine("Задание 1. Карточка Product содержит числа, дату, строки, категорию и массив тегов.");
        Console.WriteLine(CreateExampleProduct());
    }

    private static void RunTask2()
    {
        Console.WriteLine("Задание 2. Метод получает данные из консоли и возвращает заполненный Product.");
        Product product = CreateProduct();
        Console.WriteLine($"Создан товар с ID {product.Id}.");
    }

    private static void RunTask3()
    {
        Console.WriteLine("Задание 3. ToString() возвращает полное представление товара.");
        Console.WriteLine(CreateExampleProduct().ToString());
    }

    private static void RunTask4()
    {
        Console.WriteLine("Задание 4. Main получает товар через CreateProduct() и выводит его.");
        Product product = CreateProduct();
        Console.WriteLine(product);
    }

    private static void RunTask6() => Console.WriteLine(CreateRandomProduct());

    private static void RunTask7()
    {
        foreach (Product product in GenerateProducts().Take(3)) Console.WriteLine(product);
    }

    private static void RunTask8(Lab1Session session)
    {
        session.Products = GenerateProducts().Take(8).ToList();
        session.Products.Add(CreateRandomProduct());
        session.Products.Insert(1, CreateRandomProduct());
        session.Products.RemoveAt(0);
        Console.WriteLine($"После Add, Insert и RemoveAt в списке {session.Products.Count} товаров:");
        foreach (Product product in session.Products) Console.WriteLine(product);
    }

    private static void RunTask9(Lab1Session session)
    {
        if (session.Products is null) { Console.WriteLine("Сначала выполните задание 8: список нужен для построения HashSet."); return; }
        session.Expensive = session.Products.Where(p => p.Price >= 50_000).ToHashSet();
        session.Popular = session.Products.Where(p => p.Quantity >= 40).ToHashSet();
        PrintProductSet("Цена от 50 000", session.Expensive);
        PrintProductSet("Остаток не меньше 40", session.Popular);
    }

    private static void RunTask10(Lab1Session session)
    {
        if (session.Expensive is null || session.Popular is null) { Console.WriteLine("Сначала выполните задание 9: требуются оба HashSet."); return; }
        PrintProductSet("Объединение", session.Expensive.Union(session.Popular));
        PrintProductSet("Пересечение", session.Expensive.Intersect(session.Popular));
        PrintProductSet("Разность: дорогие без популярных", session.Expensive.Except(session.Popular));
    }

    private static void RunTask11()
    {
        Product tracked = CreateExampleProduct();
        Dictionary<Product, Stack<decimal>> history = new() { [tracked] = new Stack<decimal>() };
        history[tracked].Push(tracked.Price);
        tracked.Price += 100;
        history[tracked].Push(tracked.Price);
        tracked.Price += 200;
        history[tracked].Push(tracked.Price);
        Console.WriteLine($"Текущая цена: {tracked.Price:F2}");
        history[tracked].Pop();
        tracked.Price = history[tracked].Peek();
        Console.WriteLine($"После отмены последнего изменения: {tracked.Price:F2}");
    }

    private static void RunTask12(Lab1Session session)
    {
        Product root = CreateExampleProduct();
        Product childA = CreateExampleProduct(2, "Клавиатура");
        Product childB = CreateExampleProduct(3, "Мышь");
        Product grandchild = CreateExampleProduct(4, "Беспроводная мышь");
        root.AddChild(childA);
        root.AddChild(childB);
        childA.AddChild(grandchild);
        session.TreeRoot = root;
        Console.WriteLine($"Корень: {root.Name}; дети: {string.Join(", ", root.Children.Select(x => x.Name))}");
        Console.WriteLine($"Родитель {grandchild.Name}: {grandchild.Parent?.Name}");
    }

    private static void RunTask13(Lab1Session session)
    {
        if (session.TreeRoot is null) { Console.WriteLine("Сначала выполните задание 12: оно создаёт дерево."); return; }
        foreach (Product product in TraverseBreadthFirst(session.TreeRoot)) Console.WriteLine(product);
    }

    private static void RunTask14(Lab1Session session)
    {
        if (session.TreeRoot is null) { Console.WriteLine("Сначала выполните задание 12: оно создаёт дерево."); return; }
        session.DepthFirstItems = TraverseDepthFirst(session.TreeRoot).ToList();
        foreach (Product product in session.DepthFirstItems) Console.WriteLine(product);
    }

    private static void RunTask15(Lab1Session session)
    {
        if (session.DepthFirstItems is null) { Console.WriteLine("Сначала выполните задание 14: оно создаёт последовательность обхода в глубину."); return; }
        List<Product> treeItems = session.DepthFirstItems;
        Product latest = treeItems.MaxBy(p => p.CreatedAt)!;
        Product earliest = treeItems.MinBy(p => p.CreatedAt)!;
        Console.WriteLine($"Объектов: {treeItems.Count}");
        Console.WriteLine($"Максимальная дата: {latest.CreatedAt:dd.MM.yyyy} ({latest.Name})");
        Console.WriteLine($"Минимальная дата: {earliest.CreatedAt:dd.MM.yyyy} ({earliest.Name})");
        Console.WriteLine($"Сумма количеств: {treeItems.Sum(p => p.Quantity)}");
    }

    private static void RunTask16(Lab1Session session)
    {
        if (session.Products is null) { Console.WriteLine("Сначала выполните задание 8: запросы LINQ используют его коллекцию товаров."); return; }
        List<Product> products = session.Products;
        Product selected = products[2];
        Console.WriteLine($"Where: {string.Join(", ", products.Where(p => p.Price >= 10_000).Select(p => p.Name))}");
        Console.WriteLine($"OrderBy/ThenBy: {string.Join(", ", products.OrderBy(p => p.Category).ThenBy(p => p.Name).Select(p => p.Name))}");
        Console.WriteLine($"Select: {string.Join(", ", products.Select(p => p.Name))}");
        Console.WriteLine($"Distinct: {string.Join(", ", products.Select(p => p.Category).Distinct())}");
        Console.WriteLine($"First: {products.First(p => p.Quantity > 0).Name}; Single: {products.Single(p => ReferenceEquals(p, selected)).Name}");
        Console.WriteLine($"Count={products.Count}; Min={products.Min(p => p.Price):F2}; Max={products.Max(p => p.Price):F2}; Average={products.Average(p => p.Price):F2}; Sum={products.Sum(p => p.Quantity)}");
        foreach (var group in products.GroupBy(p => p.Category))
            Console.WriteLine($"Группа {group.Key}: объектов {group.Count()}, цена min/max/средняя {group.Min(p => p.Price):F2}/{group.Max(p => p.Price):F2}/{group.Average(p => p.Price):F2}; товары: {string.Join(", ", group.Select(p => p.Name))}");
    }

    private static Product CreateExampleProduct(int id = 1, string name = "Ноутбук") => new()
    {
        Id = id, Name = name, Price = 75_000m, Quantity = 12,
        CreatedAt = new DateTime(2026, 9, id), Category = ProductCategory.Electronics,
        Tags = ["Учебный пример", "В наличии"]
    };

    private static void PrintProductSet(string title, IEnumerable<Product> products)
    {
        Product[] items = products.ToArray();
        Console.WriteLine($"{title} ({items.Length}):");
        foreach (Product product in items) Console.WriteLine($"  {product.Name}, ID {product.Id}, {product.Price:F2} руб., остаток {product.Quantity}");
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
        var rows = (from p in purchases join d in discounts on new { p.CustomerId, p.Store } equals new { d.CustomerId, d.Store } join item in prices on new { p.Article, p.Store } equals new { item.Article, item.Store } where d.Percent > 0 group (p, d, item) by new { p.CustomerId, p.Store } into g orderby g.Key.CustomerId, g.Key.Store select new { g.Key.CustomerId, g.Key.Store, Discount = g.Sum(x => decimal.Floor(x.item.Price * x.d.Percent / 100m)) }).ToList();
        string result = rows.Count == 0
            ? "Требуемые данные не найдены"
            : string.Join(Environment.NewLine, rows.Select(row => $"Покупатель {row.CustomerId}, {row.Store}: скидка {row.Discount:F0} руб."));
        Console.WriteLine(result);
        File.WriteAllText("Результат_задание19.txt", result);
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

    private sealed class Lab1Session
    {
        public List<Product>? Products { get; set; }
        public HashSet<Product>? Expensive { get; set; }
        public HashSet<Product>? Popular { get; set; }
        public Product? TreeRoot { get; set; }
        public List<Product>? DepthFirstItems { get; set; }
    }
}

internal sealed record Grade(int Mark, int Class, string LastName, string Initials, string Subject);
internal sealed record Customer(int BirthYear, int Id, string Street);
internal sealed record Discount(int CustomerId, string Store, decimal Percent);
internal sealed record ItemPrice(string Article, decimal Price, string Store);
internal sealed record Purchase(string Article, int CustomerId, string Store);
