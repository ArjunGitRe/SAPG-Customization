using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Store
{
    public class GetStoreArabicNameDataResponse:Response
    {
        public GetStoreArabicNameDataResponse(string storeArName)
        {
            this.StoreArName = storeArName;
        }
        public string StoreArName { get; set; }
    }
}
