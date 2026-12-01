using System;
using System.Collections.Generic;
using System.Text;

namespace Wallet.Domain.Exceptions
{
    public class InvalidSameAccountRecepientException : Exception
    {
        public InvalidSameAccountRecepientException() : base("The recipient must be a different account from the sender.") { }
    }
}
