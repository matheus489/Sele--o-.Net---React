using Microsoft.EntityFrameworkCore;
using PersonRegistration.API.Models;

namespace PersonRegistration.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<PersonV1> PersonsV1 { get; set; }
        public DbSet<PersonV2> PersonsV2 { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração para CPF único na tabela V1
            modelBuilder.Entity<PersonV1>()
                .HasIndex(p => p.CPF)
                .IsUnique();

            // Configuração para Email único (se preenchido) na tabela V1
            modelBuilder.Entity<PersonV1>()
                .HasIndex(p => p.Email)
                .IsUnique()
                .HasFilter("[Email] IS NOT NULL");

            // Configuração para CPF único na tabela V2
            modelBuilder.Entity<PersonV2>()
                .HasIndex(p => p.CPF)
                .IsUnique();

            // Configuração para Email único (se preenchido) na tabela V2
            modelBuilder.Entity<PersonV2>()
                .HasIndex(p => p.Email)
                .IsUnique()
                .HasFilter("[Email] IS NOT NULL");

            // Configuração para Username único
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Configuração para Email único em User
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Seed data para usuários
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Email = "admin@example.com",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new User
                {
                    Id = 2,
                    Username = "user",
                    Password = BCrypt.Net.BCrypt.HashPassword("user123"),
                    Email = "user@example.com",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            );
        }
    }
}



