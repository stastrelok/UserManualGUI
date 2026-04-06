using System;
using System.Security.Cryptography;
using System.Text;
using BookPortal.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookPortal.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Налаштування зв'язків
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Book)
                .WithMany(b => b.Reviews)
                .HasForeignKey(r => r.BookId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId);

            // ==========================================
            // АВТОМАТИЧНЕ ДОДАВАННЯ ДАНИХ (Seeding)
            // ==========================================
            
            // 1. Створюємо хеш для пароля "123456"
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes("123456"));
            var adminHash = Convert.ToBase64String(hashBytes);

            // 2. Додаємо Адміністратора
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Username = "Головний Адмін",
                Email = "admin@admin.com",
                PasswordHash = adminHash,
                Role = "Admin"
            });

            // 3. Додаємо Автора
            modelBuilder.Entity<Author>().HasData(new Author
            {
                Id = 1,
                Name = "Тарас Шевченко",
                Country = "Україна"
            });

            // 4. Додаємо Книгу
            modelBuilder.Entity<Book>().HasData(new Book
            {
                Id = 1,
                Title = "Кобзар",
                Description = "Збірка поетичних творів видатного українського поета. Перше видання вийшло у 1840 році.",
                PublishYear = 1840,
                AuthorId = 1
            });
        }
    }
}