class Program
{
    static void Main()
    {
        RunPropertyDemo();
        RunInheritanceDemo();
        RunInterfaceDemo();
        RunCatalogDemo();
        RunVarianceDemo();
        RunEqualityDemo();
        RunOperatorsDemo();
        RunExtensionDemo();
        RunRecordDemo();
        RunMainScenario();
    }

    static void RunPropertyDemo()
    {
        Console.WriteLine("=== 2.3.1. Свойства ===");

        WorkItem task = new PersonalTask(
            "TASK-001",
            "Сделать лабораторную",
            DateTime.Today.AddDays(2)
        )
        {
            Priority = 3,
            DurationMinutes = 60
        };

        // Проверка недопустимых значений
        try
        {
            task.Priority = 10;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }

        try
        {
            task.DurationMinutes = -30;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }

        // Вывод состояния объекта
        Console.WriteLine($"ID: {task.Id}");
        Console.WriteLine($"Название: {task.Title}");
        Console.WriteLine($"Срок: {task.DueDate}");
        Console.WriteLine($"Приоритет: {task.Priority}");
        Console.WriteLine($"Длительность: {task.DurationMinutes}");

        // Вычисляемое свойство
        task.DurationMinutes = 90;

        Console.WriteLine($"Минуты: {task.DurationMinutes}");
        Console.WriteLine($"Часы: {task.DurationHours}");

        // Изменение статуса
        Console.WriteLine(task.State);

        task.Start();
        Console.WriteLine(task.State);

        task.Complete();
        Console.WriteLine(task.State);

        try
        {
            task.Start();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }

        // Демонстрация required
        RequiredTitleExample example = new RequiredTitleExample()
        {
            Title = "Купить продукты"
        };

        Console.WriteLine(example.Title);

        // Демонстрация явного поля
        ExplicitFieldExample explicitExample = new ExplicitFieldExample();

        explicitExample.DurationMinutes = 60;

        Console.WriteLine(explicitExample.DurationMinutes);

        // task.Id = "TASK-002";
        // CS8852: изменение init-свойства.

        // RequiredTitleExample invalid = new RequiredTitleExample();
        // CS9035: обязательное свойство не задано.

    }

    static void RunInheritanceDemo()
    {
        Console.WriteLine("\n=== 2.3.2. Наследование ===");

        PersonalTask personal = new PersonalTask(
            "TASK-001",
            "Купить продукты",
            DateTime.Today
        )
        {
            Reminder = "После работы"
        };

        TripTask trip = new TripTask(
            "TASK-002",
            "Поездка",
            DateTime.Today.AddDays(5)
        )
        {
            Destination = "Москва"
        };

        List<WorkItem> tasks = new List<WorkItem>();

        tasks.Add(personal);
        tasks.Add(trip);

        foreach (WorkItem item in tasks)
        {
            Console.WriteLine(item.GetTaskType());
            Console.WriteLine(item.GetDescription());

            if (item is TripTask tripTask)
            {
                Console.WriteLine(tripTask.Destination);
            }
        }

        Console.WriteLine("\n=== Скрытие методов ===");

        Child child = new Child();
        Parent parent = child;

        child.Show();
        parent.Show();
    }

    static void RunInterfaceDemo()
    {
        System.Console.WriteLine("\n=== 2.3.3. Интерфейсы ===");

        PersonalTask personal = new PersonalTask(
            "TASK-001",
            "Купить продукты",
            DateTime.Today
        );

        TripTask trip = new TripTask(
            "TASK-002",
            "Поездка",
            DateTime.Today.AddDays(5)
        )
        {
            Destination = "Москва"
        };

        ShowSummary(personal);
        ShowSummary(trip);

        ICompletable completable = personal;
        completable.Complete();

        ISummarizable summary = personal;
        System.Console.WriteLine(summary.GetSummary());

        summary.PrintSummary();
    }

