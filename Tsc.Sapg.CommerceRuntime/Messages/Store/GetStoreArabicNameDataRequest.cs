using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Store
{
    public class GetStoreArabicNameDataRequest:Request
    {
        public GetStoreArabicNameDataRequest(string storeNumber)
        {
            this.StoreNumber = storeNumber;
        }
        public string StoreNumber { get; set; }
    }
}
