using System;
using System.Collections.Generic;
using System.Text;

namespace Wallet.Domain.Exceptions
{
    public class InvalidAmountException : Exception
    {
        public InvalidAmountException() : base("The amount must be greater than zero and have at most two decimal places.") { }
    }
}
