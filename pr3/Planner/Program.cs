namespace Planner;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (true)
        {
            PrintMenu();
            Console.Write("Выберите пункт меню (0 — выход): ");
            string? input = Console.ReadLine();
            if (input is null or "0") return;
            if (!int.TryParse(input, out int choice) || choice is < 1 or > 10)
            {
                Console.WriteLine("Введите номер от 1 до 10 или 0 для выхода.");
                continue;
            }

            Console.WriteLine($"\nЗапуск проверки {choice}.");
            switch (choice)
            {
                case 1: RunMainScenario(); break;
                case 2: RunPropertyDemo(); break;
                case 3: RunInheritanceDemo(); break;
                case 4: RunInterfaceDemo(); break;
                case 5: RunCatalogDemo(); break;
                case 6: RunVarianceDemo(); break;
                case 7: RunEqualityDemo(); break;
                case 8: RunDurationDemo(); break;
                case 9: RunExtensionDemo(); break;
                case 10: RunRecordDemo(); break;
            }

            Console.WriteLine("\nНажмите Enter, чтобы вернуться к выбору проверки.");
            Console.ReadLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("\nПрактическая работа №3. Планировщик дел и поездок");
        Console.WriteLine("1 — основной сценарий приложения");
        Console.WriteLine("2 — 2.3.1: свойства и создание объектов");
        Console.WriteLine("3 — 2.3.2: наследование и полиморфизм");
        Console.WriteLine("4 — 2.3.3: интерфейсы");
        Console.WriteLine("5 — 2.3.4: Catalog<T> и индексаторы");
        Console.WriteLine("6 — 2.3.5: вариантность интерфейсов");
        Console.WriteLine("7 — 2.3.6: равенство и HashSet");
        Console.WriteLine("8 — 2.3.7: тип длительности и операторы");
        Console.WriteLine("9 — 2.3.8: расширения и partial");
        Console.WriteLine("10 — 2.3.9: record и анонимная сводка");
        Console.WriteLine("0 — выход");
    }

    private static void RunMainScenario()
    {
        Console.WriteLine("Планировщик помогает студенту вести список личных дел и поездок.");
        Console.WriteLine("Для каждого дела задаются срок, приоритет и оценка длительности.");
        Console.WriteLine("Пользователь отмечает начало или завершение задачи и получает сводку по списку.");
        Console.WriteLine("Данные хранятся в памяти только во время запуска программы.");
        Console.WriteLine("Правила: приоритет от 1 до 5, длительность от 0 до 1440 минут, завершённую задачу нельзя запустить снова.");

        Catalog<WorkItem> catalog = CreateCatalog(CreateBoard());
        ((PersonalTask)catalog["TASK-101"]!).Start();
        ((ICompletable)catalog["TASK-103"]!).Complete();
        Console.WriteLine("\nЗадачи в каталоге после запуска отчёта и завершения звонка:");
        foreach (WorkItem item in catalog) Console.WriteLine(item);
        foreach (var row in catalog.Select(x => new { x.Title, x.StateLabel, Effort = x.CalculateEffort() }))
            Console.WriteLine($"Сводка: {row.Title} — {row.StateLabel} — {row.Effort} мин.");
        // Ожидается: четыре задачи, две поездки, итоговая оценка времени — 405 минут.
        Console.WriteLine($"Общая оценка времени: {catalog.Sum(x => x.CalculateEffort())} минут (ожидается 405).");
    }

    private static void RunPropertyDemo()
    {
        Console.WriteLine("2.3.1 Свойства и создание объектов. Приоритет допустим в диапазоне 1–5.");
        PersonalTask task = new("TASK-201", "Подготовить отчёт", DateTime.Today.AddDays(2), "Вечером повторить план")
        {
            Priority = 4,
            DurationMinutes = 90
        };
        task.Priority = 5;
        task.DurationMinutes = 95;
        // Ожидается: допустимые значения сохраняются, а ошибки не меняют 5 и 95.
        Console.WriteLine($"Допустимые изменения: приоритет {task.Priority}, длительность {task.DurationMinutes} минут, дней до срока {task.RemainingDays}.");
        try { task.Priority = 9; }
        catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Приоритет отклонён; сохранилось {task.Priority}: {ex.Message}"); }
        try { task.DurationMinutes = 1441; }
        catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Длительность отклонена; сохранилось {task.DurationMinutes}: {ex.Message}"); }

        RequiredTitleExample required = new() { Id = "REQ-1", Title = "Пример required" };
        Console.WriteLine($"required заполнен при создании: {required.Id}, {required.Title}.");
        // RequiredTitleExample missing = new() { Id = "REQ-2" }; // CS9035: не задан required Title.
        // task.Title = "Другое название"; // init-свойство задают при создании объекта.
        ExplicitFieldExample ordinaryProperty = new() { Value = 5 };
        Console.WriteLine($"Свойство с объявленным вручную полем: {ordinaryProperty.Value}.");
    }

    private static void RunInheritanceDemo()
    {
        Console.WriteLine("2.3.2 Цикл вызывает CalculateEffort() и Start() для разных наследников.");
        PlannerBoard board = CreateBoard();
        // Ожидается: личные дела выводят напоминание, обе разновидности считают свою трудоёмкость.
        foreach (WorkItem item in board.Items)
        {
            item.Start();
            Console.WriteLine($"{item.Kind}; затраты {item.CalculateEffort()} мин.; состояние {item.StateLabel}.");
        }
        TripTask trip = (TripTask)board.Items.Single(x => x.Id == "TRIP-102");
        if (trip is TripTask selectedTrip) Console.WriteLine($"Pattern matching получил место назначения: {selectedTrip.Destination}.");

        PersonalTask hidden = new("TASK-205", "Проверка new", DateTime.Today, "Напоминание") { DurationMinutes = 1 };
        WorkItem throughBase = hidden;
        Console.WriteLine($"new: базовая ссылка — {throughBase.LabelForNewDemo()}; ссылка наследника — {hidden.LabelForNewDemo()}.");
        Console.WriteLine($"override через базовую ссылку выбрал: {throughBase.Kind}.");
    }

    private static void RunInterfaceDemo()
    {
        Console.WriteLine("2.3.3 ICompletable задаёт завершение, ISummarizable — краткую сводку.");
        PlannerBoard board = CreateBoard();
        PersonalTask personal = (PersonalTask)board.Items.Single(x => x.Id == "TASK-101");
        TripTask trip = (TripTask)board.Items.Single(x => x.Id == "TRIP-102");
        ICompletable completable = personal;
        // Ожидается: default-метод печатает сообщение; явный Complete меняет состояние через интерфейс.
        completable.PrintDefault();
        completable.Complete();
        ShowSummary(personal);
        ShowSummary(trip);
    }

    private static void RunCatalogDemo()
    {
        Console.WriteLine("2.3.4 В каталоге четыре задачи двух типов; повторный ID отклоняется.");
        Catalog<WorkItem> catalog = CreateCatalog(CreateBoard());
        // Ожидается: в каталоге четыре задачи, дубликат отклонён, ID не найден, индекс 99 вызывает исключение.
        string? foundById = catalog["TRIP-102"]?.Title;
        string? missingById = catalog["MISSING"]?.Title;
        Console.WriteLine($"По позиции [0]: {catalog[0].Title}.");
        Console.WriteLine($"По ID [TRIP-102]: {foundById ?? "не найден"}.");
        bool duplicateAdded = catalog.Add(new PersonalTask("TASK-101", "Повторный ID", DateTime.Today, "Нет"));
        Console.WriteLine($"Повторный ID добавлен: {duplicateAdded} (ожидается false).");
        Console.WriteLine($"Отсутствующий ID возвращает: {missingById ?? "null"}.");
        try { Console.WriteLine(catalog[99].Title); }
        catch (ArgumentOutOfRangeException) { Console.WriteLine("Отсутствующая позиция вызывает ArgumentOutOfRangeException."); }
        // Catalog<string> не компилируется: string не реализует IIdentifiable, требуемый where.
    }

    private static void RunVarianceDemo()
    {
        Console.WriteLine("2.3.5 ISource отдаёт объект, IHandler принимает его.");
        PersonalTask sample = (PersonalTask)CreateBoard().Items[0];
        ISource<PersonalTask> specificSource = new TaskSource<PersonalTask>(sample);
        ISource<WorkItem> generalSource = specificSource;
        WorkItem produced = generalSource.Get();
        IHandler<WorkItem> generalHandler = new WorkItemHandler();
        IHandler<PersonalTask> specificHandler = generalHandler;
        // Ожидается: ковариантный источник отдаёт задачу, контравариантный обработчик принимает личное дело.
        Console.WriteLine($"Ковариантный источник вернул: {produced.Title}.");
        specificHandler.Handle(specificSource.Get());
    }

    private static void RunEqualityDemo()
    {
        Console.WriteLine("2.3.6 CategoryCode равны, если совпадает код категории.");
        CategoryCode first = new("STUDY", "Учёба");
        CategoryCode equal = new("STUDY", "Другое название");
        CategoryCode different = new("TRIP", "Поездки");
        HashSet<CategoryCode> codes = [first, equal, different];
        // Ожидается: равные коды дают один элемент множества, разные — второй.
        Console.WriteLine($"Equals={first.Equals(equal)}; == {first == equal}; HashSet.Count={codes.Count} (ожидается 2).");
        Console.WriteLine($"Хеши равных совпали: {first.GetHashCode() == equal.GetHashCode()}; сравнение с null: {first == null}.");
    }

    private static void RunDurationDemo()
    {
        Console.WriteLine("2.3.7 Сложение объединяет затраты времени; предел одной задачи — сутки.");
        DurationMinutes preparation = (DurationMinutes)45;
        DurationMinutes travel = (DurationMinutes)30;
        DurationMinutes total = preparation + travel;
        int asNumber = total;
        // Ожидается: 45 + 30 = 75 минут; неверные значения и переполнение обработаны ниже.
        Console.WriteLine($"{preparation} + {travel} = {total}; больше? {preparation > travel}; implicit int={asNumber}.");
        Console.WriteLine($"Исходные значения не изменились: {preparation}, {travel}.");
        try { DurationMinutes invalid = (DurationMinutes)(-5); }
        catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Неверная длительность отклонена: {ex.Message}"); }
        try { DurationMinutes tooLong = (DurationMinutes)1440 + (DurationMinutes)1; }
        catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Сумма длиннее суток отклонена: {ex.Message}"); }
        try { int overflow = checked(int.MaxValue + int.Parse("1")); }
        catch (OverflowException ex) { Console.WriteLine($"checked обнаружил переполнение int: {ex.Message}"); }
    }

    private static void RunExtensionDemo()
    {
        Console.WriteLine("2.3.8 Классический метод расширения и свойство из extension-блока.");
        PlannerBoard board = CreateBoard();
        WorkItem task = board.Items[0];
        // Ожидается: методы расширения возвращают подпись и состояние срока; partial-свойство считает задачи.
        Console.WriteLine($"Подпись: {task.ToShortLabel()}.");
        Console.WriteLine($"Срок: {task.IsOverdue}; {board.BoardName}.");
        board.ShowWelcome();
    }

    private static void RunRecordDemo()
    {
        Console.WriteLine("2.3.9 Record сравнивается по данным; with создаёт копию.");
        SummaryFilter filter = new(TaskState.Planned, 2);
        SummaryFilter equalFilter = new(TaskState.Planned, 2);
        SummaryFilter changed = filter with { MinimumPriority = 4 };
        // Ожидается: фильтры с одинаковыми данными равны, with оставляет исходный порог равным 2.
        Console.WriteLine($"Равны по данным: {filter == equalFilter}; исходный порог {filter.MinimumPriority}, копия {changed.MinimumPriority}.");

        var summaries = CreateCatalog(CreateBoard())
            .Select(item => new { item.Title, item.StateLabel, Effort = item.CalculateEffort() });
        foreach (var summary in summaries) Console.WriteLine($"{summary.Title}: {summary.StateLabel}, {summary.Effort} мин.");
        Console.WriteLine("Анонимный тип подходит для временной сводки; WorkItem хранит постоянные данные и поведение.");
    }

    private static PlannerBoard CreateBoard()
    {
        PlannerBoard board = new();
        board.Add(new PersonalTask("TASK-101", "Подготовить отчёт", DateTime.Today.AddDays(2), "Вечером повторить план") { Priority = 4, DurationMinutes = 90 });
        board.Add(new TripTask("TRIP-102", "Поездка в университет", DateTime.Today.AddDays(5), "Великий Новгород") { Priority = 3, DurationMinutes = 120 });
        board.Add(new PersonalTask("TASK-103", "Позвонить преподавателю", DateTime.Today.AddDays(1), "После пары") { Priority = 2, DurationMinutes = 15 });
        board.Add(new TripTask("TRIP-104", "Сходить в музей", DateTime.Today.AddDays(7), "Музей истории") { Priority = 2, DurationMinutes = 60 });
        return board;
    }

    private static Catalog<WorkItem> CreateCatalog(PlannerBoard board)
    {
        Catalog<WorkItem> catalog = new();
        foreach (WorkItem item in board.Items) catalog.Add(item);
        return catalog;
    }

    private static void ShowSummary(ISummarizable item) => Console.WriteLine(item.Summary());
}
