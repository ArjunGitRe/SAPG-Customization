using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsc.Sapg.CommerceRuntime.Trigger
{
    public class FillInLoyaltyRewardPointLinesForSalesServiceTrigger : IRequestTriggerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get { return new[] { typeof(FillInLoyaltyRewardPointLinesForSalesServiceRequest) }; }
        }

        public async Task OnExecuted(Request request, Response response)
        {

            ThrowIf.Null(request, "request");
            var loyaltyRewardPointSalesServiceRequest = (FillInLoyaltyRewardPointLinesForSalesServiceRequest)request;
            SalesTransaction salesTransaction = loyaltyRewardPointSalesServiceRequest.SalesTransaction;

            if (salesTransaction.LoyaltyRewardPointLines != null)
            {


                // Find the redeemed reward lines in the transaction and calculate the total redeemed reward points
                List<LoyaltyRewardPointLine> redeemLoyaltyRewardPointLines = salesTransaction.LoyaltyRewardPointLines.Where<LoyaltyRewardPointLine>(line => line.EntryType == LoyaltyRewardPointEntryType.Redeem).ToList();
                 decimal transWiseExtraPoints = 0;
                if (redeemLoyaltyRewardPointLines.Count > 0)
                {
                    foreach (var rewardPointLine in salesTransaction.LoyaltyRewardPointLines)
                    {
                       
                        List<LoyaltyRewardPointLine> redeemLoyaltyRewardPoint = new List<LoyaltyRewardPointLine>();

                        if (rewardPointLine.EntryType == LoyaltyRewardPointEntryType.Redeem)
                        {
                            redeemLoyaltyRewardPoint.Add(rewardPointLine);
                        }

                        if (redeemLoyaltyRewardPoint.Count > 0)
                        {
                            decimal redeemedLineTransAmount = 0;
                            foreach (var rewardPoint in redeemLoyaltyRewardPoint)
                            {
                                GetLoyaltySchemeLineRedeemDataRequest loyaltyRedeemLineSchemeReq = new GetLoyaltySchemeLineRedeemDataRequest(request.RequestContext.GetChannel().RecordId, redeemLoyaltyRewardPointLines[0].LoyaltyCardNumber, redeemLoyaltyRewardPointLines[0].RewardPointId, null);
                                loyaltyRedeemLineSchemeReq.QueryResultSettings = QueryResultSettings.AllRecords;
                                var loyaltyRedeemLineSchemeRes = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<LoyaltySchemeLineRedeem>>(loyaltyRedeemLineSchemeReq).ConfigureAwait(false);
                                decimal toRewardAmountQuantity = loyaltyRedeemLineSchemeRes.PagedEntityCollection.Results[0].ToRewardAmountQuantity;
                                decimal fromRewardPointAmountQuantity = loyaltyRedeemLineSchemeRes.PagedEntityCollection.Results[0].FromRewardPointAmountQuantity;
                                //  totalReedeemedPoints += rewardPointLine.RewardPointAmountQuantity;
                                redeemedLineTransAmount = rewardPointLine.RewardPointAmountQuantity * -1 / fromRewardPointAmountQuantity * toRewardAmountQuantity;
                                transWiseExtraPoints += redeemedLineTransAmount / loyaltyRewardPointSalesServiceRequest.EarnSchemeLines.First().FromActivityAmountQuantity * loyaltyRewardPointSalesServiceRequest.EarnSchemeLines.First().ToRewardPointAmountQuantity;

                            }
                        }

                        List<LoyaltyRewardPointLine> earnLoyaltyRewardPointLine = new List<LoyaltyRewardPointLine>();
                        if (rewardPointLine.EntryType == LoyaltyRewardPointEntryType.Earn)
                        {
                            earnLoyaltyRewardPointLine.Add(rewardPointLine);
                        }
                        if (earnLoyaltyRewardPointLine.Count > 0)
                        {
                            earnLoyaltyRewardPointLine.FirstOrDefault().RewardPointAmountQuantity -= transWiseExtraPoints;
                        }
                        //redeemLoyaltyRewardPoint.Clear();
                        //earnLoyaltyRewardPointLine.Clear();
                    }
                    // Calculate the number of extra earned points for every redeemed point.
                    // If the earning rules stated that for every $1 spent, the user earns X points and redemption rule was that Y points equal $1 then, for every redemption point the user earns X/Y extra earn points.
                    // Based on the above logic, in this sample, for every redeemed point the user earns .1/1 = .1 extra earned points.
                   // extraEarnedPoints = .1m * totalReedeemedPoints;
                }

                // Reduce the amount of earned points by the extraEarnedPoints calculated above.
              
            }



            List<LoyaltyRewardPointLine> saleLineRedeemLoyaltyRewardPointLines = new List<LoyaltyRewardPointLine>();
            foreach (SalesLine line in salesTransaction.ActiveSalesLines)
            {
                saleLineRedeemLoyaltyRewardPointLines.AddRange(line.LoyaltyRewardPointLines.Where(x => x.EntryType == LoyaltyRewardPointEntryType.Redeem).ToList());
            }
            if (saleLineRedeemLoyaltyRewardPointLines.Count > 0)
            {
                foreach (SalesLine line in salesTransaction.ActiveSalesLines)
                {

                    List<LoyaltyRewardPointLine> redeemLoyaltyRewardPointLines = line.LoyaltyRewardPointLines.Where<LoyaltyRewardPointLine>(x => x.EntryType == LoyaltyRewardPointEntryType.Redeem).ToList();
                    decimal lineWiseExtraPoints = 0;
                    if (redeemLoyaltyRewardPointLines.Count > 0)
                    {
                        decimal redeemedLineAmount = 0;

                        foreach (var rewardPointLine in redeemLoyaltyRewardPointLines)
                        {
                            GetLoyaltySchemeLineRedeemDataRequest loyaltyRedeemLineSchemeReq = new GetLoyaltySchemeLineRedeemDataRequest(request.RequestContext.GetChannel().RecordId, redeemLoyaltyRewardPointLines[0].LoyaltyCardNumber, redeemLoyaltyRewardPointLines[0].RewardPointId, null);

                            loyaltyRedeemLineSchemeReq.QueryResultSettings = QueryResultSettings.AllRecords;
                            var loyaltyRedeemLineSchemeRes = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<LoyaltySchemeLineRedeem>>(loyaltyRedeemLineSchemeReq).ConfigureAwait(false);
                            decimal toRewardAmountQuantity = loyaltyRedeemLineSchemeRes.PagedEntityCollection.Results[0].ToRewardAmountQuantity;
                            decimal fromRewardPointAmountQuantity = loyaltyRedeemLineSchemeRes.PagedEntityCollection.Results[0].FromRewardPointAmountQuantity;
                            //  totalReedeemedPoints += rewardPointLine.RewardPointAmountQuantity;
                            redeemedLineAmount = rewardPointLine.RewardPointAmountQuantity * -1 / fromRewardPointAmountQuantity *toRewardAmountQuantity;
                            lineWiseExtraPoints += redeemedLineAmount / loyaltyRewardPointSalesServiceRequest.EarnSchemeLines.First().FromActivityAmountQuantity * loyaltyRewardPointSalesServiceRequest.EarnSchemeLines.First().ToRewardPointAmountQuantity;
                        }

                        // Calculate the number of extra earned points for every redeemed point.
                        // If the earning rules stated that for every $1 spent, the user earns X points and redemption rule was that Y points equal $1 then, for every redemption point the user earns X/Y extra earn points.
                        // Based on the above logic, in this sample, for every redeemed point the user earns .1/1 = .1 extra earned points.
                        // extraEarnedPoints = .1m * totalReedeemedPoints;
                    }


                    // Reduce the amount of earned points by the extraEarnedPoints calculated above.
                    List<LoyaltyRewardPointLine> earnLoyaltyRewardPointLines = line.LoyaltyRewardPointLines.Where<LoyaltyRewardPointLine>(x => x.EntryType == LoyaltyRewardPointEntryType.Earn).ToList();
                    if (earnLoyaltyRewardPointLines.Count > 0)
                    {
                        earnLoyaltyRewardPointLines.FirstOrDefault().RewardPointAmountQuantity -= lineWiseExtraPoints;
                    }
                }
            }
        }



        public Task OnExecuting(Request request)
        {
            return Task.CompletedTask;
        }
    }
}
