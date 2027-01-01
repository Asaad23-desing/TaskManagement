using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.DTOs.Tasks;
using TaskManagement.Api.Exceptions;
using TaskManagement.Api.Models;
using TaskManagement.Api.Services.Interfaces;

namespace TaskManagement.Api.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskResponseDto>> GetByCriteriaAsync(
        long userId,
        TaskCriteriaDto criteria)
    {
        var query = _context.Tasks
            .AsNoTracking()
            .Include(x => x.Status)
            .Where(x => x.UserId == userId);

        if (!string.IsNullOrWhiteSpace(criteria.Title))
        {
            var title = criteria.Title.Trim();

            query = query.Where(
                x => x.Title.Contains(title));
        }

        if (criteria.StatusId.HasValue)
        {
            query = query.Where(
                x => x.StatusId == criteria.StatusId.Value);
        }

        var tasks = await query
            .OrderByDescending(x => x.Id)
            .ToListAsync();

        return tasks.Select(MapToDto).ToList();
    }

    public async Task<TaskResponseDto> GetByIdAsync(
        long userId, long id)
    {
        var task = await GetOwnedTaskAsync(userId, id);

        return MapToDto(task);
    }

    public async Task<TaskResponseDto> AddAsync(
        long userId,
        CreateTaskDto dto)
    {
        ValidateTask(dto);

        var status = await GetValidStatusAsync(dto.StatusId);

        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description,
            FromDate = dto.FromDate!.Value,
            ToDate = dto.ToDate!.Value,
            StatusId = status.Id,
            Status = status,
            UserId = userId
        };

        _context.Tasks.Add(task);

        await _context.SaveChangesAsync();

        return MapToDto(task);
    }

    public async Task<TaskResponseDto> UpdateAsync(
        long userId,
        UpdateTaskDto dto)
    {
        var task = await GetOwnedTaskAsync(userId, dto.Id);

        ValidateTask(dto);

        var status = await GetValidStatusAsync(dto.StatusId);

        task.Title = dto.Title.Trim();
        task.Description = dto.Description;
        task.FromDate = dto.FromDate!.Value;
        task.ToDate = dto.ToDate!.Value;
        task.StatusId = status.Id;
        task.Status = status;

        await _context.SaveChangesAsync();

        return MapToDto(task);
    }

    public async Task DeleteAsync(long userId, long id)
    {
        var task = await GetOwnedTaskAsync(userId, id);

        _context.Tasks.Remove(task);

        await _context.SaveChangesAsync();
    }

    private async Task<TaskItem> GetOwnedTaskAsync(
        long userId,
        long id)
    {
        var task = await _context.Tasks
            .Include(x => x.Status)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (task == null)
        {
            throw new ApiException("Task not found.", 404);
        }

        if (task.UserId != userId)
        {
            throw new ApiException(
                "You cannot access another user's task.",
                400);
        }

        return task;
    }

    private static void ValidateTask(CreateTaskDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            throw new ApiException("Title is required.");
        }

        if (!dto.FromDate.HasValue || !dto.ToDate.HasValue)
        {
            throw new ApiException(
                "FromDate and ToDate are required.");
        }

        if (dto.FromDate.Value > dto.ToDate.Value)
        {
            throw new ApiException(
                "FromDate must be less than or equal to ToDate.");
        }
    }

    private async Task<Lookup> GetValidStatusAsync(
        long statusId)
    {
        var status = await _context.Lookups
            .FirstOrDefaultAsync(x =>
                x.Id == statusId &&
                x.MajorCode == 1 &&
                x.MinorCode >= 1 &&
                x.MinorCode <= 4);

        if (status == null)
        {
            throw new ApiException("Invalid task status.");
        }

        return status;
    }

    private static TaskResponseDto MapToDto(TaskItem task)
    {
        return new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            FromDate = task.FromDate,
            ToDate = task.ToDate,
            StatusId = task.StatusId,
            StatusName = task.Status.Name,
            UserId = task.UserId
        };
    }
}