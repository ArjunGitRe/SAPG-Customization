using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension;
using Tsc.Sapg.CommerceRuntime.Messages.InventoryBatch;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyAmount;

namespace Tsc.Sapg.CommerceRuntime.Service
{
    public class CalculateLoyaltyAmountService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] {
                    typeof(CalculateLoyaltyAmountRequest)
                   
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {

            if (request is CalculateLoyaltyAmountRequest calculateLoyaltyAmountRequest)
            {
                return await CalculateLoyaltyAmount(calculateLoyaltyAmountRequest).ConfigureAwait(false);
            }
          
          
            throw new NotImplementedException();
        }

        private async Task<Response> CalculateLoyaltyAmount(CalculateLoyaltyAmountRequest request)
        {
            try
            {


                QueryResultSettings queryResultSettings = QueryResultSettings.AllRecords;
                GetLoyaltySchemeLineRedeemDataRequest loyaltyReq = new GetLoyaltySchemeLineRedeemDataRequest(request.RequestContext.GetChannel().RecordId, request.LoyaltyCardId, request.RewardPointId, null);
                loyaltyReq.QueryResultSettings = queryResultSettings;
                var response = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<LoyaltySchemeLineRedeem>>(loyaltyReq).ConfigureAwait(false);


                if (response.PagedEntityCollection.Results.Count == 1)
                {

                    if (LoyaltyRewardPointType.Amount == response.PagedEntityCollection.Results.First().FromRewardPointType)
                    {
                        decimal value = request.AvailableBalance / response.PagedEntityCollection.First().FromRewardPointAmountQuantity * response.PagedEntityCollection.First().ToRewardAmountQuantity;

                        GetRoundedValueServiceRequest getRoundedValueServiceRequest = new GetRoundedValueServiceRequest(value, request.RequestContext.GetDeviceConfiguration().Currency);
                        GetRoundedValueServiceResponse resp = await request.RequestContext.ExecuteAsync<GetRoundedValueServiceResponse>(getRoundedValueServiceRequest).ConfigureAwait(false);
                        return new CalculateLoyaltyAmountResponse(resp.RoundedValue, "");

                    }
                    else
                    {
                        return new CalculateLoyaltyAmountResponse(0, "Type differs");
                    }
                }
               return new CalculateLoyaltyAmountResponse(0, "more than one card");
            }
            catch (Exception ex)
            {
                throw (ex);
            }

        }
       
    }
}