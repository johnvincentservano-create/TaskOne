using System;

namespace TaskMaster
{

    struct TaskPriority
    {
        public int Level;
    }


    class UserTask
    {
        public string Title;
        public TaskPriority Priority;
    }

    class Program
    {
        static void Main(string[] args)
        {

            TaskPriority taskPriority;
            taskPriority.Level = 1;


            UserTask userTask = new UserTask();
            userTask.Title = "Complete Programming Assignment";
            userTask.Priority = taskPriority;

            Console.WriteLine("Task Title: " + userTask.Title);
            Console.WriteLine("Task Priority Level: " + userTask.Priority.Level);
        }
    }
}
