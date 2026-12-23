namespace Persistence;

using Core.Entities;

using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public DbSet<Child>  Children { get; set; } = null!;
    public DbSet<Letter> Letters  { get; set; } = null!;
    public DbSet<Wish>   Wishes   { get; set; } = null!;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Child>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Gender).HasMaxLength(10).IsRequired();
            entity.Property(e => e.Address).HasMaxLength(200).IsRequired();
            entity.HasMany(e => e.Letters)
                  .WithOne(l => l.Child)
                  .HasForeignKey(l => l.ChildId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Letter>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Location).HasMaxLength(100).IsRequired();
            entity.HasMany(e => e.Wishes)
                  .WithOne(w => w.Letter)
                  .HasForeignKey(w => w.LetterId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Wish>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.WishText).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Priority).HasMaxLength(50).IsRequired();
        });
    }
}
