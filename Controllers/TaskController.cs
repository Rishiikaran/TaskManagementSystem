using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public IActionResult GetAllTasks()
        {
            return Ok(_taskService.GetAllTasks());
        }

        [HttpGet("{id}")]
        public IActionResult GetTaskById(int id)
        {
            var task = _taskService.GetTaskById(id);

            if (task == null)
                return NotFound("Task not found.");

            return Ok(task);
        }

        [HttpGet("search")]
        public IActionResult SearchTasks(string name)
        {
            return Ok(_taskService.SearchTasks(name));
        }

        [HttpPost]
        public IActionResult AddTask(CreateTaskItemDto dto)
        {
            var result = _taskService.AddTask(dto);

            if (!result.Success)
                return BadRequest(result);

            return StatusCode(201, result);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTask(
            int id,
            UpdateTaskItemDto dto)
        {
            var result = _taskService.UpdateTask(id, dto);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPut("{id}/status")]
        public IActionResult ChangeStatus(
            int id,
            ChangeStatusDto dto)
        {
            var result = _taskService.ChangeStatus(id, dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
            var result = _taskService.DeleteTask(id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
    }
}
