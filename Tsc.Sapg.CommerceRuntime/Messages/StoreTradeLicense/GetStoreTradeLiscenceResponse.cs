using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.StoreTradeLicense
{
    public class GetStoreTradeLiscenceResponse:Response
    {
        public GetStoreTradeLiscenceResponse(string storeTradeLiscence)
        {
            this.StoreTradeLiscence = storeTradeLiscence;
        }
        public string StoreTradeLiscence { get; set; }
    }
}
