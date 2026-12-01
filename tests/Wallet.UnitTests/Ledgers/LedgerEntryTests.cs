using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Wallet.Domain.Exceptions;
using Wallet.Domain.Ledger;

namespace Wallet.UnitTests.Ledger
{
    public class LedgerEntryTests
    {
        private static LedgerEntry NewLedgerEntry(decimal amount = 0m, EntryType type = EntryType.Debit)
        {
            var userGuid = Guid.NewGuid();
            var ledger = LedgerEntry.Create(userGuid, type, amount);
            return ledger;
        }

        [Theory]
        [InlineData(0, EntryType.Debit)]
        [InlineData(-10, EntryType.Credit)]
        [InlineData(50.123, EntryType.Debit)]
        public void LedgerEntry_WithInvalidAmount_Throws(decimal amount, EntryType type)
        {
            Assert.Throws<InvalidAmountException>(() => NewLedgerEntry(amount, type));
        }

        [Theory]
        [InlineData(10, EntryType.Debit)]
        [InlineData(20, EntryType.Credit)]
        public void LedgerEntry_WithValidAmount_Succedes(decimal amount, EntryType type) 
        {
            var ledger = NewLedgerEntry(amount, type);
            Assert.Equal(amount, ledger.Amount);
            Assert.Equal(type, ledger.Type);
            Assert.Equal(DateTimeKind.Utc, ledger.CreatedAt.Kind);
            Assert.NotEqual(Guid.Empty, ledger.Id);
        }
    }
}
