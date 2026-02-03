using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using Microsoft.Dynamics.Commerce.Runtime;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System.Linq;
using TSC.CommerceExtensions;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class CustomReceiptService : IRequestHandlerAsync
    {
        /// <summary>
        /// Gets the collection of supported request types by this handler.
        /// </summary>
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetReceiptServiceRequest)
                    //typeof(GetEmailReceiptServiceRequest),
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {
            if (request is GetReceiptServiceRequest getReceiptServiceRequest)
            {
                return await HandleGetReceiptServiceRequestAsync(getReceiptServiceRequest).ConfigureAwait(false);
            }
            throw new NotSupportedException(string.Format("Request '{0}' is not supported.", request.GetType()));
        }

        private async Task<Response> HandleGetReceiptServiceRequestAsync(GetReceiptServiceRequest request)
        {
            GetReceiptServiceResponse originalReceiptsResponse = await this.ExecuteNextAsync<GetReceiptServiceResponse>(request).ConfigureAwait(false);

            List<Receipt> receipts = originalReceiptsResponse.Receipts.ToList();
            if(!request.IsCopy && !request.IsPreview)
            {
                /*GetDeviceConfigurationRequest getDeviceConfigurationRequest = new GetDeviceConfigurationRequest();
                GetDeviceConfigurationResponse deviceConfigResp = await request.RequestContext.ExecuteAsync<GetDeviceConfigurationResponse>(getDeviceConfigurationRequest).ConfigureAwait(false);
                if (deviceConfigResp.DeviceConfiguration.GetIsVoucherEnabled())
                {
                    ReceiptRetrievalCriteria retrievalCriteria = new ReceiptRetrievalCriteria();
                    retrievalCriteria.ReceiptType = ReceiptType.CustomReceipt1;
                    retrievalCriteria.HardwareProfileId = request.HardwareProfileId;
                    GetCustomReceiptsRequest getCustomReceiptsRequest = new GetCustomReceiptsRequest(request.SalesOrder.Id, retrievalCriteria);
                    GetReceiptResponse getReceiptResponse = await request.RequestContext.Runtime.ExecuteAsync<GetReceiptResponse>(getCustomReceiptsRequest, request.RequestContext).ConfigureAwait(false);
                }*/
            }
            return new GetReceiptServiceResponse(receipts.AsReadOnly());
        }
    }
}
