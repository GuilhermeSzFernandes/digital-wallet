using System;
using System.Collections.Generic;
using System.Text;

namespace Wallet.Domain.Exceptions
{
    public class AccountBlockedException : Exception
    {
        public AccountBlockedException() : base("This action cannot be made in a blocked account.") { }
    }
}
