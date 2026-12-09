namespace Planner;

public interface IHandler<in T>
{
    void Handle(T value);
}
