using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher;
using Tsc.Sapg.CommerceRuntime.Models.Receipt;
using Tsc.Sapg.CommerceRuntime.Services;
using System.Linq;
using Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data;

namespace Tsc.Sapg.CommerceRuntime.Controller
{
    public class ThresholdVoucherController : IController
    {
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<CalculateCartThresholdVoucherResponse> GetVoucherDiscount(IEndpointContext context, Cart cart)
        {
            long channelId = cart.ChannelId;
            GetConfigurationParametersDataRequest getConfigurationParametersDataRequest =
                new GetConfigurationParametersDataRequest(channelId);
            EntityDataServiceResponse<RetailConfigurationParameter> configResponse =
                await context.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(getConfigurationParametersDataRequest).ConfigureAwait(false);
            RetailConfigurationParameter voucherDiscountConfig = configResponse.Where(x => x.Name.ToUpper() == "TSC_THRESHOLD_VOUCHER_ENABLED").FirstOrDefault();
            if (voucherDiscountConfig != null && voucherDiscountConfig.Value == "1")
            {
                CalculateCartThresholdVoucherRequest calculateVoucher = new CalculateCartThresholdVoucherRequest(cart);
                CalculateCartThresholdVoucherResponse calculateVoucherResponse =
                    await context.ExecuteAsync<CalculateCartThresholdVoucherResponse>(calculateVoucher).ConfigureAwait(false);
                return calculateVoucherResponse;
            }
            return new CalculateCartThresholdVoucherResponse(false, 0);
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<AddThresholdVoucherToCartResponse> RedeemThresholdVoucher(IEndpointContext context, string voucherCode, string cartId)
        {
            AddThresholdVoucherToCartRequest request = new AddThresholdVoucherToCartRequest(voucherCode, cartId);
            AddThresholdVoucherToCartResponse response = await context.ExecuteAsync<AddThresholdVoucherToCartResponse>(request).ConfigureAwait(false);
            return response;
        }

        //[HttpPost]
        //[Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        //public async Task<SaveAndUpdateThresholdVoucherRedeemedDataResponse> SaveandUpdateAsRedeemed(IEndpointContext context, Cart cart)
        //{
        //    SaveAndUpdateThresholdVoucherRedeemedDataRequest redeemedRequest = new SaveAndUpdateThresholdVoucherRedeemedDataRequest(cart);
        //    SaveAndUpdateThresholdVoucherRedeemedDataResponse redeemedResponse = await context.ExecuteAsync<SaveAndUpdateThresholdVoucherRedeemedDataResponse>(redeemedRequest).ConfigureAwait(false);
        //    return redeemedResponse;
        //}

    }
}
