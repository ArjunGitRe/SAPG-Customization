using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.RealtimeServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Product.Data;
using Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher;
using Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data;
using Tsc.Sapg.CommerceRuntime.Models.Item;
using Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers;
using TSC.CommerceExtensions;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class ThresholdVoucherService : IRequestHandlerAsync
    {
        private static Random random = new Random();
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] {
                typeof(GetThresholdVoucherRequest),
                //typeof(CalculateThresholdVoucherRequest),
                typeof(CalculateCartThresholdVoucherRequest),
                typeof(AddThresholdVoucherToCartRequest)
            };
            }
        }

        public Task<Response> Execute(Request request)
        {
            if (request is GetThresholdVoucherRequest getVoucherDiscountRequest)
            {
                return HandleGetVoucherDiscountRequestAsync(getVoucherDiscountRequest);
            }
            //if(request is CalculateThresholdVoucherRequest calculateThresholdVoucherRequest)
            //{
            //    return HandleCalculateThresholdVoucherRequestAsync(calculateThresholdVoucherRequest);
            //}
            if (request is CalculateCartThresholdVoucherRequest calculateCartThresholdVoucherRequest)
            {
                return HandleCalculateCartThresholdVoucherRequestAsync(calculateCartThresholdVoucherRequest);
            }
            if (request is AddThresholdVoucherToCartRequest redeemThresholdVoucherRequest)
            {
                return AddThresholdVoucherToCartRequestAsync(redeemThresholdVoucherRequest);
            }
            throw new NotImplementedException();
        }


        private async Task<Response> AddThresholdVoucherToCartRequestAsync(AddThresholdVoucherToCartRequest request)
        {
            /* GetThresholdVoucherCouponByVoucherCodeDataRequest getVoucherDataRequest = new GetThresholdVoucherCouponByVoucherCodeDataRequest(request.VoucherCode);
             GetThresholdVoucherCouponByVoucherCodeDataResponse getVoucherDataResponse =
                 await request.RequestContext.ExecuteAsync<GetThresholdVoucherCouponByVoucherCodeDataResponse>(getVoucherDataRequest).ConfigureAwait(false);*/


            try
            {
                InvokeExtensionMethodRealtimeRequest getVoucherDetailsRealTimeRequest = new InvokeExtensionMethodRealtimeRequest("GetVoucherDetails", request.VoucherCode);
                InvokeExtensionMethodRealtimeResponse getVoucherDetailsRealTimeResponse = await request.RequestContext.ExecuteAsync<InvokeExtensionMethodRealtimeResponse>(getVoucherDetailsRealTimeRequest).ConfigureAwait(false);

                JsonSerializerSettings settings = new JsonSerializerSettings();
                settings.DateFormatString = "dd-MM-yyyy";
                ThresholdVoucherCoupon coupon = JsonConvert.DeserializeObject<ThresholdVoucherCoupon>(getVoucherDetailsRealTimeResponse.Result[0].ToString(), settings);



                //ThresholdVoucherCoupon coupon = getVoucherDataResponse.Coupon;
                if (coupon == null)
                {
                    return new AddThresholdVoucherToCartResponse(false, "Voucher not found");
                }

                string requestDataAreaId = request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId.ToUpper();
                if (coupon.DataAreaId.ToUpper() != requestDataAreaId)
                {
                    return new AddThresholdVoucherToCartResponse(false, "Voucher not redeemable in this data entity");
                }

                if (coupon.VoucherRedeemed)
                {
                    return new AddThresholdVoucherToCartResponse(false, "Voucher is already redeemed.");
                }

                if (coupon.VoucherValidity < DateTime.UtcNow.Date)
                {
                    return new AddThresholdVoucherToCartResponse(false, "Voucher is invalid");
                }

                GetCurrencyValueServiceRequest convertToStoreCurrencyRequest =
                    new GetCurrencyValueServiceRequest(coupon.Currency,
                                                        request.RequestContext.GetChannelConfiguration().Currency,
                                                        coupon.VoucherAmount);
                GetCurrencyValueServiceResponse convertedResponse =
                    await request.RequestContext.ExecuteAsync<GetCurrencyValueServiceResponse>(convertToStoreCurrencyRequest)
                    .ConfigureAwait(false);
                Cart cart = await CartHelper.GetCartAsync(request.CartId, request.RequestContext).ConfigureAwait(false);
                object voucherCode = cart.GetProperty("TSCTHRESHOLDVOUCHERCODE");

                // Retrieve configuration parameter
                long channelId = cart.ChannelId;
                GetConfigurationParametersDataRequest getConfigurationParametersDataRequest = new GetConfigurationParametersDataRequest(channelId);
                EntityDataServiceResponse<RetailConfigurationParameter> configResponse = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(getConfigurationParametersDataRequest).ConfigureAwait(false);
                RetailConfigurationParameter voucherDiscountConfig = configResponse.Where(x => x.Name.ToUpper() == "ALLOWVOUCHERREDEMPTIONONDISCOUNTEDTRANSACTION").FirstOrDefault();
                // Check the configuration parameter value
                bool allowRedemptionOnDiscountedTransaction = voucherDiscountConfig != null && voucherDiscountConfig.Value == "1";


                if (allowRedemptionOnDiscountedTransaction || cart.TotalManualDiscountAmount != 0 || cart.DiscountAmount != 0 || cart.TotalManualDiscountAmount != 0 || cart.TotalManualDiscountPercentage != 0 || cart.CartLines.Sum(x => x.LineManualDiscountAmount) != 0 || cart.CartLines.Sum(x => x.LineManualDiscountPercentage) != 0)
                {
                    return new AddThresholdVoucherToCartResponse(false, "Voucher cannot be applied on a transaction with discount");
                }
                else
                {
                    if (voucherCode == null)
                    {
                        cart.TotalManualDiscountAmount += convertedResponse.ConvertedAmount;
                        cart.SetProperty("TSCTHRESHOLDVOUCHERAMT", convertedResponse.ConvertedAmount);
                        cart.SetProperty("TSCTHRESHOLDVOUCHERCODE", coupon.VoucherCode);
                        ReasonCodeLine newReasonCodeLine = new ReasonCodeLine
                        {
                            ReasonCodeId = "DISCOUNT",
                            SubReasonCodeId = "1",
                            Information = "Employee Discount",
                            InputType = ReasonCodeInputType.SubCodeButtons
                        };

                        cart.ReasonCodeLines.Add(newReasonCodeLine);
                        SaveCartRequest saveCartRequest = new SaveCartRequest(cart, CalculationModes.All);
                        SaveCartResponse saveCartResponse = await request.RequestContext.ExecuteAsync<SaveCartResponse>(saveCartRequest).ConfigureAwait(false);

                        object[] redeemParameters = new object[] { cart.Id, request.RequestContext.GetDeviceConfiguration().StoreNumber, request.RequestContext.GetDeviceConfiguration().TerminalId, DateTime.UtcNow, request.VoucherCode };
                        InvokeExtensionMethodRealtimeRequest updateVoucherRedeemedRealTimeRequest = new InvokeExtensionMethodRealtimeRequest("RedeemVoucherCoupon", redeemParameters);
                        InvokeExtensionMethodRealtimeResponse updateVoucherRedeemedRealTimeResponse = await request.RequestContext.ExecuteAsync<InvokeExtensionMethodRealtimeResponse>(updateVoucherRedeemedRealTimeRequest).ConfigureAwait(false);

                        return new AddThresholdVoucherToCartResponse(true, "Voucher Applied");
                    }
                    else
                    {
                        return new AddThresholdVoucherToCartResponse(false, "Voucher Already Applied");
                    }
                }
            }
            catch(HeadquarterTransactionServiceException ex)
            {
                return new AddThresholdVoucherToCartResponse(false, ex.LocalizedMessage);
            }
        }

        private async Task<Response> HandleCalculateCartThresholdVoucherRequestAsync(CalculateCartThresholdVoucherRequest request)
        {
            GetThresholdVoucherRequest getThresholdVoucherReq = new GetThresholdVoucherRequest();
            GetThresholdVoucherResponse getThresholdVoucherResponse =
                await request.RequestContext.ExecuteAsync<GetThresholdVoucherResponse>(getThresholdVoucherReq).ConfigureAwait(false);

            if (getThresholdVoucherResponse.ThresholdVoucher != null)
            {
                // Retrieve configuration parameter
                long channelId = request.Cart.ChannelId;
                GetConfigurationParametersDataRequest getConfigurationParametersDataRequest = new GetConfigurationParametersDataRequest(channelId);
                EntityDataServiceResponse<RetailConfigurationParameter> configResponse = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(getConfigurationParametersDataRequest).ConfigureAwait(false);
                RetailConfigurationParameter voucherDiscountissueConfig = configResponse.Where(x => x.Name.ToUpper() == "ISSUEVOUCHERONVOUCHERREDEEMEDTRANSACTION").FirstOrDefault();

                // Check if the configuration parameter value is 0
                if (voucherDiscountissueConfig != null && voucherDiscountissueConfig.Value == "0")
                {
                    // Check for the extension property indicating a discount was applied
                    object discountApplied = request.Cart.GetProperty("TSCTHRESHOLDVOUCHERCODE");
                    if (discountApplied != null && (bool)discountApplied)
                    {
                        // If a discount was applied, return without performing further logic
                        return new CalculateCartThresholdVoucherResponse(false, 0);
                    }
                }

                string transactionId = request.Cart.Id;

                GetThresholdVoucherTiersDataRequest voucherTierDataReq = new GetThresholdVoucherTiersDataRequest(getThresholdVoucherResponse.ThresholdVoucher.VoucherId);
                GetThresholdVoucherTiersDataResponse voucherTierDataResp =
                    await request.RequestContext.ExecuteAsync<GetThresholdVoucherTiersDataResponse>(voucherTierDataReq).ConfigureAwait(false);

                if (voucherTierDataResp.ThresholdVoucherTiers == null)
                {
                    return new CalculateThresholdVoucherResponse(false, 0);
                }

                GetThresholdVoucherLinesDataRequest getVoucherLinesDataReq = new GetThresholdVoucherLinesDataRequest(getThresholdVoucherResponse.ThresholdVoucher.VoucherId);
                GetThresholdVoucherLinesDataResponse getVoucherLinesDataResp =
                    await request.RequestContext.ExecuteAsync<GetThresholdVoucherLinesDataResponse>(getVoucherLinesDataReq).ConfigureAwait(false);
                decimal transactionAmountForVoucherTier = 0;

                transactionAmountForVoucherTier =
                    await CalculateSalesTransactionVoucherTierAmountAsync(request.Cart,
                        getVoucherLinesDataResp.ThresholdVoucherLines.ToList(),
                        request.RequestContext)
                    .ConfigureAwait(false);
                //}
                long voucherTierId = GetTierToBeTriggered(transactionAmountForVoucherTier, voucherTierDataResp.ThresholdVoucherTiers.ToList()); 
                if (voucherTierId == 0)
                {
                    return new CalculateThresholdVoucherResponse(false, 0);
                }

                ThresholdVoucherTier voucherTier = voucherTierDataResp.ThresholdVoucherTiers.Where(x => x.Id == voucherTierId).First();

                DateTime validityDate = DateTime.Now.AddDays(getThresholdVoucherResponse.ThresholdVoucher.ValidDays);
                decimal discountValue = voucherTier.DiscountValue;

                if (voucherTier.DiscountMethod == DiscountMethod.PercentageOff)
                {
                    discountValue = transactionAmountForVoucherTier * voucherTier.DiscountValue / 100;
                    if (voucherTier.MaxDiscount > 0)
                    {
                        if (discountValue > voucherTier.MaxDiscount)
                        {
                            discountValue = voucherTier.MaxDiscount;
                        }
                    }

                }

                InvokeExtensionMethodRealtimeRequest createVoucherCouponRealTimeReq = new InvokeExtensionMethodRealtimeRequest("CreateVoucherCoupon", request.Cart.Id, discountValue, validityDate, request.RequestContext.GetDeviceConfiguration().Currency, request.RequestContext.GetDeviceConfiguration().StoreNumber, request.RequestContext.GetDeviceConfiguration().TerminalId);
                InvokeExtensionMethodRealtimeResponse createVoucherCouponRealTimeResp = await request.RequestContext.ExecuteAsync<InvokeExtensionMethodRealtimeResponse>(createVoucherCouponRealTimeReq).ConfigureAwait(false);

                string voucherCode = createVoucherCouponRealTimeResp.Result[0].ToString();

                ThresholdVoucherCoupon coupon = new ThresholdVoucherCoupon();
                coupon.Currency = request.RequestContext.GetDeviceConfiguration().Currency;
                coupon.DataAreaId = request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId;
                coupon.Store = request.RequestContext.GetDeviceConfiguration().StoreNumber;
                coupon.Terminal = request.RequestContext.GetDeviceConfiguration().TerminalId;
                coupon.TransactionId = request.Cart.Id;
                coupon.VoucherAmount = discountValue;
                coupon.VoucherCode = voucherCode;
                coupon.VoucherValidity = validityDate;

                SaveThresholdVoucherCouponDataRequest saveCouponDataReq = new SaveThresholdVoucherCouponDataRequest(coupon);
                SaveThresholdVoucherCouponDataResponse saveCouponDataResp = await request.RequestContext.ExecuteAsync<SaveThresholdVoucherCouponDataResponse>(saveCouponDataReq).ConfigureAwait(false);

                GetDeviceConfigurationRequest deviceConfigRequest = new GetDeviceConfigurationRequest();
                GetDeviceConfigurationResponse deviceConfigResp =
                    await request.RequestContext.ExecuteAsync<GetDeviceConfigurationResponse>(deviceConfigRequest)
                    .ConfigureAwait(false);

                var getCustomReceiptsRequest = new GetSalesOrderDetailsByTransactionIdServiceRequest(transactionId, SearchLocation.Local);
                var getSalesOrderDetailsServiceResponse = await request.RequestContext.ExecuteAsync<GetSalesOrderDetailsServiceResponse>(getCustomReceiptsRequest).ConfigureAwait(false);

                getSalesOrderDetailsServiceResponse.SalesOrder.SetThresholdVoucherValue(voucherTier.DiscountValue);
                getSalesOrderDetailsServiceResponse.SalesOrder.SetThresholdVoucherValidity(coupon.VoucherValidity);
                getSalesOrderDetailsServiceResponse.SalesOrder.SetThresholdVoucherNumber(coupon.VoucherCode);

                ReceiptRetrievalCriteria receiptRetrievalCriteria = new ReceiptRetrievalCriteria();
                receiptRetrievalCriteria.ReceiptType = ReceiptType.CustomReceipt1;
                receiptRetrievalCriteria.HardwareProfileId = deviceConfigResp.DeviceConfiguration.HardwareProfile;

                GetReceiptServiceRequest getReceiptServiceRequest = new GetReceiptServiceRequest(getSalesOrderDetailsServiceResponse.SalesOrder,
                    new Collection<ReceiptType> { receiptRetrievalCriteria.ReceiptType },
                    getSalesOrderDetailsServiceResponse.SalesOrder.TenderLines, false, false, deviceConfigResp.DeviceConfiguration.HardwareProfile,
                    false, receiptRetrievalCriteria.ReceiptType);
                var customReceiptsResponse = await request.RequestContext.ExecuteAsync<GetReceiptServiceResponse>(getReceiptServiceRequest).ConfigureAwait(false);

                return new CalculateCartThresholdVoucherResponse(true, voucherTier.DiscountValue, customReceiptsResponse.Receipts);
            }
            return new CalculateCartThresholdVoucherResponse(false, 0);
        }

        /// <summary>
        /// To calculate the amount the threshold lines contibute
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="thresholdVoucherLines"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        async Task<decimal> CalculateSalesTransactionVoucherTierAmountAsync(Cart transaction, List<ThresholdVoucherLine> thresholdVoucherLines, RequestContext context)
        {
            decimal transactionAmountForVoucherTier = 0;
            IEnumerable<string> productIds = transaction.CartLines.Select(x => x.ItemId).Distinct();
            Dictionary<string, List<TscCategoryItem>> productCategoriesByProductId = await GetCategoriesByItemIdsAsync(productIds, context).ConfigureAwait(false);

            foreach (CartLine salesLine in transaction.CartLines)
            {
                decimal salesLineAmount = CalculateSalesLineVoucherTierAmountForVoucherLine(salesLine, thresholdVoucherLines, productCategoriesByProductId);
                transactionAmountForVoucherTier += salesLineAmount;
            }
            return transactionAmountForVoucherTier;
        }

        /// <summary>
        /// Calculate what each cartline contribute to the voucher threshold calculation amount
        /// </summary>
        /// <param name="cartLine"></param>
        /// <param name="thresholdVoucherLines"></param>
        /// <param name="productCategoriesByProductId"></param>
        /// <returns></returns>
        decimal CalculateSalesLineVoucherTierAmountForVoucherLine(CartLine cartLine, List<ThresholdVoucherLine> thresholdVoucherLines, Dictionary<string, List<TscCategoryItem>> productCategoriesByProductId)
        {
            ThresholdVoucherLine thresholdVoucherLineForSalesLine = GetThresholdVoucherLineForCartline(cartLine, thresholdVoucherLines, productCategoriesByProductId);
            if (thresholdVoucherLineForSalesLine == null)
            {
                return 0;
            }
            return cartLine.TotalAmount;
        }

        ThresholdVoucherLine GetThresholdVoucherLineForCartline(CartLine cartLine, List<ThresholdVoucherLine> thresholdVoucherLines, Dictionary<string, List<TscCategoryItem>> productCategoriesByProductId)
        {
            bool isExcluded = CheckCartLineIsInExcludedLine(cartLine, thresholdVoucherLines, productCategoriesByProductId);
            if (isExcluded)
            {
                return null;
            }
            //Check if product has been directly tagged on the line
            ThresholdVoucherLine matchingProductThresholdVoucherLine = thresholdVoucherLines.Where(x => x.Product == cartLine.ProductId && x.LineType == ThresholdDiscountLineType.Include).FirstOrDefault();
            if (matchingProductThresholdVoucherLine == null)
            {
                //If the code reaches here then it means there is no lines where this prioduct is directly tagged
                List<TscCategoryItem> categoryItems;
                if (productCategoriesByProductId.TryGetValue(cartLine.ItemId, out categoryItems))
                {
                    //Get the first line where it matches the line
                    IEnumerable<long> distinctCategortyIds = categoryItems.Select(x => x.CategoryId).Distinct();
                    matchingProductThresholdVoucherLine = thresholdVoucherLines.Where(x => distinctCategortyIds.Contains(x.Category) && x.Product == 0 && x.LineType == ThresholdDiscountLineType.Include).FirstOrDefault();
                }
                else
                {
                    //There is no category found for this item
                }
            }
            else
            {
                //If product line is found, check if any category is specified on the line
                //if (matchingProductThresholdVoucherLine.Category != 0)
                //{
                //    IEnumerable<long> categoryIds;
                //    if (productCategoriesByProductId.TryGetValue(salesLine.ProductId, out categoryIds))
                //    {
                //        bool categoryFound = categoryIds.Where(x => x == matchingProductThresholdVoucherLine.Category).Any();
                //        if(!categoryFound)
                //        {
                //            return null;
                //        }
                //    }
                //    else
                //    {
                //        //There is no category found for this item
                //        return null;
                //    }
                //}
                //else if (matchingProductThresholdVoucherLine.Category == 0)
                //{
                //If product line is found and no category is specified on line
                return matchingProductThresholdVoucherLine;
                //}
            }
            if (matchingProductThresholdVoucherLine != null)
            {

            }
            return matchingProductThresholdVoucherLine;
        }

        bool CheckCartLineIsInExcludedLine(CartLine cartLine, List<ThresholdVoucherLine> thresholdVoucherLines, Dictionary<string, List<TscCategoryItem>> productCategoriesByProductId)
        {
            ThresholdVoucherLine matchingProductThresholdVoucherLine = thresholdVoucherLines.Where(x => x.Product == cartLine.ProductId && x.LineType == ThresholdDiscountLineType.Exclude).FirstOrDefault();
            if (matchingProductThresholdVoucherLine == null)
            {
                //If the code reaches here then it means there is no lines where this prioduct is directly tagged
                List<TscCategoryItem> categoryItems;
                if (productCategoriesByProductId.TryGetValue(cartLine.ItemId, out categoryItems))
                {
                    //Get the first line where it matches the line
                    IEnumerable<long> distinctCategortyIds = categoryItems.Select(x => x.CategoryId).Distinct();
                    matchingProductThresholdVoucherLine = thresholdVoucherLines.Where(x => distinctCategortyIds.Contains(x.Category) && x.Product == 0 && x.LineType == ThresholdDiscountLineType.Exclude).FirstOrDefault();
                    if (matchingProductThresholdVoucherLine == null)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    //There is no category found for this item
                    return false;
                }
            }
            else
            {
                //product is directly excluded
                return true;
            }
        }

        /// <summary>
        /// Provides all the categories in which the item is part of.
        /// For eg: Fashion->Winter->Woolen->{Item}, then this will return the cateogry id for Woolen, winter and fashion
        /// </summary>
        /// <param name="itemIds"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        async Task<Dictionary<string, List<TscCategoryItem>>> GetCategoriesByItemIdsAsync(IEnumerable<string> itemIds, RequestContext context)
        {
            GetCategoryIdsByItemIdsDataRequest getCategoriesReq = new GetCategoryIdsByItemIdsDataRequest(itemIds.AsReadOnly());
            GetCategoryIdsByItemIdsDataResponse getCategoriesResp = await context.ExecuteAsync<GetCategoryIdsByItemIdsDataResponse>(getCategoriesReq).ConfigureAwait(false);
            return getCategoriesResp.CategoriesByItemId;

            //GetCategoryIdsByProductIdsDataRequest getCategoriesReq = new GetCategoryIdsByProductIdsDataRequest(0, context.GetChannel().RecordId, productIds, QueryResultSettings.AllRecords);
            //GetCategoryIdsByProductIdsDataResponse getCategoriesResp = await context.ExecuteAsync<GetCategoryIdsByProductIdsDataResponse>(getCategoriesReq).ConfigureAwait(false);
            //return getCategoriesResp.CategoryIdsByProductId;
        }

        private long GetTierToBeTriggered(decimal amountForLines, List<ThresholdVoucherTier> thresholdVoucherTiers)
        {

            //decimal voucherTierAmount = 0;
            decimal maxAmountThreshold = thresholdVoucherTiers.Where(x => x.AmountThreshold <= amountForLines).Max(x => x.AmountThreshold);
            long voucherTierId = thresholdVoucherTiers.Where(x => x.AmountThreshold == maxAmountThreshold).Select(x => x.Id).FirstOrDefault();
            //foreach (ThresholdVoucherTier tier in thresholdVoucherTiers)
            //{
            //    if (amountForLines < tier.AmountThreshold)
            //    {
            //        continue;
            //    }
            //    if (voucherTierAmount == 0 ||
            //            (voucherTierAmount != 0 && voucherTierAmount > tier.AmountThreshold))
            //    {
            //        voucherTierId = tier.Id;
            //        voucherTierAmount = tier.AmountThreshold;
            //    }
            //}
            return voucherTierId;
        }

        private async Task<Response> HandleGetVoucherDiscountRequestAsync(GetThresholdVoucherRequest request)
        {
            string channelId = request.RequestContext.GetChannel().RecordId.ToString();
            GetPriceGroupByChannelIdDataRequest getPriceGroups = new GetPriceGroupByChannelIdDataRequest(channelId);
            EntityDataServiceResponse<PriceGroup> priceGroups = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<PriceGroup>>(getPriceGroups).ConfigureAwait(false);

            PriceGroup priceGroup = priceGroups.FirstOrDefault();
            string priceGroupId = priceGroup.GroupId;
            GetThresholdVoucherByPriceGroupIdDataRequest getThresholdVoucher = new GetThresholdVoucherByPriceGroupIdDataRequest(priceGroup.GroupId);
            GetThresholdVoucherByPriceGroupIdDataResponse getThresholdVoucherResp = await request.RequestContext.ExecuteAsync<GetThresholdVoucherByPriceGroupIdDataResponse>(getThresholdVoucher).ConfigureAwait(false);

            return new GetThresholdVoucherResponse(getThresholdVoucherResp.ThresholdVoucher);

        }

        async Task<string> GetNewVoucherCodeAsync(RequestContext requestContext)
        { 
            string voucherCode = "";
            bool isNew = false;
            while (!isNew)
            {
                voucherCode = RandomCouponString(6);
                GetThresholdVoucherCouponByVoucherCodeDataRequest getVoucherCouponReq = new GetThresholdVoucherCouponByVoucherCodeDataRequest(voucherCode);
                GetThresholdVoucherCouponByVoucherCodeDataResponse getVoucherCouponResp =
                    await requestContext.ExecuteAsync<GetThresholdVoucherCouponByVoucherCodeDataResponse>(getVoucherCouponReq).ConfigureAwait(false);

                if (getVoucherCouponResp.Coupon == null)
                {
                    isNew = true;
                }
            }
            return voucherCode;
        }

        public static string RandomCouponString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

    }
}