    static void RunCatalogDemo()
    {
        System.Console.WriteLine("\n=== 2.3.4 Контейнер ===");

        Catalog<WorkItem> catalog = new Catalog<WorkItem>();

        PersonalTask task1 = new PersonalTask(
            "TASK-001", "Купить продукты", DateTime.Today
        );

        PersonalTask task2 = new PersonalTask(
            "TASK-002", "Сделать лабораторную", DateTime.Today
        );

        TripTask task3 = new TripTask(
            "TASK-003", "Поездка в Москву", DateTime.Today
        );

        TripTask task4 = new TripTask(
            "TASK-004", "Поездка в СПб", DateTime.Today
        );

        catalog.Add(task1);
        catalog.Add(task2);
        catalog.Add(task3);
        catalog.Add(task4);

        foreach (WorkItem item in catalog)
        {
            System.Console.WriteLine($"{item.Id}: {item.Title}");
        }

        System.Console.WriteLine(catalog[0].Title);

        System.Console.WriteLine(catalog["TASK-003"]?.Title);

        System.Console.WriteLine($"Добавлен дубликат: {catalog.Add(task1)}");

        if (catalog["TASK-999"] == null)
        {
            System.Console.WriteLine("Задача не найдена");
        }

        try
        {
            System.Console.WriteLine(catalog[100].Title);
        }
        catch (ArgumentOutOfRangeException)
        {
            System.Console.WriteLine("Неверный индекс");
        }

        // Catalog<int> invalid = new Catalog<int>();
        // CS0315: int не соответствует ограничению where.
    }

    static void RunVarianceDemo()
    {
        System.Console.WriteLine("\n=== 2.3.5 Вариантность ===");

        ISource<PersonalTask> personalSource = new TaskSource();
        ISource<WorkItem> workSource = personalSource;

        WorkItem task = workSource.Get();

        System.Console.WriteLine(task.Title);

        IHandler<WorkItem> workHandler = new TaskHandler();
        IHandler<PersonalTask> personalHander = workHandler;

        PersonalTask personal = personalSource.Get();

        personalHander.Handle(personal);
    }

    static void RunEqualityDemo()
    {
        System.Console.WriteLine("\n=== 2.3.6 Равенство ===");

        CategoryCode a = new CategoryCode("PERSONAL");
        CategoryCode b = new CategoryCode("PERSONAL");
        CategoryCode c = new CategoryCode("TRIP");

        System.Console.WriteLine(a.Equals(b));
        System.Console.WriteLine(a.Equals((object)b));
        System.Console.WriteLine(a == b);
        System.Console.WriteLine(a == c);
        System.Console.WriteLine(a != c);

        System.Console.WriteLine(a == null);
        System.Console.WriteLine(a.Equals(null));

        System.Console.WriteLine(a.GetHashCode() == b.GetHashCode());

        HashSet<CategoryCode> categories = new HashSet<CategoryCode>();

        categories.Add(a);
        categories.Add(b);
        categories.Add(c);

        System.Console.WriteLine(categories.Count);

        WorkItem task = new PersonalTask(
            "TASK-001",
            "Купить продукты",
            DateTime.Today
        );

        System.Console.WriteLine(task);
    }

    static void RunOperatorsDemo()
    {
        Console.WriteLine("\n=== 2.3.7 Операторы ===");

        DurationMinutes a = new DurationMinutes(60);
        DurationMinutes b = new DurationMinutes(90);

        // Сложение
        DurationMinutes sum = a + b;

        Console.WriteLine(sum.Value); // 150

        // Исходные значения не изменились
        Console.WriteLine(a.Value); // 60
        Console.WriteLine(b.Value); // 90

        // Сравнение
        Console.WriteLine(a > b); // False
        Console.WriteLine(a < b); // True

        // Неявное преобразование
        int minutes = sum;
        Console.WriteLine(minutes); // 150

        // Явное преобразование
        DurationMinutes duration = (DurationMinutes)120;
        Console.WriteLine(duration.Value); // 120

        // Недопустимое значение
        try
        {
            DurationMinutes invalid = (DurationMinutes)(-10);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Недопустимая длительность");
        }

        // Превышение допустимой длительности
        try
        {
            DurationMinutes first = new DurationMinutes(1000);
            DurationMinutes second = new DurationMinutes(500);

            DurationMinutes invalid = first + second;
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Превышена максимальная длительность");
        }
    }

