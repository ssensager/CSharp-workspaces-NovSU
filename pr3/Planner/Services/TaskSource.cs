public class TaskSource : ISource<PersonalTask>
{
    public PersonalTask Get()
    {
        return new PersonalTask(
            "TASK-001",
            "Купить продукты",
            DateTime.Today
        );
    }
}