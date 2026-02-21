
namespace TaskManagementSystem_v01;

public class TaskManager
{
    public List<TaskItem> TaskItems { get; private set; } = [];

    public void AddTask(TaskItem item)
    => TaskItems.Add(item);

    public void AddTasks(IEnumerable<TaskItem> items)
    => TaskItems.AddRange(items);


    public void RemoveTask(int id)
    {
        var item = TaskItems.FirstOrDefault(x => x.ID == id);
        if (item != null)
            TaskItems.Remove(item);
    }
    public IEnumerable<TaskItem> GetAllTasks()
     => TaskItems.OrderBy(x => x.ID);

    public IEnumerable<TaskItem> GetCompletedTasks()
     => TaskItems.Where(x => x.IsComplete);

    public TaskItem? GetTaskByTitle(string name)
    => TaskItems.FirstOrDefault(x => x.Title.Contains(name));

}