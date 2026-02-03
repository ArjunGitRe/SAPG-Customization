using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.Store
{
    public class GetAffiliationDataRequest:Request
    {
        public GetAffiliationDataRequest(string affiliationName)
        {
            this.AffiliationName = affiliationName;   
        }
        public string AffiliationName { get; set; }
    }
}
