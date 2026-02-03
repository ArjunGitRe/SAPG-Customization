using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.RealtimeServices.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Item;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class CustomerLoyaltyRealtimeService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(UpdateLoyaltyDiscountSmsStatusRealtimeRequest),
                    typeof(UpdateLoyaltyDiscountStatusRealtimeRequest),
                    typeof(UpdateInternationalCustLoyaltyDiscountStatusRealtimeRequest)
                    
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {

            Type reqType = request.GetType();

            if (reqType == typeof(UpdateLoyaltyDiscountSmsStatusRealtimeRequest))
            {
                return await UpdatePromotionSMSRealtime((UpdateLoyaltyDiscountSmsStatusRealtimeRequest)request).ConfigureAwait(false);
            }
            else if (reqType == typeof(UpdateLoyaltyDiscountStatusRealtimeRequest))
            {
                return await UpdateLoyaltyPromotionRealtimeAsync((UpdateLoyaltyDiscountStatusRealtimeRequest)request).ConfigureAwait(false);
            }
            else if (reqType == typeof(UpdateInternationalCustLoyaltyDiscountStatusRealtimeRequest))
            {
                return await HandleUpdateInternationalCustLoyaltyDiscountStatusRealtimeRequestAsync((UpdateInternationalCustLoyaltyDiscountStatusRealtimeRequest)request).ConfigureAwait(false);
            }
           
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }

        

        private async Task<Response> HandleUpdateInternationalCustLoyaltyDiscountStatusRealtimeRequestAsync(UpdateInternationalCustLoyaltyDiscountStatusRealtimeRequest request)
        {
            bool rtsResponse = false;
            try
            {
                InvokeExtensionMethodRealtimeRequest extensionRequest = new InvokeExtensionMethodRealtimeRequest(
                           "updateLoyaltyPromotionInt",
                           request.CustomerId,
                          (int)request.Status);

                InvokeExtensionMethodRealtimeResponse response = await request.RequestContext.ExecuteAsync<InvokeExtensionMethodRealtimeResponse>(extensionRequest).ConfigureAwait(false);
                object resultValue = response.Result[0];
                if (resultValue is bool)
                {
                    rtsResponse = (bool)resultValue;
                }
            }
            catch (HeadquarterTransactionServiceException ex)
            {
                return new UpdateLoyaltyDiscountStatusRealtimeResponse(rtsResponse);
            }

            return new UpdateInternationalCustLoyaltyDiscountStatusRealtimeResponse(rtsResponse);
        }

        private async Task<Response> UpdatePromotionSMSRealtime(UpdateLoyaltyDiscountSmsStatusRealtimeRequest request)
        {
            bool rtsResponse = false;
            try
            {
                InvokeExtensionMethodRealtimeRequest extensionRequest = new InvokeExtensionMethodRealtimeRequest(
                           "updatePromotionSMS",
                           request.CustomerId,
                          (int)request.Status);

                InvokeExtensionMethodRealtimeResponse response = await request.RequestContext.ExecuteAsync<InvokeExtensionMethodRealtimeResponse>(extensionRequest).ConfigureAwait(false);
                object resultValue = response.Result[0];
                if (resultValue is bool)
                {
                    rtsResponse = (bool)resultValue;
                }
            }
            catch (HeadquarterTransactionServiceException ex)
            {
                return new UpdateLoyaltyDiscountStatusRealtimeResponse(rtsResponse);
            }

            return new UpdateLoyaltyDiscountSmsStatusRealtimeResponse(rtsResponse);
        }


        private async Task<Response> UpdateLoyaltyPromotionRealtimeAsync(UpdateLoyaltyDiscountStatusRealtimeRequest request)
        {
            bool rtsResponse = false;
            try
            {
                InvokeExtensionMethodRealtimeRequest extensionRequest = new InvokeExtensionMethodRealtimeRequest(
                       "updateLoyaltyPromotion",
                       request.CustomerId,
                      (int)request.Status);

                InvokeExtensionMethodRealtimeResponse response =
                    await request.RequestContext.ExecuteAsync<InvokeExtensionMethodRealtimeResponse>(extensionRequest).ConfigureAwait(false);
                object resultValue = response.Result[0];
                if (resultValue is bool)
                {
                    rtsResponse = (bool)resultValue;
                }
            }
            catch (HeadquarterTransactionServiceException ex)
            {
                return new UpdateLoyaltyDiscountStatusRealtimeResponse(rtsResponse);
            }
            return new UpdateLoyaltyDiscountStatusRealtimeResponse(rtsResponse);
        }

    }
}
