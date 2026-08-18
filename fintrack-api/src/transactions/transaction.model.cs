using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Transactions
{
    /// <summary>
    /// Represents a financial transaction owned by a user.
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// Primary key.
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Owner user id (from Identity/JWT).
        /// </summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Amount of the transaction (use decimal for currency).
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Currency code (ISO 4217).
        /// </summary>
        public string Currency { get; set; } = "USD";

        /// <summary>
        /// Optional description.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Creation timestamp (UTC).
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; }
    }

    /// <summary>
    /// EF Core DbContext for transactions.
    /// </summary>
    public class FinTrackDbContext : DbContext
    {
        /// <summary>
        /// Transactions DbSet.
        /// </summary>
        public DbSet<Transaction> Transactions { get; set; } = null!;

        /// <summary>
        /// Constructor.
        /// </summary>
        public FinTrackDbContext(DbContextOptions<FinTrackDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Configure entity mappings.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Currency).IsRequired().HasMaxLength(3);
                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
            });
        }
    }
}