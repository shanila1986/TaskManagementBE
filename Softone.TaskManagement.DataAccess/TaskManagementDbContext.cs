using Microsoft.EntityFrameworkCore;
using Softone.TaskManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softone.TaskManagement.DataAccess
{
    public class TaskManagementDbContext : DbContext
    {
        public TaskManagementDbContext(DbContextOptions<TaskManagementDbContext> options)
            : base(options)
        {
        }

       
        public DbSet<TaskEntity> Tasks { get; set; } = null!;
        public DbSet<User> Users { get; set; }
    }

}
