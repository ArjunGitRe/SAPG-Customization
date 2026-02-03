using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.GetLoyaltySmsTemplateForSmsTypeMessage;
using Tsc.Sapg.CommerceRuntime.Messages.SaveCustomerLoyaltyOtpMesssage;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount.Data;
using Tsc.Sapg.CommerceRuntime.Model;
using TSC.Extensions.Runtime.ItemCustomizations.SAPG.Model;
using Tsc.Sapg.CommerceRuntime.Messages.Customer.ExternalApp;
using Microsoft.Dynamics.Commerce.Runtime.Data.Types;
using Tsc.Sapg.CommerceRuntime.Model.ExternalApp;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System.Collections.ObjectModel;
using System.Linq;

namespace Tsc.Sapg.CommerceRuntime.DataSevices
{
    public class CustomerLoyaltyDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(SaveCustomerLoyaltyOtpDataRequest),
                    typeof(GetLoyaltyDiscountMappingForSmsTypeDataRequest),
                    typeof(UpdateLoyaltyDiscountOtpStatusDataRequest),
                    typeof(GetCustomerLoyaltyDiscountOtpDataRequest),
                    typeof(SaveRedeemedLoyaltyDiscountOtpDataRequest),
                    typeof(UpdateLoyaltyCustomerDiscountAsUsedDataRequest),
                    typeof(SetLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequest),
                    typeof(SearchLoyaltyCustomerDiscountOtpRequest)
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {
            Type reqType = request.GetType();
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }
            else if (request is SaveCustomerLoyaltyOtpDataRequest)
            {
                return await SaveCustomerLoyaltyOtpData(request).ConfigureAwait(false);
            }
            else if (request is GetLoyaltyDiscountMappingForSmsTypeDataRequest)
            {
                return await GetLoyaltyCustomerSmsOption(request).ConfigureAwait(false);
            }
            else if (request is UpdateLoyaltyDiscountOtpStatusDataRequest)
            {
                return await UpdateLoyalityOtpStatus(request).ConfigureAwait(false);
            }
            else if (request is GetCustomerLoyaltyDiscountOtpDataRequest getCustomerLoyaltyDiscountOtpDataRequest)
            {
                return await HandleGetCustomerLoyaltyDiscountOtpDataRequestAsync(getCustomerLoyaltyDiscountOtpDataRequest).ConfigureAwait(false);
            }
            else if (request is SaveRedeemedLoyaltyDiscountOtpDataRequest saveRedeemedLoyaltyDiscountOtpDataRequest)
            {
                return await HandleSaveRedeemedLoyaltyDiscountOtpDataRequestAsync(saveRedeemedLoyaltyDiscountOtpDataRequest).ConfigureAwait(false);
            }
            else if(request is UpdateLoyaltyCustomerDiscountAsUsedDataRequest updateLoyaltyCustomerDiscountAsUsedDataRequest)
            {
                return await HandleUpdateLoyaltyCustomerDiscountAsUsedDataRequestAsync(updateLoyaltyCustomerDiscountAsUsedDataRequest).ConfigureAwait(false);
            }
            else if (request is SetLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequest setLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequest)
            {
                return await HandlesetLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequestAsync(setLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequest).ConfigureAwait(false);
            }
            else if (request is SearchLoyaltyCustomerDiscountOtpRequest getLoyaltyCustomerDiscountOtpDetailsRequest)
            {
                return await HandleSearchLoyaltyCustomerDiscountOtpRequestAsync(getLoyaltyCustomerDiscountOtpDetailsRequest).ConfigureAwait(false);
            }
            else
            {
                string message = string.Format("Request '{0}' is not supported.", "");
                throw new NotSupportedException(message);
            }
        }

       
        private async Task<Response> HandleUpdateLoyaltyCustomerDiscountAsUsedDataRequestAsync(UpdateLoyaltyCustomerDiscountAsUsedDataRequest request)
        {
            string updatesql = "UPDATE [ext].TSCLOYALTYCUSTOMERDISCOUNTOTP SET OTPUSED=1 WHERE CUSTOMERID=@custId and OTP=@otp";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery updateQuery = new SqlQuery();
                updateQuery.QueryString = updatesql;
                updateQuery.Parameters.Add("@custId", request.CustomerId);
                updateQuery.Parameters.Add("@otp", request.OTP);
                await dbContext.ExecuteNonQueryAsync(updateQuery).ConfigureAwait(false);
                return new UpdateLoyaltyCustomerDiscountAsUsedDataResponse();
            }
        }

        private async Task<Response> HandleSaveRedeemedLoyaltyDiscountOtpDataRequestAsync(SaveRedeemedLoyaltyDiscountOtpDataRequest request)
        {
            string sql = @"INSERT INTO [ext].[TSCREDEEMEDCUSTOMERLOYALTYDISCOUNTOTP] 
                        (CUSTOMERID, OTP, DATAAREAID, REDEEMEDSTORE, REDEMEEDTERMINAL, REDEEMEDSTAFF) 
                        VALUES (@customerId,@otp, @dataareaid, @createdstore, @createdterminal, @createdstaff)";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@customerId", request.CustomerId);
                query.Parameters.Add("@otp", request.OTP);
                query.Parameters.Add("@dataareaid", request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId);
                query.Parameters.Add("@createdstore", request.RequestContext.GetDeviceConfiguration().StoreNumber);
                query.Parameters.Add("@createdterminal", request.RequestContext.GetDeviceConfiguration().TerminalId);
                query.Parameters.Add("@createdstaff", request.RequestContext.GetPrincipal().UserId);

                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new SaveRedeemedLoyaltyDiscountOtpDataResponse();
            }
        }
        private async Task<Response> HandlesetLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequestAsync(SetLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequest request)
        {
            string sql = @"UPDATE [ext].[TSCREDEEMEDCUSTOMERLOYALTYDISCOUNTOTP] SET UPDATEDINBACKOFFICE=1 WHERE
                         CUSTOMERID=@customerId AND OTP=@otp";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@customerId", request.CustomerId);
                query.Parameters.Add("@otp", request.Otp);               
                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new SetLoyaltyDiscountRedeemedUpdatedInBackOfficeDataResponse();
            }
        }

        private async Task<Response> HandleGetCustomerLoyaltyDiscountOtpDataRequestAsync(GetCustomerLoyaltyDiscountOtpDataRequest request)
        {
            string sql = @"SELECT [RECID],[CUSTOMERID],[OTP],[OTPUSED],[CREATEDSTORE],[CREATEDTERMINAL],[CREATEDSTAFF],[AFFILIATIONCODE],
                        [DATAAREAID],[RESPONSE],[SMSSEND],[UPDATEDINBACKOFFICE]
                        FROM [ext].[TSCLOYALTYCUSTOMERDISCOUNTOTP] WHERE CUSTOMERID = @customerId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@customerId", request.CustomerId);
                PagedResult<LoyaltyCustomerDiscountOtp> result = await dbContext.ReadEntityAsync<LoyaltyCustomerDiscountOtp>(query).ConfigureAwait(false);
                return new GetCustomerLoyaltyDiscountOtpDataResponse(result.FirstOrDefault());
            }
        }

        private async Task<Response> UpdateLoyalityOtpStatus(Request request)
        {
            UpdateLoyaltyDiscountOtpStatusDataRequest req = request as UpdateLoyaltyDiscountOtpStatusDataRequest;

            string sql = @" UPDATE [ext].TSCLOYALTYCUSTOMERDISCOUNTOTP
                       SET RESPONSE = @response,                     
                       SMSSEND = @smssend,
                       UPDATEDINBACKOFFICE = @rtsupdated
                       WHERE CUSTOMERID = @customerId AND OTP = @otp";

            using (var dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@response", req.Response);
                query.Parameters.Add("@customerId", req.CustomerId);
                query.Parameters.Add("@otp", req.OTP);
                query.Parameters.Add("@smssend", req.SmsSend);
                query.Parameters.Add("@rtsupdated", req.RTSResponse);
                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
                return new UpdateLoyaltyDiscountOtpStatusDataResponse();
            }
        }

        private async Task<Response> SaveCustomerLoyaltyOtpData(Request request)
        {

            SaveCustomerLoyaltyOtpDataRequest saveCustomerLoyaltyOtpDataRequest = request as SaveCustomerLoyaltyOtpDataRequest;
            string sql = @"INSERT INTO [ext].TSCLOYALTYCUSTOMERDISCOUNTOTP (CUSTOMERID
                          ,OTP
                          ,OTPUSED
                          ,CREATEDSTORE
                          ,CREATEDTERMINAL
                          ,CREATEDSTAFF
                          ,AFFILIATIONCODE
                          ,DATAAREAID
                          ,RESPONSE
      
               ) VALUES (@accNo,@otp,@otpUsed,@createdStore,@createdTerminal,@createdstaff,@affiliationcode,@dataArea,
                @response)";
            using (var dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;//DateTime.Parse("").ToString("yyyyy-MM-dd");
                query.Parameters.Add("@accNo", saveCustomerLoyaltyOtpDataRequest.LoyaltyCustomerCouponOTP.CustomerId);
                query.Parameters.Add("@otp", saveCustomerLoyaltyOtpDataRequest.LoyaltyCustomerCouponOTP.Otp);//"2023-09-06"
                query.Parameters.Add("@otpUsed", saveCustomerLoyaltyOtpDataRequest.LoyaltyCustomerCouponOTP.OtpUsed);
                query.Parameters.Add("@createdStore", saveCustomerLoyaltyOtpDataRequest.LoyaltyCustomerCouponOTP.CreatedStore);
                query.Parameters.Add("@createdTerminal", saveCustomerLoyaltyOtpDataRequest.LoyaltyCustomerCouponOTP.CreatedTerminal);
                query.Parameters.Add("@createdstaff", saveCustomerLoyaltyOtpDataRequest.LoyaltyCustomerCouponOTP.CreatedStaff);
                query.Parameters.Add("@affiliationcode", saveCustomerLoyaltyOtpDataRequest.LoyaltyCustomerCouponOTP.AffiliationCode);
                query.Parameters.Add("@dataArea", saveCustomerLoyaltyOtpDataRequest.LoyaltyCustomerCouponOTP.DataAreaId);
                query.Parameters.Add("@response", "");          

                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);

            }
            return new SaveCustomerLoyaltyOtpDataResponse();

        }

        private async Task<Response> GetLoyaltyCustomerSmsOption(Request request)
        {
            GetLoyaltyDiscountMappingForSmsTypeDataRequest req = request as GetLoyaltyDiscountMappingForSmsTypeDataRequest;
            string sql = @"SELECT TOP 1 TYPEID,DESCRIPTION,DATAAREAID,RECID,AFFILIATION,SMSTEMPLATE
                            From [ext].[TSCLOYALTYDISCOUNTMAPPINGTABLE] WHERE TypeId=@typeId";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@typeId", req.Type);
                PagedResult<LoyaltyDiscountMapping> result = await dbContext.ReadEntityAsync<LoyaltyDiscountMapping>(query).ConfigureAwait(false);
                return new GetLoyaltyDiscountMappingForSmsTypeDataResponse(result.FirstOrDefault());
            }
        }
        private async Task<Response> HandleSearchLoyaltyCustomerDiscountOtpRequestAsync(SearchLoyaltyCustomerDiscountOtpRequest request)
        {
            DataTableModel model = request.SearchSettings;
            PagingInfo paging = new PagingInfo(model.Length, model.Start);
            QueryResultSettings queryResultSettings = new QueryResultSettings(paging);
            SqlPagedQuery sqlPagedQuery = new SqlPagedQuery(queryResultSettings);
            sqlPagedQuery.DatabaseSchema = "EXT";
            sqlPagedQuery.From = "TSCLOYALTYCUSTOMERDISCOUNTOTP";
            StringBuilder whereCondition = new StringBuilder();
            foreach (Column column in model.Columns)
            {
                sqlPagedQuery.Select.Add(column.Name);
            }
            if (sqlPagedQuery.Select.Count > 1)
            {
                sqlPagedQuery.Select.Add("RECID");
            }
            sqlPagedQuery.OrderBy = "RECID DESC";
            if (!string.IsNullOrEmpty(model.Search.Value))
            {
                sqlPagedQuery.Where = "CUSTOMERID like (@searchText) OR CREATEDSTAFF like (@searchText) ";
                sqlPagedQuery.Parameters.Add("@searchText", $"%{model.Search.Value}%");
            }
            //sqlPagedQuery.Paging.CalculateRecordCount = true;
            using (var dbContext = new DatabaseContext(request.RequestContext))
            {
                PagedResult<LoyaltyCustomerDiscountOtp> customerOtps = await dbContext.ReadEntityAsync<LoyaltyCustomerDiscountOtp>(sqlPagedQuery).ConfigureAwait(false);

                Collection<LoyaltyCustomerDiscountOtp> otpsCollection = new Collection<LoyaltyCustomerDiscountOtp>();
                if (customerOtps.Results.Count > 0)
                {
                    otpsCollection = new Collection<LoyaltyCustomerDiscountOtp>(customerOtps.Results);
                }
                //if(customerOtps.HasNextPage)
                //{
                //    return new SearchLoyaltyCustomerDiscountOtpResponse(otpsCollection, 11);
                //}
                return new SearchLoyaltyCustomerDiscountOtpResponse(otpsCollection, 0);
            }
        }
    }
}
