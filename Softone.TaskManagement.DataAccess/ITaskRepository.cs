using Softone.TaskManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softone.TaskManagement.DataAccess
{
    public interface ITaskRepository
    {

        public IQueryable<TaskEntity> GetAll();
        public TaskEntity GetById(int id);
        public TaskEntity? Create(TaskEntity task);
        public TaskEntity? Update(int id, TaskEntity updatedTask);
        public bool Delete(int id);
    }
}
