using Softone.TaskManagement.Models;
using Softone.TaskManagement.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softone.TaskManagement.Services.TaskManagementSystem
{
    public interface ITaskService
    {
        IQueryable<TaskEntity> GetAllTasks();
        TaskEntity GetTaskById(int id);
        TaskEntity CreateTask(TaskEntity task);
        TaskEntity UpdateTask(int id, TaskEntity task);
        bool DeleteTask(int id);
    }
}
