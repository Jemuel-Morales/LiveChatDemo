using LiveChat.Api.Hubs;
using LiveChat.Contracts.Requests;
using LiveChat.Contracts.Responses;
using LiveChat.Domain.Entities;
using LiveChat.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace LiveChat.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MessagesController(AppDbContext context, IHubContext<ChatHub> hub) : ControllerBase
{
    private readonly AppDbContext _context = context;
    private readonly IHubContext<ChatHub> _hub = hub;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MessageResponse>>> GetAll()
    {
        List<MessageResponse> messages = await _context.Messages
            .OrderBy(m => m.SentAt)
            .Select(m => new MessageResponse
            {
                Id = m.Id,
                Username = m.Username,
                Content = m.Content,
                SentAt = m.SentAt
            })
            .ToListAsync();

        return Ok(messages);
    }


    [HttpGet("{id:long}")]
    public async Task<ActionResult<MessageResponse>> GetById(long id)
    {
        MessageResponse? message = await _context.Messages
            .Where(m => m.Id == id)
            .Select(m => new MessageResponse
            {
                Id = m.Id,
                Username = m.Username,
                Content = m.Content,
                SentAt = m.SentAt
            })
            .FirstOrDefaultAsync();

        if (message is null)
            return NotFound();

        return Ok(message);
    }

    [HttpPost]
    public async Task<ActionResult<MessageResponse>> Create(CreateMessageRequest request)
    {
        Message message = new()
        {
            Username = request.Username,
            Content = request.Content,
            SentAt = DateTime.UtcNow
        };

        _context.Messages.Add(message);

        await _context.SaveChangesAsync();

        await _hub.Clients.All.SendAsync("RecieveMessage", message.Id, message.Username, message.Content, message.SentAt);

        MessageResponse response = new()
        {
            Id = message.Id,
            Username = message.Username,
            Content = message.Content,
            SentAt = message.SentAt
        };

        return CreatedAtAction(nameof(GetById), new { id = message.Id }, response);
    }
}
