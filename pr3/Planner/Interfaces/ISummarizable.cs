public interface ISummarizable
{
    string GetSummary();

    void PrintSummary()
    {
        System.Console.WriteLine(GetSummary());
    }
}