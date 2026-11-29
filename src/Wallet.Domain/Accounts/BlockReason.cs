using System;
using System.Collections.Generic;
using System.Text;

namespace Wallet.Domain.Accounts
{
    public enum BlockReason
    {
        None,
        Judicial,
        Administrative,
        Banking,
        JudicialInvestigation,
        FraudSuspicion
    }
}
