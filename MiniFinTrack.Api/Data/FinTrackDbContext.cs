using Microsoft.EntityFrameworkCore;
using MiniFinTrack.Api.Models;

namespace MiniFinTrack.Api.Data;

public class FinTrackDbContext : DbContext
{
  public DbSet<Transaction> Transactions { get; set; } = null!;
  public DbSet<User> Users {get; set;} = null!;
  public FinTrackDbContext(
           DbContextOptions<FinTrackDbContext> options)
           : base(options)
    {
        
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>()
                    .HasIndex(u => u.Email)
                    .IsUnique();
    }

}