    static void RunExtensionDemo()
    {
        Console.WriteLine("\n=== 2.3.8 Расширения и partial ===");

        WorkItem task = new PersonalTask(
            "TASK-001",
            "Купить продукты",
            DateTime.Today
        );

        task.Priority = 5;

        // Метод расширения
        Console.WriteLine(task.IsCompleted()); // False

        task.Complete();

        Console.WriteLine(task.IsCompleted()); // True

        // Свойство расширения
        Console.WriteLine(task.IsHighPriority); // True

        // Partial-класс
        PlannerBoard board = new PlannerBoard();

        board.Tasks.Add(task);

        Console.WriteLine(board.DisplayText);

        board.PrintTasks();
    }

    static void RunRecordDemo()
    {
        System.Console.WriteLine("\n=== 2.3.9 Record и анонимные типы");

        SummaryFilter a = new SummaryFilter(TaskState.Created, 1);
        SummaryFilter b = new SummaryFilter(TaskState.Created, 1);

        System.Console.WriteLine(a == b);

        SummaryFilter c = a with { MinPriority = 4 };

        System.Console.WriteLine(a.MinPriority);
        System.Console.WriteLine(c.MinPriority);
        System.Console.WriteLine(a == c);

        Catalog<WorkItem> catalog = new Catalog<WorkItem>();

        catalog.Add(new PersonalTask(
            "TASK-001", "Купить продукты", DateTime.Today)
        {
            DurationMinutes = 30
        });

        catalog.Add(new PersonalTask(
            "TASK-002", "Сделать лабораторную", DateTime.Today)
        {
            DurationMinutes = 120
        });

        catalog.Add(new TripTask(
            "TASK-003", "Поездка в Москву", DateTime.Today)
        {
            DurationMinutes = 480
        });

        catalog.Add(new TripTask(
            "TASK-004", "Поездка в Петербург", DateTime.Today)
        {
            DurationMinutes = 180
        });

        var summary = catalog.Select(task => new
        {
            Title = task.Title,
            State = task.State,
            Hours = task.DurationMinutes / 60.0
        });

        foreach (var item in summary)
        {
            System.Console.WriteLine($"{item.Title} | {item.State} | {item.Hours} ч.");
        }
    }

    static void RunMainScenario()
    {
        Console.WriteLine("\n=== ПЛАНИРОВЩИК ДЕЛ И ПОЕЗДОК ===");

        PlannerBoard board = new PlannerBoard();

        PersonalTask task1 = new PersonalTask(
            "TASK-001", "Купить продукты", DateTime.Today)
        {
            Priority = 2,
            DurationMinutes = 30,
            Reminder = "После работы"
        };

        PersonalTask task2 = new PersonalTask(
            "TASK-002", "Сделать лабораторную", DateTime.Today)
        {
            Priority = 5,
            DurationMinutes = 120
        };

        TripTask task3 = new TripTask(
            "TASK-003", "Поездка в Москву", DateTime.Today.AddDays(1))
        {
            Priority = 4,
            DurationMinutes = 480,
            Destination = "Москва"
        };

        TripTask task4 = new TripTask(
            "TASK-004", "Поездка в Петербург", DateTime.Today.AddDays(2))
        {
            Priority = 3,
            DurationMinutes = 180,
            Destination = "Санкт-Петербург"
        };

        board.Tasks.Add(task1);
        board.Tasks.Add(task2);
        board.Tasks.Add(task3);
        board.Tasks.Add(task4);

        task1.Complete();
        task2.Start();

        Console.WriteLine(board.DisplayText);
        board.PrintTasks();

        int totalMinutes = 0;
        int totalTasks = 0;
        int completedTasks = 0;

        foreach (WorkItem task in board.Tasks)
        {
            totalMinutes += task.DurationMinutes;
            totalTasks++;

            if (task.IsCompleted())
            {
                completedTasks++;
            }
        }

        Console.WriteLine($"Всего задач: {totalTasks}");
        Console.WriteLine($"Завершено: {completedTasks}");
        Console.WriteLine($"Общая длительность: {totalMinutes} мин.");
        Console.WriteLine($"Общая длительность: {totalMinutes / 60.0} ч.");
    }

    static void ShowSummary(ISummarizable item)
    {
        System.Console.WriteLine(item.GetSummary());
    }
}