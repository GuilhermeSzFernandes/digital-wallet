using Wallet.Domain.Accounts;
using Wallet.Domain.Exceptions;

namespace Wallet.UnitTests.Accounts;

public class AccountTests
{
    private static Account NewAccount(decimal balance = 0m)
    {
        var account = new Account(Guid.NewGuid());
        if (balance > 0) account.Credit(balance);
        return account;
    }

    // Valor e saldo

    [Fact]
    public void Balance_AfterTransactions_IsCorrect()
    {
        var account = NewAccount(200m);
        account.Debit(50m);
        account.Credit(30m);
        account.Debit(20m);

        Assert.Equal(160m, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(50.123)]
    public void Credit_WithInvalidAmount_Throws_AndKeepsBalance(decimal amount)
    {
        var account = NewAccount(100m);

        Assert.Throws<InvalidAmountException>(() => account.Credit(amount));
        Assert.Equal(100m, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(50.123)]
    public void Debit_WithInvalidAmount_Throws_AndKeepsBalance(decimal amount)
    {
        var account = NewAccount(100m);

        Assert.Throws<InvalidAmountException>(() => account.Debit(amount));
        Assert.Equal(100m, account.Balance);
    }

    [Fact]
    public void Debit_WithInsufficientFunds_Throws_AndKeepsBalance()
    {
        var account = NewAccount(100m);

        Assert.Throws<InsufficientFundsException>(() => account.Debit(150m));
        Assert.Equal(100m, account.Balance);
    }

    [Fact]
    public void Debit_OfExactBalance_Succeeds()
    {
        var account = NewAccount(100m);

        account.Debit(100m);

        Assert.Equal(0m, account.Balance);
    }

    // Bloqueio (judicial, administrativo, bancário, fraude): não envia, recebe

    [Theory]
    [InlineData(BlockReason.Judicial)]
    [InlineData(BlockReason.Administrative)]
    [InlineData(BlockReason.Banking)]
    [InlineData(BlockReason.FraudSuspicion)]
    public void Debit_WhenBlocked_Throws_AndKeepsBalance(BlockReason reason)
    {
        var account = NewAccount(100m);
        account.Block(reason);

        Assert.Throws<AccountBlockedException>(() => account.Debit(50m));
        Assert.Equal(100m, account.Balance);
    }

    [Theory]
    [InlineData(BlockReason.Judicial)]
    [InlineData(BlockReason.Administrative)]
    [InlineData(BlockReason.Banking)]
    [InlineData(BlockReason.FraudSuspicion)]
    public void Credit_WhenBlocked_Succeeds(BlockReason reason)
    {
        var account = NewAccount(100m);
        account.Block(reason);

        account.Credit(50m);

        Assert.Equal(150m, account.Balance);
    }

    // Investigação judicial: não envia nem recebe

    [Fact]
    public void Debit_WhenUnderInvestigation_Throws_AndKeepsBalance()
    {
        var account = NewAccount(100m);
        account.Block(BlockReason.JudicialInvestigation);

        Assert.Throws<AccountUnderInvestigationException>(() => account.Debit(50m));
        Assert.Equal(100m, account.Balance);
    }

    [Fact]
    public void Credit_WhenUnderInvestigation_Throws_AndKeepsBalance()
    {
        var account = NewAccount(100m);
        account.Block(BlockReason.JudicialInvestigation);

        Assert.Throws<AccountUnderInvestigationException>(() => account.Credit(50m));
        Assert.Equal(100m, account.Balance);
    }

    [Fact]
    public void Debit_WithInvalidAmount_WhenUnderInvestigation_ReportsInvalidAmountFirst()
    {
        var account = NewAccount(100m);
        account.Block(BlockReason.JudicialInvestigation);

        Assert.Throws<InvalidAmountException>(() => account.Debit(-5m));
    }

    // Block e Unblock

    [Fact]
    public void Block_SetsReason()
    {
        var account = NewAccount();

        account.Block(BlockReason.Banking);

        Assert.Equal(BlockReason.Banking, account.BlockReason);
    }

    [Fact]
    public void Block_WithNoneReason_Throws()
    {
        var account = NewAccount();

        Assert.Throws<ArgumentException>(() => account.Block(BlockReason.None));
    }

    [Fact]
    public void Block_WhenAlreadyBlocked_Throws_AndKeepsOriginalReason()
    {
        var account = NewAccount();
        account.Block(BlockReason.JudicialInvestigation);

        Assert.Throws<InvalidOperationException>(() => account.Block(BlockReason.Banking));
        Assert.Equal(BlockReason.JudicialInvestigation, account.BlockReason);
    }

    [Fact]
    public void Unblock_ClearsReason_AndAllowsDebit()
    {
        var account = NewAccount(100m);
        account.Block(BlockReason.JudicialInvestigation);

        account.Unblock();
        account.Debit(50m);

        Assert.Equal(BlockReason.None, account.BlockReason);
        Assert.Equal(50m, account.Balance);
    }

    [Fact]
    public void Unblock_WhenNotBlocked_Throws()
    {
        var account = NewAccount();

        Assert.Throws<InvalidOperationException>(() => account.Unblock());
    }
}
