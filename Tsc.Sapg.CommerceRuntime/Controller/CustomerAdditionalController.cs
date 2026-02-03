using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.Data;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Controller
{
    public class CustomerAdditionalController:IController
    {

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetCustomersAdditionalInformationResponse> GetCustomersDetails(IEndpointContext context, List<string> accountNumber)
        {
            GetCustomersAdditionalInformationRequest request = new GetCustomersAdditionalInformationRequest(accountNumber);
            GetCustomersAdditionalInformationResponse response = await context.ExecuteAsync<GetCustomersAdditionalInformationResponse>(request).ConfigureAwait(false);
            return response;
        }
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetCustomerAdditionalInformationResponse> GetCustomerDetails(IEndpointContext context, string accountNumber)
        {
            GetCustomerAdditionalInformationRequest request = new GetCustomerAdditionalInformationRequest(accountNumber);
            GetCustomerAdditionalInformationResponse response = await context.ExecuteAsync<GetCustomerAdditionalInformationResponse>(request).ConfigureAwait(false);
            return response;
        }

    }
}
