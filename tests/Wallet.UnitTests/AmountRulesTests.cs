using System;
using System.Collections.Generic;
using System.Text;
using Wallet.Domain;
using Wallet.Domain.Exceptions;

namespace Wallet.UnitTests
{
    public class AmountRulesTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        [InlineData(10.123)]
        public void AmountRules_WithInvalidAmount_Throws(decimal amount)
        {
            Assert.Throws<InvalidAmountException>(() => AmountRules.EnsureValid(amount));
        }

        [Theory]
        [InlineData(0.01)]
        [InlineData(10)]
        [InlineData(10.50)]
        public void AmountRules_WithValidAmount_DoesNotThrow(decimal amount)
        {
            var exception = Record.Exception(() => AmountRules.EnsureValid(amount));

            Assert.Null(exception);
        }
    }
}
