using TaskManagementSystem_v01;

Console.WriteLine("Hello, World!");

var newTasks = new List<TaskItem>()
{
    new TaskItem(2,"Study","c# oop",DateTime.Now,true,Priortiy.Medium),
    new TaskItem(3,"Study","c# oop",DateTime.Now,true,Priortiy.Medium),
    new TaskItem(4,"Study","c# oop",DateTime.Now,true,Priortiy.Medium),
};
var taskManager = new TaskManager();

taskManager.AddTasks(newTasks);


var tasks = taskManager.GetAllTasks();

foreach (var item in tasks)
    System.Console.WriteLine(item);