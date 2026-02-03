using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.GetStaffDiscountMessage;
using Tsc.Sapg.CommerceRuntime.Messages.RemoveStaffDiscountMessage;

using Tsc.Sapg.CommerceRuntime.Messages.UpdateStaffDiscount;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Controller
{//[ComVisible(false)]
    [RoutePrefix("StaffDiscount")]
    [BindEntity(typeof(StaffDiscount))]
    public class StaffDiscountController : IController
    {
        
        [HttpPost]
        [Authorization(CommerceRoles.Device, CommerceRoles.Employee, CommerceRoles.Application)]
        public async Task<StaffDiscount> GetStaffDiscount(IEndpointContext context, string StaffId)
        {
            if (StaffId == null)
            {

            }

            string staffId = StaffId;
            var request = new GetStaffDiscountRequest(staffId);
            var response = await context.ExecuteAsync<GetStaffDiscountResponse>(request).ConfigureAwait(false);
            return response.Discount;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Device, CommerceRoles.Employee, CommerceRoles.Application)]
        public async Task<string> UpdateStaffDiscountLimit(IEndpointContext context, string StaffId, decimal DiscountAmount, string TransactionId, decimal TransactionAmount)
        {
            string staffId = StaffId;
            decimal discAmount = DiscountAmount;
            string transactionId = TransactionId;
            decimal transAmount = TransactionAmount;

            var request = new UpdateStaffDiscountLimitRequest(staffId, discAmount, transactionId, transAmount);
            var response = await context.ExecuteAsync<UpdateStaffDiscountLimitResponse>(request).ConfigureAwait(false);
            return response.Status;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Anonymous, CommerceRoles.Customer, CommerceRoles.Device, CommerceRoles.Employee)]
        public async Task<string> RemoveDiscount(IEndpointContext context, string CartId, string DiscountCode)
        {
            string cartId = CartId;
            string discountCode = DiscountCode;

            var request = new RemoveDiscountRequest(cartId, discountCode);
            var response = await context.ExecuteAsync<RemoveDiscountResponse>(request).ConfigureAwait(false);

            return response.Status;

        }

        

    }
}
