using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.City;
using Tsc.Sapg.CommerceRuntime.Messages.Country;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerAdddress;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension;
using Tsc.Sapg.CommerceRuntime.Messages.Gender;
using Tsc.Sapg.CommerceRuntime.Messages.Info;

namespace Tsc.Sapg.CommerceRuntime.Controller
{
    public class AddressController: IController
    {
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetCountryRegionsDataResponse> GetCountryRegionDetails(IEndpointContext context, string languageId)
        {
            
            GetCountryRegionsDataRequest request = new GetCountryRegionsDataRequest(languageId);
            GetCountryRegionsDataResponse response = await context.ExecuteAsync<GetCountryRegionsDataResponse>(request).ConfigureAwait(false);
            return response;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetAddressCityDataResponse> GetCityDetails(IEndpointContext context, string regionId)
        {
            
            GetAddressCityDataRequest request = new GetAddressCityDataRequest(regionId);
            GetAddressCityDataResponse response = await context.ExecuteAsync<GetAddressCityDataResponse>(request).ConfigureAwait(false);
            return response;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetMarketingChannelInformationResponse> GetInfoDetails(IEndpointContext context, string typeId)
        {

            GetMarketingChannelInformationRequest request = new GetMarketingChannelInformationRequest();
            GetMarketingChannelInformationResponse response = await context.ExecuteAsync<GetMarketingChannelInformationResponse>(request).ConfigureAwait(false);
            return response;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetGenderDetailsResponse> GetGenderDetails(IEndpointContext context)
        {

            GetGenderDetailsRequest request = new GetGenderDetailsRequest();
            GetGenderDetailsResponse response = await context.ExecuteAsync<GetGenderDetailsResponse>(request).ConfigureAwait(false);
            return response;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetCustomerAddressResponse> GetCustomerAddress(IEndpointContext context,string accountNum)
        {

            GetCustomerAddressRequest request = new GetCustomerAddressRequest(accountNum);
            GetCustomerAddressResponse response = await context.ExecuteAsync<GetCustomerAddressResponse>(request).ConfigureAwait(false);
            return response;
        }
    }
}
