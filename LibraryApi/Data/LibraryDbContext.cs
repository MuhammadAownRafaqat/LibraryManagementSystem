using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(e =>
        {
            e.Property(b => b.Title).IsRequired().HasMaxLength(200);
            e.Property(b => b.Author).IsRequired().HasMaxLength(150);
            e.Property(b => b.Isbn).IsRequired().HasMaxLength(20);
            e.HasIndex(b => b.Isbn).IsUnique();
        });

        modelBuilder.Entity<Member>(e =>
        {
            e.Property(m => m.FullName).IsRequired().HasMaxLength(150);
            e.Property(m => m.Email).IsRequired().HasMaxLength(150);
            e.HasIndex(m => m.Email).IsUnique();
        });

        modelBuilder.Entity<Loan>(e =>
        {
            e.HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(l => l.Member)
                .WithMany(m => m.Loans)
                .HasForeignKey(l => l.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
