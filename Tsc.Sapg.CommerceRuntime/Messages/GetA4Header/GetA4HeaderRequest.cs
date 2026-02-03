using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetA4Header
{
    public class GetA4HeaderRequest:Request
    {
        public GetA4HeaderRequest(string storeId)
        {
            this.StoreId = storeId; 
        }
        public string StoreId { get; set; }
    }
}
