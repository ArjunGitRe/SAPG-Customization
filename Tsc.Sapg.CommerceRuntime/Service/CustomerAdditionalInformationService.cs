using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension;

namespace Tsc.Sapg.CommerceRuntime.Service
{
    public class CustomerAdditionalInformationService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get {
                return new[] {
                    typeof(CreateOrUpdateCustomerAdditionalInformationRequest)
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {
            
            if(request is CreateOrUpdateCustomerAdditionalInformationRequest createOrUpdateAdditionalInformation)
            {
                return await HandleCreateOrUpdateCustomerAdditionalInformationRequestAsync(createOrUpdateAdditionalInformation).ConfigureAwait(false);
            }
            throw new NotImplementedException();
        }

        private async Task<Response> HandleCreateOrUpdateCustomerAdditionalInformationRequestAsync(CreateOrUpdateCustomerAdditionalInformationRequest request)
        {
            GetCustomerAdditionalInformationRequest getAdditionalInfoRequest = new GetCustomerAdditionalInformationRequest(request.AdditionalInformaiton.AccountNumber);
            GetCustomerAdditionalInformationResponse getAdditionalInfoResponse = await request.RequestContext.ExecuteAsync<GetCustomerAdditionalInformationResponse>(getAdditionalInfoRequest).ConfigureAwait(false);
            
            if(getAdditionalInfoResponse.CustAdditionalInfo != null)
            {
                UpdateCustomerAdditionalInformationDataRequest requestCustInfo = new UpdateCustomerAdditionalInformationDataRequest(request.AdditionalInformaiton);
                UpdateCustomerAdditionalInformationDataResponse response = await request.RequestContext.ExecuteAsync<UpdateCustomerAdditionalInformationDataResponse>(requestCustInfo).ConfigureAwait(false);

            }
            else
            {
                SaveCustomerAdditionalInformationDataRequest requestCustAddInfo = new SaveCustomerAdditionalInformationDataRequest(request.AdditionalInformaiton);
                SaveCustomerAdditionalInformationDataResponse response = await request.RequestContext.ExecuteAsync<SaveCustomerAdditionalInformationDataResponse>(requestCustAddInfo).ConfigureAwait(false);
            }

            return new CreateOrUpdateCustomerAdditionalInformationResponse();

        }
    }
}
