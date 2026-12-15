public class Parent
{
    public void Show()
    {
        System.Console.WriteLine("Родитель");
    }
}

public class Child : Parent
{
    public new void Show()
    {
        System.Console.WriteLine("Наследник");
    }
}