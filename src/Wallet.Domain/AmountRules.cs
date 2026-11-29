using System;
using System.Collections.Generic;
using System.Text;
using Wallet.Domain.Exceptions;

namespace Wallet.Domain
{
    internal static class AmountRules
    {

        internal static void EnsureValid(decimal amount)
        {
            if (amount <= 0 || decimal.Round(amount, 2) != amount)
                throw new InvalidAmountException();
        }

    }
}
