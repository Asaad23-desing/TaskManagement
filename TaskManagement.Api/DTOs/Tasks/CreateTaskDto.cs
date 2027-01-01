using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Api.DTOs.Tasks;

public class CreateTaskDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public DateTime? FromDate { get; set; }

    [Required]
    public DateTime? ToDate { get; set; }

    [Range(typeof(long), "1", "9223372036854775807")]
    public long StatusId { get; set; }
}