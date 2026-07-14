using LiveChat.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiveChat.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Message>(entity =>
        {
            entity.ToTable("messages");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Username)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.Content)
                .HasMaxLength(1000)
                .IsRequired();

            entity.Property(x => x.SentAt)
                .IsRequired();
        });
    }
}
