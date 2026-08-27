using TaskCraft.Models;

namespace TaskCraft.Repositories;

public interface ITaskCardRepository
{
    Task<IEnumerable<TaskCard>> GetAllAsync();
    Task<TaskCard?> GetByIdAsync(Guid id);
    Task<TaskCard> AddAsync(TaskCard card);
    Task<bool> UpdateAsync(TaskCard card);
    Task<bool> DeleteAsync(TaskCard card);
}