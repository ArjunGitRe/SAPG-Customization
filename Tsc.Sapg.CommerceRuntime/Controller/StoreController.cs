using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Customer;
using Tsc.Sapg.CommerceRuntime.Messages.GetA4Header;
using Tsc.Sapg.CommerceRuntime.Messages.Item;
using Tsc.Sapg.CommerceRuntime.Messages.Report;
using Tsc.Sapg.CommerceRuntime.Messages.Store;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Controller
{
    public class StoreController: IController
    {
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<string> GetStoreDefaultCustomerAccount(IEndpointContext context, string StoreId)
        {
            GetDefaultStoreCustomerDataRequest request = new GetDefaultStoreCustomerDataRequest(StoreId);
            GetDefaultStoreCustomerDataResponse response = await context.ExecuteAsync<GetDefaultStoreCustomerDataResponse>(request).ConfigureAwait(false);
            return response.CustomerId;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<string> GetStoreTaxNumber(IEndpointContext context, string storeNumber)
        {
            TaxNumberRequest request = new TaxNumberRequest(storeNumber);
            TaxNumberResponse response = await context.ExecuteAsync<TaxNumberResponse>(request).ConfigureAwait(false);
            return response.TaxNumber;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetItemNameProductsDataResponse> GetStoreItemName(IEndpointContext context, ItemNameRequest productIds)
        {
            GetItemNameProductsDataRequest getNameRequest = new GetItemNameProductsDataRequest(productIds.listItems);
            GetItemNameProductsDataResponse productNamesResponse = await context.ExecuteAsync<GetItemNameProductsDataResponse>(getNameRequest).ConfigureAwait(false);
            return productNamesResponse;
        }
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<CustomerCountryResponse> GetCustomerCountyName(IEndpointContext context, string custId)
        {
            CustomerCountryRequest getNameRequest = new CustomerCountryRequest(custId);
            CustomerCountryResponse countyNamesResponse = await context.ExecuteAsync<CustomerCountryResponse>(getNameRequest).ConfigureAwait(false);
            return new CustomerCountryResponse(countyNamesResponse.Country); 
        }
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetCustomerTRNResponse> GetCustomerTRN(IEndpointContext context, string custId)
        {
            GetCustomerTRNRequest getCustTrnRequest = new GetCustomerTRNRequest(custId);
            GetCustomerTRNResponse custTrnResponse = await context.ExecuteAsync<GetCustomerTRNResponse>(getCustTrnRequest).ConfigureAwait(false);
            return custTrnResponse;
        }
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<GetA4HeaderResponse> GetA4Header(IEndpointContext context, string storeId)
        {
           GetA4HeaderRequest getA4HeaderRequest = new GetA4HeaderRequest(storeId);
            GetA4HeaderResponse a4HeaderResponse = await context.ExecuteAsync<GetA4HeaderResponse>(getA4HeaderRequest).ConfigureAwait(false);
           
            return a4HeaderResponse;
        }
    }
}
