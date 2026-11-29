using System;
using System.Collections.Generic;
using System.Text;
using Wallet.Domain.Exceptions;

namespace Wallet.Domain.Accounts
{
    public class Account
    {
        public Guid Id { get; }
        public decimal Balance { get; private set; }
        public BlockReason BlockReason { get; private set; }

        public Account(Guid id)
        {
            Id = id;
        }

        public void Credit(decimal amount)
        {
            if (amount <= 0 || decimal.Round(amount, 2) != amount)
                throw new InvalidAmountException();

            if(BlockReason == BlockReason.JudicialInvestigation)
                throw new AccountUnderInvestigationException();

            Balance += amount;
        }

        public void Debit(decimal amount)
        {
            if (amount <= 0 || decimal.Round(amount, 2) != amount)
                throw new InvalidAmountException();

            if (BlockReason == BlockReason.JudicialInvestigation)
                throw new AccountUnderInvestigationException();

            if (BlockReason != BlockReason.None)
                throw new AccountBlockedException();

            if (Balance < amount)
                throw new InsufficientFundsException();

            Balance -= amount;
        }

        public void Block(BlockReason reason)
        {
            if (reason == BlockReason.None)
                throw new ArgumentException("Block reason cannot be None.", nameof(reason));

            if (BlockReason != BlockReason.None)
                throw new InvalidOperationException("Account is already blocked.");

            BlockReason = reason;
        }

        public void Unblock()
        {
            if (BlockReason == BlockReason.None)
                throw new InvalidOperationException("Account is not blocked.");

            BlockReason = BlockReason.None;
        }
    }
}
