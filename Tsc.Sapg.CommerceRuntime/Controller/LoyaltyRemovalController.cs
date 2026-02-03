//using Microsoft.Dynamics.Commerce.Runtime.DataModel;
//using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading.Tasks;
//using Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension;
//using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount;

//namespace Tsc.Sapg.CommerceRuntime.Controller
//{
//    public class LoyaltyRemovalController : IController
//    {
//        [HttpPost]
//        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
//        public async Task<RemoveLoyaltyLineResponse> RemoveLoyaltyLine(IEndpointContext context, string cartId)
//        {

//            RemoveLoyaltyLineRequest request = new RemoveLoyaltyLineRequest(cartId);
//            RemoveLoyaltyLineResponse response = await context.ExecuteAsync<RemoveLoyaltyLineResponse>(request).ConfigureAwait(false);
//            return response;
//        }
//    }
//}
