using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension;
using Microsoft.Dynamics.Commerce.Runtime.RealtimeServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime;
using Tsc.Sapg.CommerceRuntime.Messages.GetCustomerLoyaltyCard;

namespace Tsc.Sapg.CommerceRuntime.Controller
{
    public class LoyaltyCardController : IController
    {
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<LoyaltyCard> GetLoyaltyCardDetails(IEndpointContext context, string loyaltyCardNumber)
        {
            GetLoyaltyCardStatusServiceRequest request = new GetLoyaltyCardStatusServiceRequest(loyaltyCardNumber)
            {
                RetrieveFutureLoyaltyCardTiers = true,
                RetrieveRewardPointStatus = true
            };
            return (await context.ExecuteAsync<GetLoyaltyCardStatusServiceResponse>(request).ConfigureAwait(continueOnCapturedContext: false)).LoyaltyCard;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetCustomerLoyaltyCardResponse> GetLoyaltyCardData(IEndpointContext context, string AccountNumber)
        {

            GetCustomerLoyaltyCardRequest getCustomerLoyaltyCardRequest = new GetCustomerLoyaltyCardRequest(AccountNumber);
            GetCustomerLoyaltyCardResponse getCustomerLoyaltyCardResponse = await context.ExecuteAsync<GetCustomerLoyaltyCardResponse>(getCustomerLoyaltyCardRequest).ConfigureAwait(false);
           
            return new GetCustomerLoyaltyCardResponse(getCustomerLoyaltyCardResponse.LoyaltyCard);
        }
    }
}
