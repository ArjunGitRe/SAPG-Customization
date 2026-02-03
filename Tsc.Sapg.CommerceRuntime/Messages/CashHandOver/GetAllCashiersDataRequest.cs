using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace TSC.CashHandOver.CRT.Messages.CashHandOver
{
    public class GetAllCashiersDataRequest : Request
    {
        public GetAllCashiersDataRequest(string storeNumber)
        {
            StoreNumber = storeNumber;
        }

        /// <summary>
        /// The store number.
        /// </summary>
        public string StoreNumber { get; private set; }
    }
}
