using Microsoft.EntityFrameworkCore;
using MiniFinTrack.Api.Models;

namespace MiniFinTrack.Api.Data;

public class FinTrackDbContext : DbContext
{
  public DbSet<Transaction> Transactions { get; set; } = null!;
  public FinTrackDbContext(
           DbContextOptions<FinTrackDbContext> options)
           : base(options)
    {
        
    }

}
