using TaskManagement.Api.DTOs.Tasks;

namespace TaskManagement.Api.Services.Interfaces;

public interface ITaskService
{
    Task<List<TaskResponseDto>> GetByCriteriaAsync(
        long userId, TaskCriteriaDto criteria);

    Task<TaskResponseDto> GetByIdAsync(
        long userId, long id);

    Task<TaskResponseDto> AddAsync(
        long userId, CreateTaskDto dto);

    Task<TaskResponseDto> UpdateAsync(
        long userId, UpdateTaskDto dto);

    Task DeleteAsync(long userId, long id);
}