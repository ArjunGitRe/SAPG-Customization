using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Store
{
    public class GetStoreNameDataResponse:Response
    {
        public GetStoreNameDataResponse(string storeName)
        {
            this.StoreName = storeName;
        }
        public string StoreName { get; set; }
    }
}
