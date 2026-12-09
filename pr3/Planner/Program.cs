namespace Planner;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Практическая работа №3. Планировщик задач и поездок");
        Console.WriteLine("Приложение помогает студенту планировать разовые дела и поездки, указывать сроки и приоритеты, отмечать выполнение и быстро видеть сводку. Данные хранятся в памяти. Назначение — не забывать о делах и понимать, сколько времени потребуется. Правила: название обязательно; приоритет от 1 до 5; длительность от 0 до 1440 минут; завершённую задачу нельзя запустить повторно.");

        PlannerBoard board = new();
        board.ShowWelcome();
        PersonalTask task = new(101, "Подготовить отчёт", DateTime.Today.AddDays(2), "Вечером повторить план") { Priority = 4, DurationMinutes = 90 };
        TripTask trip = new(102, "Поездка в университет", DateTime.Today.AddDays(5), "Великий Новгород") { Priority = 3, DurationMinutes = 120 };
        PersonalTask call = new(103, "Позвонить преподавателю", DateTime.Today.AddDays(1), "После пары") { Priority = 2, DurationMinutes = 15 };
        TripTask museum = new(104, "Сходить в музей", DateTime.Today.AddDays(7), "Музей истории") { Priority = 2, DurationMinutes = 60 };
        board.Add(task); board.Add(trip); board.Add(call); board.Add(museum);

        Console.WriteLine("\nИтоговый сценарий: коллекция, запуск одной задачи, сводка");
        task.Start();
        foreach (WorkItem item in board.Items) Console.WriteLine(item);
        var summaries = board.Items.Select(x => new { x.Title, x.StateLabel, Effort = x.CalculateEffort() });
        foreach (var row in summaries) Console.WriteLine($"Сводка: {row.Title} — {row.StateLabel} — {row.Effort} мин.");
        Console.WriteLine($"Итоговая оценка времени: {board.Items.Sum(x => x.CalculateEffort())} минут.");

        Console.WriteLine("\n2.3.1 Свойства и создание объектов");
        task.Priority = 5;
        Console.WriteLine($"Допустимая смена приоритета: {task.Priority}; вычисляемое свойство RemainingDays={task.RemainingDays}; поле DurationMinutes={task.DurationMinutes}.");
        try { task.Priority = 9; } catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Некорректное значение отвергнуто, состояние осталось {task.Priority}: {ex.Message}"); }
        // Если у Example есть required Title, строка new Example { Id = 1 } не скомпилируется: Title не задан.
        // Строка task.Title = "другое" не скомпилируется: init-свойство задают при создании объекта.
        ExplicitFieldExample explicitField = new() { Value = 5 };
        Console.WriteLine($"Обычное backing field свойство: {explicitField.Value}");

        Console.WriteLine("\n2.3.2 Наследование, override, abstract, virtual и pattern matching");
        foreach (WorkItem item in board.Items) Console.WriteLine($"{item.Kind}; трудоёмкость={item.CalculateEffort()}; состояние={item.StateLabel}");
        if (trip is TripTask specificTrip) Console.WriteLine($"Pattern matching достал место поездки: {specificTrip.Destination}");
        ((ICompletable)trip).Complete();
        try { trip.Start(); } catch (InvalidOperationException ex) { Console.WriteLine(ex.Message); }
        PersonalTask hidden = new(105, "Проверка new", DateTime.Today, "нет") { DurationMinutes = 1 };
        WorkItem asBase = hidden;
        Console.WriteLine($"new: базовая ссылка -> {asBase.LabelForNewDemo()}, ссылка наследника -> {hidden.LabelForNewDemo()}");
        Console.WriteLine($"override: вызов через базовый тип выбрал {asBase.Kind}");

        Console.WriteLine("\n2.3.3 Два интерфейса, явная реализация и default method");
        ICompletable completable = call;
        completable.PrintDefault();
        completable.Complete();
        ISummarizable summary = task;
        Console.WriteLine(summary.Summary());
        ShowSummary(task); ShowSummary(trip);

        Console.WriteLine("\n2.3.4 Обобщённый Catalog<T> и индексаторы");
        Catalog<WorkItem> catalog = new();
        foreach (WorkItem item in board.Items) catalog.Add(item);
        Console.WriteLine($"Индекс [0]: {catalog[0].Title}; поиск ID 102: {catalog[102, true]?.Title ?? "не найден"}");
        Console.WriteLine($"Дубликат ID 101 принят: {catalog.Add(new PersonalTask(101, "дубль", DateTime.Today, "нет"))}");
        Console.WriteLine($"Несуществующий ID: {catalog[999, true]?.Title ?? "null — не найден"}");
        try { Console.WriteLine(catalog[99].Title); } catch (ArgumentOutOfRangeException) { Console.WriteLine("Несуществующая позиция вызвала ArgumentOutOfRangeException."); }
        // Ограничение where запрещает Catalog<string>: string не реализует IIdentifiable.

        Console.WriteLine("\n2.3.5 Ковариантность out и контрвариантность in");
        ISource<PersonalTask> narrowSource = new TaskSource<PersonalTask>(task);
        ISource<WorkItem> broadSource = narrowSource;
        WorkItem produced = broadSource.Get();
        IHandler<WorkItem> broadHandler = new WorkItemHandler();
        IHandler<PersonalTask> narrowHandler = broadHandler;
        narrowHandler.Handle((PersonalTask)produced);

        Console.WriteLine("\n2.3.6 Равенство и HashSet");
        CategoryCode cat1 = new("STUDY", "Учёба"); CategoryCode cat2 = new("STUDY", "Другое имя"); CategoryCode cat3 = new("TRIP", "Поездки");
        HashSet<CategoryCode> codes = [cat1, cat2, cat3];
        Console.WriteLine($"Equals={cat1.Equals(cat2)}, == {cat1 == cat2}, количество в HashSet={codes.Count}, равные хеши={cat1.GetHashCode() == cat2.GetHashCode()}, null={cat1 == null}");

        Console.WriteLine("\n2.3.7 Тип длительности, операторы и преобразования");
        DurationMinutes first = (DurationMinutes)45; DurationMinutes second = (DurationMinutes)30;
        DurationMinutes total = first + second; int plainNumber = total;
        Console.WriteLine($"{first} + {second} = {total}; больше? {first > second}; implicit int={plainNumber}; операнды не изменились: {first}, {second}");
        try { DurationMinutes invalid = (DurationMinutes)(-5); } catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Неверная длительность отвергнута: {ex.Message}"); }
        try { DurationMinutes beyondDay = (DurationMinutes)1440 + (DurationMinutes)1; } catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Сумма вышла за допустимый диапазон длительности: {ex.Message}"); }
        try { int overflow = checked(int.MaxValue + int.Parse("1")); } catch (OverflowException ex) { Console.WriteLine($"Проверка checked обнаружила переполнение int: {ex.Message}"); }

        Console.WriteLine("\n2.3.8 Классический метод расширения, extension property и partial");
        Console.WriteLine(task.ToShortLabel());
        Console.WriteLine($"Задача {task.IsOverdue}; {board.BoardName}");

        Console.WriteLine("\n2.3.9 Record, with и анонимная сводка");
        SummaryFilter filter = new(TaskState.Planned, 2);
        SummaryFilter changed = filter with { MinimumPriority = 4 };
        Console.WriteLine($"Фильтр равен по данным: {filter == new SummaryFilter(TaskState.Planned, 2)}; исходный минимум={filter.MinimumPriority}; копия минимум={changed.MinimumPriority}");
    }

    private static void ShowSummary(ISummarizable item) => Console.WriteLine(item.Summary());
}
