using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace TSC.CashHandOver.CRT.Messages.CashHandOver
{
    public class GetDenominationByCurrencyRequest : Request
    {
        public GetDenominationByCurrencyRequest(string currencytype)
        {
            Currency = currencytype;
        }
        public string Currency { get; private set; }
    }
}
