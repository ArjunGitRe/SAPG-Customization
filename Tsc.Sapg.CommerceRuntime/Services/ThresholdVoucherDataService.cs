using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Design;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data;
using Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class ThresholdVoucherDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes 
        {
            get 
            { 
                return new[] 
                { 
                    typeof(GetThresholdVoucherByPriceGroupIdDataRequest),
                    typeof(GetThresholdVoucherTiersDataRequest),
                    typeof(GetThresholdVoucherLinesDataRequest),
                    typeof(SaveThresholdVoucherCouponDataRequest),
                    //typeof(SaveThresholdVoucherCouponRedeemedDataRequest),
                    //typeof(UpdateThresholdVoucherCouponRedeemedDataRequest),
                    typeof(GetThresholdVoucherCouponByVoucherCodeDataRequest),
                    //typeof(SaveAndUpdateThresholdVoucherRedeemedDataRequest)
                }; 
            }
        }

        public Task<Response> Execute(Request request)
        {
            if (request is GetThresholdVoucherByPriceGroupIdDataRequest getDiscountVoucherByPriceGroupIdDataRequest)
            {
                return HandleGetDiscountVoucherByPriceGroupIdDataRequestAsync(getDiscountVoucherByPriceGroupIdDataRequest);
            }
            if (request is GetThresholdVoucherTiersDataRequest getThresholdVoucherTiersDataRequest)
            {
                return HandleGetThresholdVoucherTiersDataRequestAsync(getThresholdVoucherTiersDataRequest);
            }
            if (request is GetThresholdVoucherLinesDataRequest getThresholdVoucherLinesDataRequest)
            {
                return HandleGetThresholdVoucherLinesDataRequestAsync(getThresholdVoucherLinesDataRequest);
            }
            if(request is SaveThresholdVoucherCouponDataRequest saveThresholdVoucherCouponDataRequest)
            {
                return HandleSaveThresholdVoucherCouponDataRequestAsync(saveThresholdVoucherCouponDataRequest);
            }
            //if(request is SaveThresholdVoucherCouponRedeemedDataRequest saveThresholdVoucherCouponRedeemedDataRequest)
            //{
            //    return HandleSaveThresholdVoucherCouponRedeemedDataRequestAsync(saveThresholdVoucherCouponRedeemedDataRequest);
            //}
            //if(request is UpdateThresholdVoucherCouponRedeemedDataRequest updateThresholdVoucherCouponRedeemedDataRequest)
            //{
            //    return HandleUpdateThresholdVoucherCouponRedeemedDataRequestAsync(updateThresholdVoucherCouponRedeemedDataRequest);
            //}
            if(request is GetThresholdVoucherCouponByVoucherCodeDataRequest getThresholdVoucherCouponByVoucherCodeDataRequest)
            {
                return HandleGetThresholdVoucherCouponByVoucherCodeDataRequestAsync(getThresholdVoucherCouponByVoucherCodeDataRequest);
            }
            //if (request is SaveAndUpdateThresholdVoucherRedeemedDataRequest saveAndUpdateThresholdVoucherRedeemedRequest)
            //{
            //    return HandleSaveAndUpdateThresholdVoucherRedeemedDataRequestAsync(saveAndUpdateThresholdVoucherRedeemedRequest);
            //}
            throw new NotImplementedException();
        }

        //private async Task<Response> HandleSaveAndUpdateThresholdVoucherRedeemedDataRequestAsync(SaveAndUpdateThresholdVoucherRedeemedDataRequest req)
        //{
            
        //    string voucherCode = req.Cart.GetProperty("TSCTHRESHOLDVOUCHERCODE")?.ToString();
        //    if (!voucherCode.IsNullOrEmpty())
        //    {
        //        GetThresholdVoucherCouponByVoucherCodeDataRequest request = new GetThresholdVoucherCouponByVoucherCodeDataRequest(voucherCode);
        //        GetThresholdVoucherCouponByVoucherCodeDataResponse resp = await req.RequestContext.ExecuteAsync<GetThresholdVoucherCouponByVoucherCodeDataResponse>(request).ConfigureAwait(false);
        //        string sql = @"Exec ext.INSERTTHRESHOLDVOUCHERREDEEMED @transactionId, @voucherCode,@redeemedStore,@redeemedTerminal, @dataAreaId, @voucherRedeemed;";
        //        using (TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        //        {

        //            using (DatabaseContext context = new DatabaseContext(req.RequestContext))
        //            {
        //                SqlQuery query = new SqlQuery();
        //                query.QueryString = sql;
        //                query.Parameters.Add("@transactionId", req.Cart.Id);
        //                query.Parameters.Add("@voucherCode", resp.Coupon.VoucherCode);
        //                query.Parameters.Add("@redeemedStore", req.RequestContext.GetDeviceConfiguration().StoreNumber);
        //                query.Parameters.Add("@redeemedTerminal", req.RequestContext.GetDeviceConfiguration().TerminalId);
        //                query.Parameters.Add("@dataAreaId", req.RequestContext.GetChannelConfiguration().InventLocationDataAreaId);
        //                query.Parameters.Add("@voucherRedeemed", 1);
        //                await context.ExecuteNonQueryAsync(query).ConfigureAwait(false);
        //            }
        //            transactionScope.Complete();
        //        }
        //    }
        //    return new SaveAndUpdateThresholdVoucherRedeemedDataResponse();
        //}

        private async Task<Response> HandleGetThresholdVoucherCouponByVoucherCodeDataRequestAsync(GetThresholdVoucherCouponByVoucherCodeDataRequest request)
        {
            string sql = "SELECT TOP 1 * FROM [ext].[TSCTHRESHOLDVOUCHERCOUPON] WHERE VOUCHERCODE=@voucherCode AND DATAAREAID=@dataAreaId";
            using (DatabaseContext context = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
               // query.Parameters.Add("@voucherCode", 1);
                query.Parameters.Add("@voucherCode", request.VoucherCode);
                query.Parameters.Add("@dataAreaId", request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId);
                PagedResult<ThresholdVoucherCoupon> coupon = await context.ReadEntityAsync<ThresholdVoucherCoupon>(query).ConfigureAwait(false);
                return new GetThresholdVoucherCouponByVoucherCodeDataResponse(coupon.FirstOrDefault());
            }
        }

        //private async Task<Response> HandleUpdateThresholdVoucherCouponRedeemedDataRequestAsync(UpdateThresholdVoucherCouponRedeemedDataRequest request)
        //{
        //    string sql = @"UPDATE [ext].[TSCTHRESHOLDVOUCHERCOUPON] SET VOUCHERREDEEMED = @voucherRedeemed WHERE VOUCHERCODE=@voucherCode AND DATAAREAID=dataAreaId";
        //    using (DatabaseContext context = new DatabaseContext(request.RequestContext))
        //    {
        //        SqlQuery query = new SqlQuery();
        //        query.QueryString = sql;
        //        query.Parameters.Add("@voucherRedeemed", 1);
        //        query.Parameters.Add("@voucherCode", request.VoucherCode);
        //        query.Parameters.Add("@dataAreaId", request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId);
        //        await context.ExecuteNonQueryAsync(query).ConfigureAwait(false);
        //    }
        //    return new SaveThresholdVoucherCouponDataResponse();
        //}

        //private async Task<Response> HandleSaveThresholdVoucherCouponRedeemedDataRequestAsync(SaveThresholdVoucherCouponRedeemedDataRequest request)
        //{
        //    ThresholdVoucherCoupon coupon = request.VoucherCoupon;
        //    string sql = @"INSERT INTO [ext].[TSCTHRESHOLDVOUCHERCOUPONREDEEMED]([REDEEMEDTRANSACTIONID],[VOUCHERCODE],[REDEEMEDSTORE],[REDEEMEDTERMINAL],[DATAAREAID])
        //                    VALUES(@transactionId,@voucherCode,@redeemedStore,@redeemedTerminal,@dataAreaId)";
        //    using (DatabaseContext context = new DatabaseContext(request.RequestContext))
        //    {
        //        SqlQuery query = new SqlQuery();
        //        query.QueryString = sql;
        //        query.Parameters.Add("@transactionId", coupon.RedeemedTransactionId);
        //        query.Parameters.Add("@voucherCode", coupon.VoucherCode);
        //        query.Parameters.Add("@redeemedStore", coupon.RedeemedStore);
        //        query.Parameters.Add("@redeemedTerminal", coupon.RedeemedTerminal);
        //        query.Parameters.Add("@dataAreaId", coupon.DataAreaId);
        //        await context.ExecuteNonQueryAsync(query).ConfigureAwait(false);
        //    }
        //    return new SaveThresholdVoucherCouponDataResponse();
        //}

        private async Task<Response> HandleSaveThresholdVoucherCouponDataRequestAsync(SaveThresholdVoucherCouponDataRequest request)
        {
            ThresholdVoucherCoupon coupon = request.VoucherCoupon;
            string sql = @"INSERT INTO [ext].[TSCTHRESHOLDVOUCHERCOUPON]([TRANSACTIONID],[VOUCHERCODE],[VOUCHERAMOUNT],[VOUCHERVALIDITY],[CURRENCY],[STORE],[TERMINAL],[DATAAREAID])
                            VALUES(@transactionId,@voucherCode,@voucherAmount,@voucherValidity,@currency,@store,@terminal,@dataAreaId)";
            using(DatabaseContext context = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@transactionId", coupon.TransactionId);
                query.Parameters.Add("@voucherCode", coupon.VoucherCode);
                query.Parameters.Add("@voucherAmount", coupon.VoucherAmount);
                query.Parameters.Add("@voucherValidity", coupon.VoucherValidity);
                query.Parameters.Add("@currency", coupon.Currency);
                query.Parameters.Add("@store", coupon.Store);
                query.Parameters.Add("@terminal", coupon.Terminal);
                query.Parameters.Add("@dataAreaId", coupon.DataAreaId);
                await context.ExecuteNonQueryAsync(query).ConfigureAwait(false);
            }
            return new SaveThresholdVoucherCouponDataResponse();
        }

        private async Task<Response> HandleGetThresholdVoucherLinesDataRequestAsync(GetThresholdVoucherLinesDataRequest request)
        {
            string sql = "SELECT * FROM [ext].TSCRETAILTHRESHOLDVOUCHERLINE WHERE VOUCHERID=@voucherId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery sqlQuery = new SqlQuery();
                sqlQuery.QueryString = sql;
                sqlQuery.Parameters.Add("@voucherId", request.VoucherId);

                PagedResult<ThresholdVoucherLine> thresholdVoucherLines = await dbContext.ReadEntityAsync<ThresholdVoucherLine>(sqlQuery).ConfigureAwait(false);
                if(thresholdVoucherLines == null)
                {
                    return new GetThresholdVoucherLinesDataResponse(null);
                }
                return new GetThresholdVoucherLinesDataResponse(thresholdVoucherLines);
            }
        }

        private async Task<Response> HandleGetThresholdVoucherTiersDataRequestAsync(GetThresholdVoucherTiersDataRequest request)
        {
            string sql = "SELECT * FROM [ext].[TSCRETAILTHRESHOLDVOUCHERTIERS] WHERE VOUCHERID=@voucherId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery sqlQuery = new SqlQuery();
                sqlQuery.QueryString = sql;
                sqlQuery.Parameters.Add("@voucherId", request.VoucherId);
               
                PagedResult<ThresholdVoucherTier> thresholdVoucherTiers = await dbContext.ReadEntityAsync<ThresholdVoucherTier>(sqlQuery).ConfigureAwait(false);
                return new GetThresholdVoucherTiersDataResponse(thresholdVoucherTiers);
            }
        }

        private async Task<Response> HandleGetDiscountVoucherByPriceGroupIdDataRequestAsync(GetThresholdVoucherByPriceGroupIdDataRequest request)
        {
            string sql = @"SELECT TRTV.* FROM EXT.TSCRETAILTHRESHOLDVOUCHER TRTV  
                        JOIN EXT.TSCVOUCHERDISCOUNTPRICEGROUPSVIEW TVDPGV ON TRTV.VOUCHERID = TVDPGV.VOUCHERID AND TRTV.DATAAREAID = TVDPGV.DATAAREAID
                        WHERE TVDPGV.GROUPID = @groupId AND TRTV.VALIDFROM <= GETDATE() AND TRTV.VALIDTO >= GETDATE() AND TRTV.DATAAREAID = @dataAreaId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery sqlQuery = new SqlQuery();
                sqlQuery.QueryString = sql;
                sqlQuery.Parameters.Add("@groupId", request.PriceGroupId);
                sqlQuery.Parameters.Add("@dataAreaId", request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId);

                PagedResult<ThresholdVoucher> thresholdVouchers = await dbContext.ReadEntityAsync<ThresholdVoucher>(sqlQuery).ConfigureAwait(false);
                if(thresholdVouchers == null)
                {
                    return new GetThresholdVoucherByPriceGroupIdDataResponse(null);
                }
                return new GetThresholdVoucherByPriceGroupIdDataResponse(thresholdVouchers.FirstOrDefault());
            }
        }
    }
}
