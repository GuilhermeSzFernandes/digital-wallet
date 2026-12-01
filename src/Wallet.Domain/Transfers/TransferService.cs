using System;
using System.Collections.Generic;
using System.Text;
using Wallet.Domain.Accounts;
using Wallet.Domain.Exceptions;
using Wallet.Domain.Ledger;

namespace Wallet.Domain.Transfers
{
    public class TransferService
    {
        public static (LedgerEntry Debit, LedgerEntry Credit) Transfer(Account from, Account to, decimal amount)
        {
            if (from.Id == to.Id)
                throw new InvalidSameAccountRecepientException();

            from.EnsureCanDebit(amount);
            to.EnsureCanCredit(amount);

            from.Debit(amount);
            to.Credit(amount);

            var debitEntry = LedgerEntry.Create(from.Id, EntryType.Debit, amount);
            var creditEntry = LedgerEntry.Create(to.Id, EntryType.Credit, amount);

            return (debitEntry, creditEntry);
        }
    }
}
