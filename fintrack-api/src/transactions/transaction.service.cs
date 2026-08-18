using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinTrack.Transactions
{
    /// <summary>
    /// Service contract for transaction operations.
    /// </summary>
    public interface ITransactionService
    {
        /// <summary>
        /// Create and persist a transaction.
        /// </summary>
        Task<Transaction> CreateAsync(Transaction transaction);

        /// <summary>
        /// Get all transactions for a given user.
        /// </summary>
        Task<IEnumerable<Transaction>> GetByUserAsync(string userId);

        /// <summary>
        /// Delete all transactions (administrative/test helper).
        /// </summary>
        Task DeleteAllAsync();
    }

    /// <summary>
    /// Transaction service implementation that uses EF Core DbContext.
    /// </summary>
    public class TransactionService : ITransactionService
    {
        private readonly FinTrackDbContext _db;
        private readonly ILogger<TransactionService> _logger;

        /// <summary>
        /// Constructor.
        /// </summary>
        public TransactionService(FinTrackDbContext db, ILogger<TransactionService> logger)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc />
        public async Task<Transaction> CreateAsync(Transaction transaction)
        {
            if (transaction is null)
            {
                throw new ArgumentNullException(nameof(transaction));
            }

            if (string.IsNullOrWhiteSpace(transaction.UserId))
            {
                throw new ArgumentException("UserId is required", nameof(transaction.UserId));
            }

            transaction.Id = transaction.Id == Guid.Empty ? Guid.NewGuid() : transaction.Id;
            transaction.CreatedAt = DateTimeOffset.UtcNow;

            await _db.Transactions.AddAsync(transaction).ConfigureAwait(false);
            await _db.SaveChangesAsync().ConfigureAwait(false);

            _logger.LogInformation("Created transaction {TransactionId} for user {UserId}", transaction.Id, transaction.UserId);
            return transaction;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<Transaction>> GetByUserAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("userId is required", nameof(userId));
            }

            var items = await _db.Transactions
                .AsNoTracking()
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync()
                .ConfigureAwait(false);

            _logger.LogDebug("Fetched {Count} transactions for user {UserId}", items.Count, userId);
            return items;
        }

        /// <inheritdoc />
        public async Task DeleteAllAsync()
        {
            var all = await _db.Transactions.ToListAsync().ConfigureAwait(false);
            if (all.Count == 0)
            {
                _logger.LogDebug("No transactions to delete");
                return;
            }

            _db.Transactions.RemoveRange(all);
            await _db.SaveChangesAsync().ConfigureAwait(false);

            _logger.LogInformation("Deleted {Count} transactions", all.Count);
        }
    }
}