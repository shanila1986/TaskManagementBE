
/// Tasks API Controller
/// Handles CRUD operations for Task management.
/// Shanila Dilshan

using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Softone.TaskManagement.Models;
using Softone.TaskManagement.Services.Models;
using Softone.TaskManagement.Services.TaskManagementSystem;

namespace Softone.TaskManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;
        private readonly IMapper _mapper;

        /// <summary>
        /// Constructor to initialize dependencies (Service + AutoMapper)
        /// </summary>
        public TasksController(ITaskService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        /// <summary>
        /// Retrieve all tasks
        /// </summary>
        /// <returns>List of tasks</returns>
        [HttpGet]
        public ActionResult<ICollection<TaskResponseDto>> GetAll()
        {
            var allTaskList = _service.GetAllTasks();
            var mappingAllTaskList = _mapper.Map<ICollection<TaskResponseDto>>(allTaskList);
            return Ok(mappingAllTaskList);
        }

        /// <summary>
        /// Retrieve a specific task by ID
        /// </summary>
        /// <param name="id">Task ID</param>
        /// <returns>Task details</returns>
        [HttpGet("{id:int}")]
        public ActionResult<TaskResponseDto> GetById(int id)
        {
            var task = _service.GetTaskById(id);

            if (task == null)
                return NotFound(new { Message = $"Task with ID {id} was not found." });

            var response = _mapper.Map<TaskResponseDto>(task);
            return Ok(response);
        }

        /// <summary>
        /// Create a new task
        /// </summary>
        /// <param name="dto">Task creation data</param>
        /// <returns>Created task</returns>
        [HttpPost]
        public IActionResult Create([FromBody] TaskCreateDto dto)
        {
            if (!ModelState.IsValid)
                throw new ArgumentException("Invalid request data");

            var taskEntity = _mapper.Map<TaskEntity>(dto);

            var createdTask = _service.CreateTask(taskEntity);

            var response = _mapper.Map<TaskResponseDto>(createdTask);

            return Ok(response);
        }

        /// <summary>
        /// Update an existing task
        /// </summary>
        /// <param name="id">Task ID</param>
        /// <param name="dto">Updated task data</param>
        /// <returns>Updated task</returns>
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] TaskUpdateDto dto)
        {
            if (!ModelState.IsValid)
                throw new ArgumentException("Invalid request data");

            var taskEntity = _mapper.Map<TaskEntity>(dto);

            var updated = _service.UpdateTask(id, taskEntity);

            var response = _mapper.Map<TaskResponseDto>(updated);

            return Ok(response);
        }

        /// <summary>
        /// Delete a task by ID
        /// </summary>
        /// <param name="id">Task ID</param>
        /// <returns>Deletion result</returns>
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            _service.DeleteTask(id);

            return Ok(new { Message = "Task deleted successfully." });
        }

        [HttpGet("throw")]
        public IActionResult ThrowException()
        {
            throw new Exception("This is a test exception!");
        }

        [HttpGet("notfound")]
        public IActionResult ThrowNotFound()
        {
            throw new KeyNotFoundException("Test KeyNotFoundException!");
        }
    }
}
