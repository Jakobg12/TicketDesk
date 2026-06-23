using System.IO;
using Microsoft.EntityFrameworkCore;
using TicketDesk.Models;

namespace TicketDesk.Data;

public class TicketDbContext : DbContext
{
    public DbSet<Ticket> Tickets => Set<Ticket>();

    private static readonly string DbPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "TicketDesk", "tickets.db");

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);
        optionsBuilder.UseSqlite($"Data Source={DbPath}");
    }
}
