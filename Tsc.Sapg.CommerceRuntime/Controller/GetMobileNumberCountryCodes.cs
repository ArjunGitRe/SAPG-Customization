using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.InternationalCustomerMessage;
using Tsc.Sapg.CommerceRuntime.Messages.PhonePrefix;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Controller
{
    public class GetMobileNumberCountryCodes:IController
    {
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetMobileNumberCountryCodesResponse> GetMobileNumberCountryCode(IEndpointContext context ,string languageId)
        {
            GetMobileNumberCountryCodesRequest request = new GetMobileNumberCountryCodesRequest(languageId);
            GetMobileNumberCountryCodesResponse response = await context.ExecuteAsync<GetMobileNumberCountryCodesResponse>(request).ConfigureAwait(false);
            return response;
        }
    }
}
