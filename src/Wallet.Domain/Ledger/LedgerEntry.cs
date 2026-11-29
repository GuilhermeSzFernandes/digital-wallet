using System;
using System.Collections.Generic;
using System.Text;
using Wallet.Domain.Exceptions;

namespace Wallet.Domain.Ledger
{
    public class LedgerEntry
    {
        public Guid Id { get; }
        public Guid AccountId { get; }
        public EntryType Type { get; }
        public decimal Amount { get; }
        public DateTime CreatedAt { get; }

        public LedgerEntry(Guid id, Guid accountId, EntryType type, decimal amount, DateTime createdAt)
        {
            Id = id;
            AccountId = accountId;
            Type = type;
            Amount = amount;
            CreatedAt = createdAt;
        }

        public static LedgerEntry Create(Guid accountId, EntryType type, decimal amount)
        {
            AmountRules.EnsureValid(amount);

            return new LedgerEntry(Guid.NewGuid(), accountId, type, amount, DateTime.UtcNow);
        }

    }
}
