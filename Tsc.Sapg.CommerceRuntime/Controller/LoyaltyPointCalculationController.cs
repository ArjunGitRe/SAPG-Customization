using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using Microsoft.Dynamics.Retail.Diagnostics.Extensions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Country;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyAmount;

namespace Tsc.Sapg.CommerceRuntime.Controller
{
    public class LoyaltyPointCalculationController : IController
    {
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<CalculateLoyaltyAmountResponse> CalculateLoyaltyAmount(IEndpointContext context, string loyaltycardId, decimal availabaleBalance, string rewardPointId)
        {
            CalculateLoyaltyAmountRequest request = new CalculateLoyaltyAmountRequest(loyaltycardId, availabaleBalance, rewardPointId);
            CalculateLoyaltyAmountResponse response = await context.ExecuteAsync<CalculateLoyaltyAmountResponse>(request).ConfigureAwait(false);
            return response;

        }

    
    }
}
