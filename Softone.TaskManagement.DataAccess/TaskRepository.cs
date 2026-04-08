using Microsoft.EntityFrameworkCore;
using Softone.TaskManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softone.TaskManagement.DataAccess
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TaskManagementDbContext _context;

        public TaskRepository(TaskManagementDbContext context)
        {
            _context = context;
        }

        public IQueryable<TaskEntity> GetAll()
        {
            return _context.Tasks.OrderBy(x => x.IsCompleted);
        }

        public TaskEntity GetById(int id)
        {
            return _context.Tasks.Find(id);
        }

        public TaskEntity Create(TaskEntity task)
        {
            using var transaction = _context.Database.BeginTransaction();

            task.CreatedAt = DateTime.UtcNow;
            task.UpdatedAt = DateTime.UtcNow;

            _context.Tasks.Add(task);
            _context.SaveChanges();

            transaction.Commit();

            return task;
        }

        public TaskEntity Update(int id, TaskEntity updatedTask)
        {
            var existingTask = _context.Tasks.Find(id);
            if (existingTask == null)
                throw new KeyNotFoundException($"Task with ID {id} was not found.");

            existingTask.Title = updatedTask.Title;
            existingTask.Description = updatedTask.Description;
            existingTask.IsCompleted = updatedTask.IsCompleted;
            existingTask.UpdatedAt = DateTime.UtcNow;

            _context.SaveChanges();

            return existingTask;
        }

        public bool Delete(int id)
        {
            var task = _context.Tasks.Find(id);

            if (task == null)
                throw new KeyNotFoundException($"Task with ID {id} not found.");

            _context.Tasks.Remove(task);

            int affectedRows = _context.SaveChanges();

            return affectedRows > 0;
        }
    }
}
