using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TSC.CashHandOver.CRT.Messages.CashHandOver;

namespace TSC.CashHandOver.CRT.Controllers
{
    public class ReceiptController : IController
    {
        [HttpGet]
        [Authorization(CommerceRoles.Application, CommerceRoles.Customer, CommerceRoles.Device, CommerceRoles.Employee, CommerceRoles.Storefront)]
        public async Task<GetRecepitPrintDetailsResponse> GetRecepitPrintDetails(IEndpointContext context)
        {
            var queryResultSettings = QueryResultSettings.SingleRecord;
            queryResultSettings.Paging = new PagingInfo(10);
            //  GetRecepitPrintDetailsResponse printDetailsResponse = new GetRecepitPrintDetailsResponse;
            var request = new GetRecepitPrintDetailsRequest() { QueryResultSettings = queryResultSettings };
            var response = await context.ExecuteAsync<GetRecepitPrintDetailsResponse>(request).ConfigureAwait(false);
            return response;
        }

    }
}
