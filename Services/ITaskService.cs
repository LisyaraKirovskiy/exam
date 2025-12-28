using exam.Data.Entities;

namespace exam.Services
{
    public interface ITaskService
    {
        public void AddNewTask(string taskTitle, string taskText, string taskImportance, DateTime doAtTime);
        public IList<TaskEntity> GetAllTasks();
        public void DeleteTask(int id);
        public void UpdateTask(int id, string taskTitle, string taskText, string importance);
    }
}
