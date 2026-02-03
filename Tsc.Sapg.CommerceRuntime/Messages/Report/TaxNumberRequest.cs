using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Report
{
    public class TaxNumberRequest:Request
    {
        public TaxNumberRequest(string storeNumber)
        {
            this.StoreNumber = storeNumber;
        }

        public string StoreNumber { get; set; }
    }
}
