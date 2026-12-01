using System;
using System.Collections.Generic;
using System.Text;
using Wallet.Domain.Accounts;
using Wallet.Domain.Exceptions;
using Wallet.Domain.Ledger;
using Wallet.Domain.Transfers;

namespace Wallet.UnitTests.Transfers
{
    public class TransferTests
    {
        private static Account NewAccount(decimal balance = 0m)
        {
            var account = new Account(Guid.NewGuid());
            if (balance > 0) account.Credit(balance);
            return account;
        }

        // Caminho feliz

        [Fact]
        public void Transfer_Valid_MovesMoneyBetweenAccounts()
        {
            var from = NewAccount(200m);
            var to = NewAccount(50m);

            TransferService.Transfer(from, to, 80m);

            Assert.Equal(120m, from.Balance);
            Assert.Equal(130m, to.Balance);
        }

        [Fact]
        public void Transfer_Valid_ReturnsDebitAndCreditEntries()
        {
            var from = NewAccount(200m);
            var to = NewAccount(50m);

            var (debit, credit) = TransferService.Transfer(from, to, 80m);

            Assert.Equal(from.Id, debit.AccountId);
            Assert.Equal(EntryType.Debit, debit.Type);
            Assert.Equal(80m, debit.Amount);
            Assert.Equal(to.Id, credit.AccountId);
            Assert.Equal(EntryType.Credit, credit.Type);
            Assert.Equal(80m, credit.Amount);
        }

        [Fact]
        public void Transfer_OfExactBalance_Succeeds()
        {
            var from = NewAccount(100m);
            var to = NewAccount();

            TransferService.Transfer(from, to, 100m);

            Assert.Equal(0m, from.Balance);
            Assert.Equal(100m, to.Balance);
        }

        // Bloqueio (judicial, administrativo, bancário, fraude): não envia, recebe

        [Theory]
        [InlineData(BlockReason.Judicial)]
        [InlineData(BlockReason.Administrative)]
        [InlineData(BlockReason.Banking)]
        [InlineData(BlockReason.FraudSuspicion)]
        public void Transfer_ToBlockedAccount_Succeeds(BlockReason reason)
        {
            var from = NewAccount(100m);
            var to = NewAccount(50m);
            to.Block(reason);

            TransferService.Transfer(from, to, 30m);

            Assert.Equal(70m, from.Balance);
            Assert.Equal(80m, to.Balance);
        }

        [Theory]
        [InlineData(BlockReason.Judicial)]
        [InlineData(BlockReason.Administrative)]
        [InlineData(BlockReason.Banking)]
        [InlineData(BlockReason.FraudSuspicion)]
        public void Transfer_FromBlockedAccount_Throws_AndKeepsBalances(BlockReason reason)
        {
            var from = NewAccount(100m);
            var to = NewAccount(50m);
            from.Block(reason);

            Assert.Throws<AccountBlockedException>(() => TransferService.Transfer(from, to, 30m));
            Assert.Equal(100m, from.Balance);
            Assert.Equal(50m, to.Balance);
        }

        // Investigação judicial: não envia nem recebe

        [Fact]
        public void Transfer_FromAccountUnderInvestigation_Throws_AndKeepsBalances()
        {
            var from = NewAccount(100m);
            var to = NewAccount(50m);
            from.Block(BlockReason.JudicialInvestigation);

            Assert.Throws<AccountUnderInvestigationException>(() => TransferService.Transfer(from, to, 30m));
            Assert.Equal(100m, from.Balance);
            Assert.Equal(50m, to.Balance);
        }

        [Fact]
        public void Transfer_ToAccountUnderInvestigation_Throws_AndKeepsBalances()
        {
            var from = NewAccount(100m);
            var to = NewAccount(50m);
            to.Block(BlockReason.JudicialInvestigation);

            Assert.Throws<AccountUnderInvestigationException>(() => TransferService.Transfer(from, to, 30m));
            Assert.Equal(100m, from.Balance);
            Assert.Equal(50m, to.Balance);
        }

        // Valor e saldo

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        [InlineData(50.123)]
        public void Transfer_WithInvalidAmount_Throws_AndKeepsBalances(decimal amount)
        {
            var from = NewAccount(100m);
            var to = NewAccount(50m);

            Assert.Throws<InvalidAmountException>(() => TransferService.Transfer(from, to, amount));
            Assert.Equal(100m, from.Balance);
            Assert.Equal(50m, to.Balance);
        }

        [Fact]
        public void Transfer_WithInsufficientFunds_Throws_AndKeepsBalances()
        {
            var from = NewAccount(100m);
            var to = NewAccount(50m);

            Assert.Throws<InsufficientFundsException>(() => TransferService.Transfer(from, to, 150m));
            Assert.Equal(100m, from.Balance);
            Assert.Equal(50m, to.Balance);
        }

        // Destinatário

        [Fact]
        public void Transfer_ToSameAccount_ThrowsInvalidRecipient()
        {
            Account account = new Account(Guid.NewGuid());
            account.Credit(200m);
            Assert.Throws<InvalidSameAccountRecepientException>(() => TransferService.Transfer(account, account, 100));
            Assert.Equal(200m, account.Balance);
        }

        // Ordem das regras: a mesma conta vence o valor inválido

        [Fact]
        public void Transfer_ToSameAccount_WithInvalidAmount_ReportsSameAccountFirst()
        {
            var account = NewAccount(100m);

            Assert.Throws<InvalidSameAccountRecepientException>(() => TransferService.Transfer(account, account, -5m));
        }
    }
}
