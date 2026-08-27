using Microsoft.AspNetCore.Mvc;
using TaskCraft.Models;

namespace TaskCraft.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskCraftController : ControllerBase
{
    private static readonly List<TaskCard> _cards = new();
    private static readonly object _lock = new();

    // seed some dummy data
    static TaskCraftController()
    {
        _cards.Add(new TaskCard
        {
            Title = "Learn C#",
            Description = "Finish the beginner course",
            CardType = CardType.Common,
            Status = CardStatus.Pending,
            Points = 10,
        });
        _cards.Add(new TaskCard
        {
            Title = "Build TaskCraft",
            Description = "Create the API with in-memory storage",
            CardType = CardType.Spell,
            Status = CardStatus.Pending,
            Points = 30
        });
        _cards.Add(new TaskCard
        {
            Title = "Write tests",
            Description = "Unit tests for the API",
            CardType = CardType.Legendary,
            Status = CardStatus.Completed,
            Points = 30,
            CompletedAt = DateTime.UtcNow.AddDays(-1),
        });
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        lock (_lock)
        {
            return Ok(_cards.ToList());
        }
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        lock (_lock)
        {
            var card = _cards.FirstOrDefault(c => c.Id == id);
            if (card == null)
            {
                return NotFound();
            }
            return Ok(card);
        }
    }

    [HttpPost]
    public IActionResult Create(TaskCard card)
    {
        lock (_lock)
        {
            card.Id = Guid.NewGuid();
            card.CreatedAt = DateTime.UtcNow;
            card.Status = CardStatus.Pending;
            card.CompletedAt = null;

            _cards.Add(card);

            return CreatedAtAction(
                nameof(GetById),
                new { id = card.Id },
                card
            );
        }
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, TaskCard updatedCard)
    {
        lock (_lock)
        {
            var card = _cards.FirstOrDefault(c => c.Id == id);

            if (card == null)
            {
                return NotFound();
            }

            card.Title = updatedCard.Title;
            card.Description = updatedCard.Description;
            card.CardType = updatedCard.CardType;
            card.Status = updatedCard.Status;
            card.Points = updatedCard.Points;

            if (card.Status == CardStatus.Completed)
            {
                card.CompletedAt ??= DateTime.UtcNow;
            }
            else
            {
                card.CompletedAt = null;
            }

            return Ok(card);
        }
    }

    [HttpPut("{id:guid}/complete")]
    public IActionResult Complete(Guid id)
    {
        lock (_lock)
        {
            var card = _cards.FirstOrDefault(c => c.Id == id);

            if (card == null)
            {
                return NotFound();
            }

            if (card.Status == CardStatus.Completed)
            {
                return BadRequest("Card is already completed");
            }

            card.Status = CardStatus.Completed;
            card.CompletedAt = DateTime.UtcNow;

            return Ok(card);
        }
    }

    [HttpPatch("{id:guid}/pending")]
    public IActionResult MarkPending(Guid id)
    {
        lock (_lock)
        {
            var card = _cards.FirstOrDefault(c => c.Id == id);

            if (card == null)
            {
                return NotFound();
            }

            card.Status = CardStatus.Pending;
            card.CompletedAt = null;

            return Ok(card);
        }
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        lock (_lock)
        {
            var card = _cards.FirstOrDefault(c => c.Id == id);

            if (card == null)
            {
                return NotFound();
            }

            _cards.Remove(card);

            return NoContent();
        }
    }
}