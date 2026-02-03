using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.GetCustomerLoyaltyCard
{
    public class GetCustomerLoyaltyCardResponse:Response
    {
        public GetCustomerLoyaltyCardResponse(PagedResult<LoyaltyCard> loyaltyCard)
        {
            this.LoyaltyCard = loyaltyCard; 
        }
        public PagedResult<LoyaltyCard> LoyaltyCard { get; set; }
    }
}
