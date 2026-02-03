using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Enums;
using Tsc.Sapg.CommerceRuntime.Messages.Customer;
using Tsc.Sapg.CommerceRuntime.Messages.GetLoyaltySmsTemplateForSmsTypeMessage;
using Tsc.Sapg.CommerceRuntime.Messages.InternationalCustomerMessage;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount;

namespace TSC.Extensions.Runtime.ItemCustomizations.SAPG.Controllers
{

    public class CustomerLoyaltyController : IController
    {
       
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<ValidateLoyaltyCustomerOtpResponse> ValidateDiscountOtpAsync(IEndpointContext context, string customerId, string otp)
        {
            ValidateLoyaltyCustomerOtpRequest req = new ValidateLoyaltyCustomerOtpRequest(customerId, otp);
            ValidateLoyaltyCustomerOtpResponse resp = await context.ExecuteAsync<ValidateLoyaltyCustomerOtpResponse>(req).ConfigureAwait(false);

            return resp;
        }
       
        //[HttpPost]
        //[Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        //public async Task<UpdateLoyaltyPromotionRealtimeResponse> UpdateLoyaltyPromotionRealtimeAsync(IEndpointContext context, string customerId)
        //{
        //    UpdateLoyaltyPromotionRealtimeRequest req = new UpdateLoyaltyPromotionRealtimeRequest(customerId, UpdatePromotionSMSType.Send);

        //    UpdateLoyaltyPromotionRealtimeResponse resp = await context.ExecuteAsync<UpdateLoyaltyPromotionRealtimeResponse>(req).ConfigureAwait(false);

        //    return resp;
        //}

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<InternationalCustomerCheckResponse> InternationalCustomerCheckAsync(IEndpointContext context, string customerId)
        {
            InternationalCustomerCheckRequest request = new InternationalCustomerCheckRequest(customerId);
            InternationalCustomerCheckResponse response = await context.ExecuteAsync<InternationalCustomerCheckResponse>(request).ConfigureAwait(false);
            return response;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<string> GetInternationalCustomerLoyaltyDiscount(IEndpointContext context)
        {
            GetLoyaltyDiscountMappingForSmsTypeDataRequest request = new GetLoyaltyDiscountMappingForSmsTypeDataRequest(LoyaltySMSType.SmsForInternationalCustomer);
            GetLoyaltyDiscountMappingForSmsTypeDataResponse response = await context.ExecuteAsync<GetLoyaltyDiscountMappingForSmsTypeDataResponse>(request).ConfigureAwait(false);
            return response.LoyaltyDiscountMapping == null ? "" : response.LoyaltyDiscountMapping.Affiliation;
        }     
    }
}
