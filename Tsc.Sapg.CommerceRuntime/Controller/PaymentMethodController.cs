
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using TSC.CashHandOver.CRT.DataModel;
using TSC.CashHandOver.CRT.Messages.CashHandOver;

namespace TSC.CashHandOver.CRT.Controllers
{
    //[RoutePrefix("PaymentMethod")]
    //[BindEntity(typeof(PaymentMethod)),(typeof(CashDenominations))]
    public class PaymentMethodController : IController
    {
        [HttpGet]
        [Authorization(CommerceRoles.Application, CommerceRoles.Customer, CommerceRoles.Device, CommerceRoles.Employee, CommerceRoles.Storefront)]
        public async Task<PagedResult<PaymentMethod>> GetAllPaymentMethods(IEndpointContext context)
        {
            var queryResultSettings = QueryResultSettings.AllRecords;
            //queryResultSettings.Paging = new PagingInfo(10);

            var request = new GetPaymentMethodRequest() { QueryResultSettings = queryResultSettings };
            var response = await context.ExecuteAsync<GetPaymentMethodResponse>(request).ConfigureAwait(false);
            return new PagedResult<PaymentMethod>(response.PaymentMethods.AsReadOnly());
        }


        [HttpGet]
        [Authorization(CommerceRoles.Application, CommerceRoles.Customer, CommerceRoles.Device, CommerceRoles.Employee, CommerceRoles.Storefront)]
        public async Task<PagedResult<CashDenominations>> GetCashDenominationsByCurrency(IEndpointContext context, string curencyType)
        {
            var queryResultSettings = QueryResultSettings.AllRecords;
           // queryResultSettings.Paging = new PagingInfo(10);

            var request = new GetDenominationByCurrencyRequest(curencyType) { QueryResultSettings = queryResultSettings };
            var response = await context.ExecuteAsync<GetDenominationByCurrencyResponse>(request).ConfigureAwait(false);
            return new PagedResult<CashDenominations>(response.CashDenomination.AsReadOnly());
        }

        [HttpPost]
        [Authorization(CommerceRoles.Application, CommerceRoles.Customer, CommerceRoles.Device, CommerceRoles.Employee, CommerceRoles.Storefront)]

        public async Task<InsertCashHandOverDetailsResponse> SaveCashHandOverDetails(IEndpointContext context, CashHandOverHeader cashHandOverHeader)
        {
            InsertCashHandOverDetailsResponse data = new InsertCashHandOverDetailsResponse("", "");
            try
            {
                InsertCashHandOverDetailsRequest createRequest = new InsertCashHandOverDetailsRequest(cashHandOverHeader);
                data = await context.ExecuteAsync<InsertCashHandOverDetailsResponse>(createRequest).ConfigureAwait(false);

                data.Status = data.Status;
                data.Message = data.Message;

            }
            catch (Exception ex)
            {
                data.Status = "error";
                data.Message = ex.Message;
            }
            return data;
        }


    }
}
