using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.StoreTradeLicense
{
    public class GetStoreTradeLiscenceRequest:Request
    {
        public GetStoreTradeLiscenceRequest(string storeNumber)
        {
            this.StoreNumber = storeNumber;
        }
        public string StoreNumber { get; set; }
    }
}
