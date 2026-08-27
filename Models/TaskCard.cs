namespace TaskCraft.Models;

public enum CardType
{
    Common,
    Spell,
    Legendary
}

public enum CardStatus
{
    Pending,
    Completed,
}
public class TaskCard
{
    public Guid Id { get; set; } = new Guid();
    public required string Title { get; set; }
    public string? Description { get; set; }
    public CardType CardType { get; set; } = CardType.Common;
    public CardStatus Status { get; set; } = CardStatus.Pending;
    public int Points { get; set; }
    public DateTime CreatedTime { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; } = null;
}