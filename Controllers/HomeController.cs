using exam.Data.Entities;
using exam.Services;
using Microsoft.AspNetCore.Mvc;

namespace exam.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITaskService _taskService;
        public HomeController(ITaskService taskService)
        {
            _taskService = taskService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            IList<TaskEntity> tasks = _taskService.GetAllTasks();
            return View(tasks);
        }
        [HttpPost]
        public IActionResult AddTask([FromForm]string taskTitle,[FromForm] string taskText, [FromForm] string importance, [FromForm]DateTime doAtTime)
        {
            if (taskTitle == null || importance == null)
                return BadRequest("taskText || importance in HomeController = NULL!");

            _taskService.AddNewTask(taskTitle,taskText, importance,doAtTime);
            IList<TaskEntity> tasks = _taskService.GetAllTasks();
            
            return RedirectToAction(nameof(Index), tasks);
        }


        [HttpPost]
        public IActionResult ProcessForm([FromForm]int id, [FromForm] string taskTitleCard, [FromForm] string taskTextCard, [FromForm]string importanceCard, [FromForm]string chosedButton)
        {
            switch (chosedButton)
            {
                case "Delete":
                    {
                        _taskService.DeleteTask(id);
                        return RedirectToAction(nameof(Index));
                    }
                case "Update":
                    {
                        _taskService.UpdateTask(id,taskTitleCard,taskTextCard,importanceCard);
                        return RedirectToAction(nameof(Index));
                    }
            }
            return RedirectToAction(nameof(Index));
        }
        
    }
}
