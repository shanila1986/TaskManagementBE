using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Softone.TaskManagement.Models;
using Softone.TaskManagement.Services.Models;

namespace Softone.TaskManagement.Services.Mapping
{
    public class TaskMappingProfile : Profile
    {
        public TaskMappingProfile()
        {
            // DTO -> Entity
            CreateMap<TaskCreateDto, TaskEntity>();
            CreateMap<TaskUpdateDto, TaskEntity>();

            // Entity -> DTO
            CreateMap<TaskEntity, TaskResponseDto>();
        }

    }
}
