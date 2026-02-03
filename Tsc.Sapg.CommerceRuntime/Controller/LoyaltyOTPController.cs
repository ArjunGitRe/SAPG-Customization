using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Customer.ExternalApp;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp.Data;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp.ExternalApp;
using Tsc.Sapg.CommerceRuntime.Model;
using Tsc.Sapg.CommerceRuntime.Model.ExternalApp;

namespace Tsc.Sapg.CommerceRuntime.Controller
{
    public class LoyaltyOTPController : IController
    {
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<UpdateLoyaltyOtpUsedDataResponse> UpdateLoyaltyPaymentOTPUsed(IEndpointContext context, string customerId, string otp)
        {
            UpdateLoyaltyOtpUsedDataRequest req = new UpdateLoyaltyOtpUsedDataRequest(customerId, otp);
            UpdateLoyaltyOtpUsedDataResponse resp = await context.ExecuteAsync<UpdateLoyaltyOtpUsedDataResponse>(req).ConfigureAwait(false);
            return resp;
        }

        //[HttpPost]
        //[Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        //public async Task<GenerateLoyaltyPaymentOtpResponse> GenerateLoyaltyPaymentOtp(IEndpointContext context, LoyaltyPaymentOtp loyaltyPaymentOtpModel)
        //{
        //    GenerateLoyaltyPaymentOtpRequest req = new GenerateLoyaltyPaymentOtpRequest(loyaltyPaymentOtpModel);
        //    GenerateLoyaltyPaymentOtpResponse resp = await context.ExecuteAsync<GenerateLoyaltyPaymentOtpResponse>(req).ConfigureAwait(false);
        //    return resp;
        //}

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<NullResponse> GenerateLoyaltyPaymentOtpAndSendSms(IEndpointContext context, LoyaltyPaymentOtp loyaltyPaymentOtpModel,string phone)
        {
            GenerateLoyaltyPaymentOtpAndSendSmsRequest req = new GenerateLoyaltyPaymentOtpAndSendSmsRequest(loyaltyPaymentOtpModel,phone);
            GenerateLoyaltyPaymentOtpAndSendSmsResponse resp = await context.ExecuteAsync<GenerateLoyaltyPaymentOtpAndSendSmsResponse>(req).ConfigureAwait(false);
            return NullResponse.Instance;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application)]
        public async Task<ValidateLoyaltyPaymentOtpResponse> ValidateLoyaltyPaymentOtp(IEndpointContext context, string customerId, string otp, string transactionId, string loyaltyCardId, decimal amountPaid)
        {
            ValidateLoyaltyPaymentOtpRequest request = new ValidateLoyaltyPaymentOtpRequest(customerId, otp, transactionId, loyaltyCardId, amountPaid);
            ValidateLoyaltyPaymentOtpResponse response = await context.ExecuteAsync<ValidateLoyaltyPaymentOtpResponse>(request).ConfigureAwait(false);
            return response;
        }

        /// <summary>
        /// To get customer discount otp and to access from another app using api
        /// </summary>
        /// <param name="context"></param>
        /// <returns> list of values</returns>
        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application, CommerceRoles.Anonymous)]
        public async Task<SearchLoyaltyCustomerDiscountOtpResponse> SearchLoyaltyCustomerDiscountOtpDetails(IEndpointContext context, DataTableModel searchModel)
        {
            SearchLoyaltyCustomerDiscountOtpRequest request = new SearchLoyaltyCustomerDiscountOtpRequest(searchModel);
            SearchLoyaltyCustomerDiscountOtpResponse response = await context.ExecuteAsync<SearchLoyaltyCustomerDiscountOtpResponse>(request).ConfigureAwait(false);
            return response;
        }

        [HttpPost]
        [Authorization(CommerceRoles.Employee, CommerceRoles.Device, CommerceRoles.Application, CommerceRoles.Anonymous)]
        public async Task<SearchLoyaltyPaymentOtpResponse> SearchLoyaltyPaymentOtpDetails(IEndpointContext context, DataTableModel searchModel)
        {
            SearchLoyaltyPaymentOtpRequest request = new SearchLoyaltyPaymentOtpRequest(searchModel);
            SearchLoyaltyPaymentOtpResponse response = await context.ExecuteAsync<SearchLoyaltyPaymentOtpResponse>(request).ConfigureAwait(false);
            return response;
        }

    }
}
