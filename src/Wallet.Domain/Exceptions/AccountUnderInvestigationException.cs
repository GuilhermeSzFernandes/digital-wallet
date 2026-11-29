using System;
using System.Collections.Generic;
using System.Text;

namespace Wallet.Domain.Exceptions
{
    public class AccountUnderInvestigationException : Exception
    {
        public AccountUnderInvestigationException() : base("This action cannot be made in an account under investigation.") { }
    }
}
