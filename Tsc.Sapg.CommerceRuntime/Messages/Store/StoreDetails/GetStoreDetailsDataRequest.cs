using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Store
{
    public class GetStoreDetailsDataRequest : Request
    {
        public GetStoreDetailsDataRequest(string storeId)
        {
            StoreId = storeId;

        }
        public string StoreId { get; set; }
    }
}
