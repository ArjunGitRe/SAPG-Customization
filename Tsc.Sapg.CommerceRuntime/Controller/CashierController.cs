namespace TSC.CashHandOver.CRT.Controllers
{
    using Microsoft.Dynamics.Commerce.Runtime;
    using Microsoft.Dynamics.Commerce.Runtime.DataModel;
    using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
    using Microsoft.Dynamics.Commerce.Runtime.Messages;
    using System.Threading.Tasks;
    using TSC.CashHandOver.CRT.DataModel;
    using TSC.CashHandOver.CRT.Messages.CashHandOver;

    [RoutePrefix("Cashier")]
    [BindEntity(typeof(Cashier))]
    public class CashierController : IController
    {

        [HttpPost]
        [Authorization(CommerceRoles.Device, CommerceRoles.Employee)]
        public async Task<PagedResult<Cashier>> GetAllCashiers(IEndpointContext context, string StoreNumber, QueryResultSettings queryResultSettings)
        {
            var request = new GetAllCashiersDataRequest(StoreNumber);
            var response = await context.ExecuteAsync<GetAllCashiersDataResponse>(request).ConfigureAwait(false);
            return new PagedResult<Cashier>(response.Cashiers.AsReadOnly());
        }

        [HttpPost]
        [Authorization(CommerceRoles.Device, CommerceRoles.Employee)]
        public async Task<ValidateCashierResponse> ValidateCashier(IEndpointContext context, string cashierIn, string cashierOut)
        {
            var request = new ValidateCashierRequest(cashierIn, cashierOut);
            var response = await context.ExecuteAsync<ValidateCashierResponse>(request).ConfigureAwait(false);
            return response;
        }


    }
}
