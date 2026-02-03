using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace Tsc.Sapg.CommerceRuntime.Messages.Customer
{
    public class GetDefaultStoreCustomerDataRequest:Request
    {
        public GetDefaultStoreCustomerDataRequest(string storeId)
        {
            this.StoreId = storeId;
        }
        public string StoreId { get; set; }
    }
}
