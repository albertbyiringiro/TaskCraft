using TaskCraft.Models;

namespace TaskCraft.Repositories;

public class InMemoryTaskCardRepository : ITaskCardRepository
{
    private static readonly List<TaskCard> _cards = [];
    private static readonly Lock _lock = new();

    // seed data in static constructor (runs once)
    static InMemoryTaskCardRepository()
    {
        _cards.Add(new TaskCard
        {
            Title = "Learn C#",
            Description = "Finish the beginner course",
            CardType = CardType.Common,
            Status = CardStatus.Pending,
            Points = 10
        });
        _cards.Add(new TaskCard
        {
            Title = "Build TaskCraft",
            Description = "Create the API with in-memory storage",
            CardType = CardType.Spell,
            Status = CardStatus.Pending,
            Points = 20
        });
        _cards.Add(new TaskCard
        {
            Title = "Write tests",
            Description = "Unit tests for the API",
            CardType = CardType.Legendary,
            Status = CardStatus.Completed,
            Points = 30,
            CompletedAt = DateTime.UtcNow.AddDays(-1)
        });
    }

    Task<IEnumerable<TaskCard>> ITaskCardRepository.GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_cards.ToList() as IEnumerable<TaskCard>);
        }
    }

    Task<TaskCard?> ITaskCardRepository.GetByIdAsync(Guid id)
    {
        lock (_lock)
        {
            return Task.FromResult(_cards.FirstOrDefault(c => c.Id == id));
        }
    }

    Task<TaskCard> ITaskCardRepository.AddAsync(TaskCard card)
    {
        lock (_lock)
        {
            if (card.Id == Guid.Empty) card.Id = Guid.NewGuid();
            card.CreatedAt = DateTime.UtcNow;
            card.Status = CardStatus.Pending;
            _cards.Add(card);
            return Task.FromResult(card);
        }
    }

    Task<bool> ITaskCardRepository.UpdateAsync(TaskCard updated)
    {
        lock (_lock)
        {
            var existing = _cards.FirstOrDefault(c => c.Id == updated.Id);
            if (existing == null) return Task.FromResult(false);

            existing.Title = updated.Title;
            existing.Description = updated.Description;
            existing.CardType = updated.CardType;
            existing.Status = updated.Status;
            existing.Points = updated.Points;
            existing.CompletedAt = updated.CompletedAt;
            return Task.FromResult(true);
        }
    }

    Task<bool> ITaskCardRepository.DeleteAsync(Guid id)
    {
        lock (_lock)
        {
            var item = _cards.FirstOrDefault(c => c.Id == id);
            if (item == null) return Task.FromResult(false);
            return Task.FromResult(_cards.Remove(item));
        }
    }
}