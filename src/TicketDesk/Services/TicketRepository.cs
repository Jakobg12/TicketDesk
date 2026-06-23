using Microsoft.EntityFrameworkCore;
using TicketDesk.Data;
using TicketDesk.Models;

namespace TicketDesk.Services;

public class TicketRepository
{
    public async Task<List<Ticket>> GetAllAsync()
    {
        using var db = new TicketDbContext();
        await db.Database.EnsureCreatedAsync();
        return await db.Tickets.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task AddAsync(Ticket ticket)
    {
        using var db = new TicketDbContext();
        await db.Database.EnsureCreatedAsync();
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(int ticketId, TicketStatus status)
    {
        using var db = new TicketDbContext();
        var ticket = await db.Tickets.FindAsync(ticketId);
        if (ticket is null) return;

        ticket.Status = status;
        if (status is TicketStatus.Resolved or TicketStatus.Closed)
        {
            ticket.ClosedAt = DateTime.Now;
        }

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int ticketId)
    {
        using var db = new TicketDbContext();
        var ticket = await db.Tickets.FindAsync(ticketId);
        if (ticket is null) return;

        db.Tickets.Remove(ticket);
        await db.SaveChangesAsync();
    }
}
