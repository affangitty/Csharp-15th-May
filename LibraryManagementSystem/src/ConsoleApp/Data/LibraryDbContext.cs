using ConsoleApp.Models;
using ConsoleApp.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<BookCategory> BookCategories => Set<BookCategory>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();
    public DbSet<Borrowing> Borrowings => Set<Borrowing>();
    public DbSet<Fine> Fines => Set<Fine>();
    public DbSet<FinePayment> FinePayments => Set<FinePayment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(200);
            e.Property(x => x.Phone).HasMaxLength(32);
            e.Property(x => x.Email).HasMaxLength(256);
            e.HasIndex(x => x.Phone);
            e.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<BookCategory>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(120);
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Book>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(400);
            e.Property(x => x.Author).HasMaxLength(200);
            e.Property(x => x.Isbn).HasMaxLength(32);
            e.HasOne(x => x.Category)
                .WithMany(x => x.Books)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BookCopy>(e =>
        {
            e.Property(x => x.CopyCode).HasMaxLength(64);
            e.HasIndex(x => x.CopyCode).IsUnique();
            e.Property(x => x.Status).HasConversion<short>();
            e.HasOne(x => x.Book)
                .WithMany(x => x.Copies)
                .HasForeignKey(x => x.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Borrowing>(e =>
        {
            e.Property(x => x.Status).HasConversion<short>();
            e.HasOne(x => x.Member)
                .WithMany(x => x.Borrowings)
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.BookCopy)
                .WithMany(x => x.Borrowings)
                .HasForeignKey(x => x.BookCopyId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Book)
                .WithMany(x => x.Borrowings)
                .HasForeignKey(x => x.BookId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.MemberId, x.Status });
            e.HasIndex(x => new { x.BookId, x.MemberId, x.Status });
        });

        modelBuilder.Entity<Fine>(e =>
        {
            e.Property(x => x.Amount).HasPrecision(12, 2);
            e.Property(x => x.AmountPaid).HasPrecision(12, 2);
            e.HasIndex(x => x.BorrowingId).IsUnique();
            e.HasOne(x => x.Borrowing)
                .WithOne(x => x.Fine)
                .HasForeignKey<Fine>(x => x.BorrowingId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Member)
                .WithMany(x => x.Fines)
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FinePayment>(e =>
        {
            e.Property(x => x.Amount).HasPrecision(12, 2);
            e.HasOne(x => x.Fine)
                .WithMany(x => x.Payments)
                .HasForeignKey(x => x.FineId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Member)
                .WithMany(x => x.FinePayments)
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Member>()
            .Property(x => x.MembershipType)
            .HasConversion<short>();
    }
}
