using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher;

namespace Tsc.Sapg.CommerceRuntime.Trigger
{
    public class SaveSalesTransactionVoucherTrigger : IRequestTriggerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] {
                    typeof(SaveSalesTransactionDataRequest)
                };
            }
        }

        public async Task OnExecuted(Request request, Response response)
        {
            
        }

        public async Task OnExecuting(Request request)
        {
            if(request is SaveSalesTransactionDataRequest saveSalesTransactionDataRequest)
            {
                long channelId = request.RequestContext.GetChannel().RecordId;
                GetConfigurationParametersDataRequest getConfigurationParametersDataRequest =
                    new GetConfigurationParametersDataRequest(channelId);
                EntityDataServiceResponse<RetailConfigurationParameter> configResponse =
                    await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(getConfigurationParametersDataRequest).ConfigureAwait(false);
                RetailConfigurationParameter voucherDiscountConfig = configResponse.Where(x => x.Name.ToUpper() == "TSC_THRESHOLD_VOUCHER_ENABLED").FirstOrDefault();
                if (voucherDiscountConfig != null && voucherDiscountConfig.Value == "1")
                {
                    CalculateThresholdVoucherRequest calculateVoucher = new CalculateThresholdVoucherRequest(saveSalesTransactionDataRequest.SalesTransaction.Id, saveSalesTransactionDataRequest.SalesTransaction);
                    CalculateThresholdVoucherResponse calculateVoucherResponse =
                        await request.RequestContext.ExecuteAsync<CalculateThresholdVoucherResponse>(calculateVoucher).ConfigureAwait(false);
                }
            }
        }
    }
}
