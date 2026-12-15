namespace Planner;

public interface ISource<out T>
{
    T Get();
}
