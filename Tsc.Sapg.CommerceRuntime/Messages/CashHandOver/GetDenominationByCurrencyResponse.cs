using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using TSC.CashHandOver.CRT.DataModel;

namespace TSC.CashHandOver.CRT.Messages.CashHandOver
{
    public class GetDenominationByCurrencyResponse : Response
    {

        public GetDenominationByCurrencyResponse(IEnumerable<CashDenominations> cashDenominations)
        {
            CashDenomination = cashDenominations;
        }

        [DataMember]
        public IEnumerable<CashDenominations> CashDenomination { get; private set; }
    }
}
