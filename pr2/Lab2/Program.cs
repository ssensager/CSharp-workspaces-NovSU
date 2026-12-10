using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Text;

internal static class Program
{
    private static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        while (true)
        {
            Console.WriteLine("\nПрактическая работа №2. Вариант 2");
            Console.WriteLine("Выберите задание для запуска:");
            Console.WriteLine("1 — Два потока: минимум и максимум");
            Console.WriteLine("2 — Источники данных и WhenAny/WhenAll");
            Console.WriteLine("3 — Ошибки и отмена группы задач");
            Console.WriteLine("4 — Mutex и общий файл журнала");
            Console.WriteLine("5 — ConcurrentQueue и общая статистика");
            Console.WriteLine("6 — Parallel.For по строкам матрицы");
            Console.WriteLine("7 — Асинхронный поток температур");
            Console.WriteLine("8 — ValueTask и TaskCompletionSource");
            Console.WriteLine("9 — ConfigureAwait и чтение файла");
            Console.WriteLine("0 — Выход");
            Console.Write("Номер задания: ");

            string? input = Console.ReadLine();
            if (input == null || input == "0") return;
            if (!int.TryParse(input, out int choice) || choice < 1 || choice > 9)
            {
                Console.WriteLine("Введите номер от 1 до 9 или 0 для выхода.");
                continue;
            }

                switch (choice)
            {
                case 1: Task1TwoThreads(); break;
                case 2: await Task2SourcesAsync(); break;
                case 3: await Task3ErrorsAndCancellationAsync(); break;
                case 4: Task4MutexJournal(); break;
                case 5: await Task5ConcurrentQueueAsync(); break;
                case 6: Task6ParallelMatrix(); break;
                case 7: await Task7AsyncStreamAsync(); break;
                case 8: await Task8ValueTaskAndSignalAsync(); break;
                case 9: await Task9ConfigureAwaitAsync(); break;
            }

            Console.WriteLine("\nНажмите Enter, чтобы вернуться к выбору задания.");
            Console.ReadLine();
        }
    }

    private static void Task1TwoThreads()
    {
        int[] values = [3, 8, 1, 6, 4];
        int min = 0, max = 0;
        Thread minimumThread = new(() =>
        {
            Console.WriteLine("Поток минимума начал работу");
            int local = values[0];
            foreach (int value in values) if (value < local) local = value;
            min = local;
            Thread.Sleep(100);
            Console.WriteLine("Поток минимума закончил работу");
        });
        Thread maximumThread = new(() =>
        {
            Console.WriteLine("Поток максимума начал работу");
            int local = values[0];
            foreach (int value in values) if (value > local) local = value;
            max = local;
            Thread.Sleep(100);
            Console.WriteLine("Поток максимума закончил работу");
        });
        minimumThread.Start();
        maximumThread.Start();
        // Join ждёт завершения потока, чтобы прочитать его результат.
        minimumThread.Join();
        maximumThread.Join();
        Console.WriteLine($"Минимум={min}, максимум={max}");
    }

    private static async Task Task2SourcesAsync()
    {
        Task<int[]> a = LoadScoresAsync([60, 70], 300);
        Task<int[]> b = LoadScoresAsync([80, 90], 100);
        Task<int[]> c = LoadScoresAsync([100, 80], 200);
        Task<int[]> firstTask = await Task.WhenAny(a, b, c);
        Console.WriteLine($"Первым пришёл набор: [{string.Join(", ", await firstTask)}]");
        int[][] all = await Task.WhenAll(a, b, c);
        int[] scores = all.SelectMany(x => x).ToArray();
        (double average, int atLeast80) = await Task.Run(() => (scores.Average(), scores.Count(x => x >= 80)));
        Console.WriteLine($"Все баллы: {string.Join(", ", scores)}; среднее={average:F0}; оценок >= 80: {atLeast80}");
    }
    private static async Task<int[]> LoadScoresAsync(int[] scores, int delayMs)
    {
        await Task.Delay(delayMs);
        return scores;
    }

    private static async Task Task3ErrorsAndCancellationAsync()
    {
        int[] divisors = [5, 0, 4];
        await RunDivisionGroupAsync(divisors, "Без отмены", cancelImmediately: false, cancelAfter: false);
        await RunDivisionGroupAsync(divisors, "Токен отменён до запуска", cancelImmediately: true, cancelAfter: false);
        await RunDivisionGroupAsync(divisors, "CancelAfter(50)", cancelImmediately: false, cancelAfter: true);
    }
    private static async Task RunDivisionGroupAsync(int[] divisors, string label, bool cancelImmediately, bool cancelAfter)
    {
        using CancellationTokenSource cts = new();
        if (cancelImmediately) cts.Cancel();
        if (cancelAfter) cts.CancelAfter(50);
        Task<int>[] jobs = divisors.Select(d => DivideAfterDelayAsync(d, cts.Token)).ToArray();
        Task<int[]> allJobs = Task.WhenAll(jobs);
        try { await allJobs; }
        catch (DivideByZeroException)
        {
            Console.WriteLine($"{label}: деление на ноль.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"{label}: операции отменены.");
        }
        for (int i = 0; i < jobs.Length; i++)
        {
            Task<int> job = jobs[i];
            Console.Write($"100/{divisors[i]}: {job.Status}");
            if (job.Status == TaskStatus.RanToCompletion)
            {
                Console.Write($", результат {job.Result}");
            }
            Console.WriteLine();
        }

        // await выбрасывает одну ошибку, а WhenAll хранит все ошибки группы.
        if (allJobs.Exception != null)
        {
            foreach (Exception error in allJobs.Exception.InnerExceptions)
            {
                Console.WriteLine(error.Message);
            }
        }
    }
    private static async Task<int> DivideAfterDelayAsync(int divisor, CancellationToken token)
    {
        await Task.Delay(100, token);
        return 100 / divisor;
    }

    private static void Task4MutexJournal()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "журнал_задание4.txt");
        File.WriteAllText(path, "");
        using Mutex mutex = new();
        Task[] writers = Enumerable.Range(1, 5).Select(worker => Task.Run(() =>
        {
            for (int record = 1; record <= 3; record++)
            {
                mutex.WaitOne();
                try
                {
                    Thread.Sleep(30);
                    File.AppendAllText(path, $"Задача {worker}: запись {record}{Environment.NewLine}", Encoding.UTF8);
                }
                finally { mutex.ReleaseMutex(); }
            }
        })).ToArray();
        Task.WaitAll(writers);
        string[] lines = File.ReadAllLines(path, Encoding.UTF8);
        Console.WriteLine($"Файл содержит {lines.Length} строк:");
        foreach (string line in lines) Console.WriteLine($"  {line}");
    }

    private static async Task Task5ConcurrentQueueAsync()
    {
        ConcurrentQueue<int> queue = new(Enumerable.Range(1, 100));
        ConcurrentDictionary<string, int> categories = new();
        int processed = 0;
        Task[] workers = Enumerable.Range(0, 3).Select(_ => Task.Run(() =>
        {
            while (queue.TryDequeue(out int value))
            {
                string key = value < 50 ? "Меньше 50" : "50 и больше";
                categories.AddOrUpdate(key, 1, (_, old) => old + 1);
                Interlocked.Increment(ref processed);
            }
        })).ToArray();
        await Task.WhenAll(workers);
        Console.WriteLine($"Обработано: {processed}");
        foreach (var item in categories.OrderBy(x => x.Key)) Console.WriteLine($"{item.Key}: {item.Value}");
    }

    private static void Task6ParallelMatrix()
    {
        int[][] matrix = [[1, 2, 3], [4, 5, 6], [7, 8, 9]];
        long[] sequential = new long[matrix.Length];
        for (int i = 0; i < matrix.Length; i++) sequential[i] = matrix[i].Sum(x => (long)x);
        long[] parallel = new long[matrix.Length];
        Parallel.For(0, matrix.Length, i => parallel[i] = matrix[i].Sum(x => (long)x));
        long total = 0;
        Parallel.ForEach(parallel, value => Interlocked.Add(ref total, value));
        Console.WriteLine($"Обычный цикл: [{string.Join(", ", sequential)}]");
        Console.WriteLine($"Parallel.For: [{string.Join(", ", parallel)}]; массивы совпали: {sequential.SequenceEqual(parallel)}; сумма={total}");
    }

    private static async Task Task7AsyncStreamAsync()
    {
        double sum = 0;
        int count = 0;
        await foreach (int temperature in TemperaturesAsync())
        {
            sum += temperature;
            count++;
            Console.WriteLine($"Получено {temperature}; среднее сейчас {sum / count:F2}");
        }
        Console.WriteLine($"Полный проход: среднее {sum / count:F0}");

        sum = 0;
        count = 0;
        await foreach (int temperature in TemperaturesAsync())
        {
            sum += temperature;
            count++;
            if (count == 3) break;
        }
        Console.WriteLine($"После break на третьем значении: {sum / count:F2}");

        sum = 0;
        count = 0;
        using CancellationTokenSource cts = new();
        cts.CancelAfter(250);
        try
        {
            await foreach (int temperature in TemperaturesAsync().WithCancellation(cts.Token))
            {
                sum += temperature;
                count++;
                Console.WriteLine($"Накапливаем поток: среднее {sum / count:F2}");
            }
        }
        catch (OperationCanceledException) { Console.WriteLine($"Источник отменён; получено {count}, среднее {(count == 0 ? "данных нет" : (sum / count).ToString("F2"))}"); }
    }
    // EnumeratorCancellation передаёт токен из WithCancellation в генератор.
    private static async IAsyncEnumerable<int> TemperaturesAsync([EnumeratorCancellation] CancellationToken token = default)
    {
        foreach (int value in new[] { 18, 21, 19, 25, 22 })
        {
            await Task.Delay(100, token);
            yield return value;
        }
    }

    private static async Task Task8ValueTaskAndSignalAsync()
    {
        string immediate = await GetTextAsync(1); // Каждый ValueTask ожидаем ровно один раз.
        string delayed = await GetTextAsync(2);
        await FinishAsync();
        Console.WriteLine($"Готовое значение: {immediate}; после задержки: {delayed}; ValueTask без результата завершён.");

        TaskCompletionSource<string> source = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Thread worker = new(() => { Thread.Sleep(100); source.TrySetResult("Привет от отдельного потока"); });
        worker.Start();
        string message = await source.Task;
        worker.Join();
        Console.WriteLine($"TaskCompletionSource передал: {message}");
    }
    private static ValueTask<string> GetTextAsync(int id) => id == 1 ? ValueTask.FromResult("готовая строка") : new ValueTask<string>(LoadTextAsync());
    private static async Task<string> LoadTextAsync() { await Task.Delay(100); return "строка после ожидания"; }
    private static ValueTask FinishAsync() => ValueTask.CompletedTask;

    private static async Task Task9ConfigureAwaitAsync()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "данные_задание9.txt");
        await File.WriteAllTextAsync(path, "  C#  ");
        Console.WriteLine("Операция ConfigureAwait(true):");
        string keptContext = await ReadAndTrimAsync(path, capture: true);
        Console.WriteLine($"Результат: «{keptContext}»");
        Console.WriteLine("Операция ConfigureAwait(false):");
        string freeContext = await ReadAndTrimAsync(path, capture: false);
        Console.WriteLine($"Результат: «{freeContext}»");
        Console.WriteLine("В консольном приложении SynchronizationContext обычно null; ConfigureAwait задаёт поведение только этого await.");
    }
    private static async Task<string> ReadAndTrimAsync(string path, bool capture)
    {
        LogThread("до чтения");
        string text = await File.ReadAllTextAsync(path).ConfigureAwait(capture);
        LogThread("после чтения");
        return text.Trim();
    }
    private static void LogThread(string stage) => Console.WriteLine($"  {stage}: поток {Environment.CurrentManagedThreadId}, контекст {SynchronizationContext.Current?.GetType().Name ?? "null"}");
}
