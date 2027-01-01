using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Api.DTOs.Tasks;

public class UpdateTaskDto : CreateTaskDto
{
    [Range(typeof(long), "1", "9223372036854775807")]
    public long Id { get; set; }
}