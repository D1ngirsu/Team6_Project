using LibraryManagementSystem.Business.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Database
{
    /// <summary>
    /// Database context for Library Management System
    /// Database Layer - Entity Framework Core
    /// </summary>
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<Loan> Loans { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Book entity
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ISBN).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Author).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Publisher).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Category).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(1000);
                
                // Index for searching
                entity.HasIndex(e => e.ISBN);
                entity.HasIndex(e => e.Title);
                entity.HasIndex(e => e.Category);
            });

            // Configure Loan entity
            modelBuilder.Entity<Loan>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MemberName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.MemberEmail).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Notes).HasMaxLength(500);

                // Relationship with Book
                entity.HasOne(e => e.Book)
                      .WithMany(b => b.Loans)
                      .HasForeignKey(e => e.BookId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Index for queries
                entity.HasIndex(e => e.MemberEmail);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.DueDate);
            });

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Books
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    ISBN = "978-0-553-21311-7",
                    Title = "The Stand",
                    Author = "Stephen King",
                    Publisher = "Doubleday",
                    PublicationYear = 1978,
                    Category = "Fiction",
                    Description = "A post-apocalyptic horror/fantasy novel.",
                    TotalCopies = 5,
                    AvailableCopies = 5,
                    Status = BookStatus.Available,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                },
                new Book
                {
                    Id = 2,
                    ISBN = "978-0-7432-7356-5",
                    Title = "1984",
                    Author = "George Orwell",
                    Publisher = "Secker & Warburg",
                    PublicationYear = 1949,
                    Category = "Fiction",
                    Description = "A dystopian social science fiction novel.",
                    TotalCopies = 3,
                    AvailableCopies = 3,
                    Status = BookStatus.Available,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                },
                new Book
                {
                    Id = 3,
                    ISBN = "978-0-596-52068-7",
                    Title = "C# in Depth",
                    Author = "Jon Skeet",
                    Publisher = "Manning Publications",
                    PublicationYear = 2019,
                    Category = "Technology",
                    Description = "A comprehensive guide to C# programming.",
                    TotalCopies = 4,
                    AvailableCopies = 4,
                    Status = BookStatus.Available,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                },
                new Book
                {
                    Id = 4,
                    ISBN = "978-0-321-12742-6",
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    Publisher = "Prentice Hall",
                    PublicationYear = 2008,
                    Category = "Technology",
                    Description = "A handbook of agile software craftsmanship.",
                    TotalCopies = 6,
                    AvailableCopies = 6,
                    Status = BookStatus.Available,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                },
                new Book
                {
                    Id = 5,
                    ISBN = "978-0-06-112008-4",
                    Title = "To Kill a Mockingbird",
                    Author = "Harper Lee",
                    Publisher = "J. B. Lippincott & Co.",
                    PublicationYear = 1960,
                    Category = "Fiction",
                    Description = "A novel about racial injustice in the American South.",
                    TotalCopies = 4,
                    AvailableCopies = 4,
                    Status = BookStatus.Available,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                }
            );
        }
    }
}
