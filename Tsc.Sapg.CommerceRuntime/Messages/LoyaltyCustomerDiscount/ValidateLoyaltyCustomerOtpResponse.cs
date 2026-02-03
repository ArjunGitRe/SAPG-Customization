using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount
{
    public class ValidateLoyaltyCustomerOtpResponse : Response
    {
        public ValidateLoyaltyCustomerOtpResponse(bool valid, string message, string affiliationName, PagedResult<Affiliation> affiliation)
        {
            Valid = valid;
            Message = message;
            AffiliationName = affiliationName;
            this.Affiliation = affiliation;
        }
        public bool Valid { get; set; }
        public string Message { get; set; }
        public string AffiliationName { get; set; }
        public PagedResult<Affiliation> Affiliation { get; set; }
    }
}
