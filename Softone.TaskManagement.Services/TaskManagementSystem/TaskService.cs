using Softone.TaskManagement.DataAccess;
using Softone.TaskManagement.Models;
using Softone.TaskManagement.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softone.TaskManagement.Services.TaskManagementSystem
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;

        public TaskService(ITaskRepository repo)
        {
            _repo = repo;
        }

        public IQueryable<TaskEntity> GetAllTasks()
        {
            return _repo.GetAll();
        }

        public TaskEntity GetTaskById(int id)
        {
            return _repo.GetById(id);
        }

        public TaskEntity CreateTask(TaskEntity task)
        {
            return _repo.Create(task);
        }

        public TaskEntity UpdateTask(int id, TaskEntity task)
        {
            return _repo.Update(id, task);
        }

        public bool DeleteTask(int id)
        {
            return _repo.Delete(id);
        }
    }
}


