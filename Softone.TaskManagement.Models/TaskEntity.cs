using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Softone.TaskManagement.Models
{
    
    [Table("Tasks")] // Table name in database
    public class TaskEntity
    {
       
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = null!;

        
        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public bool IsCompleted { get; set; } = false;

        
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

       
        public DateTime? UpdatedAt { get; set; }
    }
}
