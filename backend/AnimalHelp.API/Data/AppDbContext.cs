using AnimalHelp.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnimalHelp.API.Data {
  public class AppDbContext : DbContext {
    public AppDbContext (DbContextOptions<AppDbContext> options) : base(options) {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Shelter> Shelters => Set<Shelter>();
    public DbSet<AnimalRequest> AnimalRequests => Set<AnimalRequest>();
    public DbSet<AnimalPhoto> AnimalPhotos => Set<AnimalPhoto>();
    public DbSet<RequestStatusHistory> RequestStatusHistories => Set<RequestStatusHistory>();

    protected override void OnModelCreating (ModelBuilder modelBuilder) {
      base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<User>(entity =>
      {
        entity.HasIndex(u => u.Email).IsUnique();

        entity.Property(u => u.FullName)
            .IsRequired()
            .HasMaxLength(150);

        entity.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(200);

        entity.Property(u => u.PasswordHash)
            .IsRequired();

        entity.Property(u => u.Phone)
            .HasMaxLength(30);

        entity.Property(u => u.Region)
            .HasMaxLength(100);
      });

      modelBuilder.Entity<Shelter>(entity =>
      {
        entity.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);

        entity.Property(s => s.Address)
            .IsRequired()
            .HasMaxLength(300);

        entity.Property(s => s.ContactPhone)
            .HasMaxLength(30);
      });

      modelBuilder.Entity<AnimalRequest>(entity =>
      {
        entity.Property(ar => ar.Title)
            .IsRequired()
            .HasMaxLength(200);

        entity.Property(ar => ar.Description)
            .IsRequired();

        entity.Property(ar => ar.Address)
            .HasMaxLength(300);

        entity.HasOne(ar => ar.CreatedByUser)
            .WithMany(u => u.CreatedRequests)
            .HasForeignKey(ar => ar.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ar => ar.AssignedVolunteer)
            .WithMany(u => u.AssignedRequests)
            .HasForeignKey(ar => ar.AssignedVolunteerId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ar => ar.Shelter)
            .WithMany(s => s.AnimalRequests)
            .HasForeignKey(ar => ar.ShelterId)
            .OnDelete(DeleteBehavior.SetNull);
      });

      modelBuilder.Entity<AnimalPhoto>(entity =>
      {
        entity.Property(ap => ap.ImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        entity.HasOne(ap => ap.AnimalRequest)
            .WithMany(ar => ar.Photos)
            .HasForeignKey(ap => ap.AnimalRequestId)
            .OnDelete(DeleteBehavior.Cascade);
      });

      modelBuilder.Entity<RequestStatusHistory>(entity =>
      {
        entity.Property(rsh => rsh.Comment)
            .HasMaxLength(500);

        entity.HasOne(rsh => rsh.AnimalRequest)
            .WithMany(ar => ar.StatusHistory)
            .HasForeignKey(rsh => rsh.AnimalRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(rsh => rsh.ChangedByUser)
            .WithMany(u => u.StatusChanges)
            .HasForeignKey(rsh => rsh.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
      });
    }
  }
}
