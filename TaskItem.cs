namespace  TaskManagementSystem_v01;

public enum Priortiy
{
    Low = 1,
    Medium = 2,
    Hard = 3
}

public class TaskItem
{
    public TaskItem(int id, string title, string description,
                DateTime dueDate, bool isComplete, Priortiy priority)
{
    ID = id;
    Title = title;
    Discription = description;
    DueDate = dueDate;
    IsComplete = isComplete;
    Priortiy = priority;
}

    public int ID { get; set; }
    public string Title { get; set; }
    public string Discription{ get; set; }
    public DateTime DueDate { get; set; }
    public bool IsComplete { get; set; }
    public Priortiy Priortiy { get; set; }

    public override string ToString()
    {
        return $"{ID} {Title} {Discription} {DueDate} {IsComplete} {Priortiy} ";
    }
}