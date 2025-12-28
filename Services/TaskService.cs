using exam.Data;
using exam.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace exam.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _databaseContext;

        public TaskService(ApplicationDbContext databaseContext) 
        {
            _databaseContext = databaseContext;
        }

        public void AddNewTask(string taskTitle, string taskText, string taskImportance,DateTime doAtTime)
        {
            TaskEntity task = new TaskEntity()
            {
                TaskTitle=taskTitle,
                TaskText = taskText,
                Importance = taskImportance,
                DoAtTime = doAtTime
                
            };
            _databaseContext.Tasks.Add(task);
            _databaseContext.SaveChanges();
        }

        public IList<TaskEntity> GetAllTasks()
        {
            return _databaseContext.Tasks.OrderByDescending(t => t.Id).ToList();
        }

        public void DeleteTask(int id)
        {
            TaskEntity? task = _databaseContext.Tasks.Find(id);
            if (task != null)
            {
                _databaseContext.Tasks.Remove(task);
                _databaseContext.SaveChanges();
            }
        }

        public void UpdateTask(int id,string taskTitle,string taskText,string importance)
        {
            TaskEntity? task = _databaseContext.Tasks.Find(id);
            if (task != null)
            {
                task.TaskTitle = taskTitle;
                task.TaskText = taskText;
                task.Importance = importance;
                _databaseContext.SaveChanges();
            }
        }
    }
}
