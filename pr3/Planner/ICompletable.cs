namespace Planner;

public interface ICompletable
{
    void Complete();

    void PrintDefault() => Console.WriteLine("Стандартное сообщение интерфейса: объект поддерживает завершение.");
}
