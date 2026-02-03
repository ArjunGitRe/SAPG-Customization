using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.CreateOTPMessage;
using Tsc.Sapg.CommerceRuntime.Messages.Item;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp.Data;
using Tsc.Sapg.CommerceRuntime.Model;
using static System.Net.WebRequestMethods;

namespace Tsc.Sapg.CommerceRuntime.DataSevices
{
    public class LoyaltyPaymentOtpDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(SaveLoyaltyPaymentOtpDataRequest),
                    typeof(UpdateLoyaltyOtpUsedDataRequest),
                    typeof(GetLoyaltyPaymentOtpDataRequest)
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {
            Type reqType = request.GetType();

            if (reqType == typeof(SaveLoyaltyPaymentOtpDataRequest))
            {
                return await this.HandleSaveLoyaltyPaymentOtpDataRequestAsync((SaveLoyaltyPaymentOtpDataRequest)request).ConfigureAwait(false);
            }
            else if (reqType == typeof(UpdateLoyaltyOtpUsedDataRequest))
            {
                return await this.UpdateLoyaltyOTPAsync((UpdateLoyaltyOtpUsedDataRequest)request).ConfigureAwait(false);
            }
            else if(reqType == typeof(GetLoyaltyPaymentOtpDataRequest))
            {
                return await this.HandleGetLoyaltyPaymentOtpDataRequestAsync((GetLoyaltyPaymentOtpDataRequest)request).ConfigureAwait(false);
            }
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }

        private async Task<Response> HandleGetLoyaltyPaymentOtpDataRequestAsync(GetLoyaltyPaymentOtpDataRequest request)
        {
            string sql = @"SELECT [RECID],[TRANSACTIONID],[CUSTOMERID],[CARDNUMBER],[AMOUNDPAID],[OTP],[TERMINALID],[STOREID],[DATAAREAID],
                        [CREATEDDATE],[CREATEDSTAFF],[OTPVALIDATED] FROM [ext].[TSCLOYALTYPAYMENTOTP]
                        WHERE customerid = @CustomerId AND OTP = @Otp";

            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@CustomerId", request.CustomerId);
                query.Parameters.Add("@Otp", request.OTP);
                PagedResult<Model.LoyaltyPaymentOtp> paymentOtp = await dbContext.ReadEntityAsync<Model.LoyaltyPaymentOtp>(query).ConfigureAwait(false);
                return new GetLoyaltyPaymentOtpDataResponse(paymentOtp.FirstOrDefault());
            }
        }

        private async Task<Response> UpdateLoyaltyOTPAsync(UpdateLoyaltyOtpUsedDataRequest request)
        {
            string sql = @"Update [ext].[TSCLOYALTYPAYMENTOTP] set OTPVALIDATED=1 WHERE CUSTOMERID=@CustomerId AND OTP=@Otp";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@CustomerId", request.CustomerId);
                query.Parameters.Add("@Otp", request.Otp);
                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
            }

            return new UpdateLoyaltyOtpUsedDataResponse();
        }

        private async Task<Response> HandleSaveLoyaltyPaymentOtpDataRequestAsync(SaveLoyaltyPaymentOtpDataRequest request)
        {
            string sql = "INSERT INTO [ext].[TSCLOYALTYPAYMENTOTP] (TRANSACTIONID ,CUSTOMERID,CARDNUMBER ,AMOUNDPAID,OTP,TERMINALID,STOREID,DATAAREAID  ,CREATEDDATE ,CREATEDSTAFF)VALUES (@transactionId,@customerId, @cardNumber, @amount, @otp, @terminal,@storeId,@dataAreaId,@createdDate,@staffId)";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@transactionId", request.LoyaltyPaymentOtp.TransactionId);
                query.Parameters.Add("@customerId", request.LoyaltyPaymentOtp.CustomerId);
                query.Parameters.Add("@cardNumber", request.LoyaltyPaymentOtp.LoyaltyCardId);
                query.Parameters.Add("@amount", request.LoyaltyPaymentOtp.AmountPaid);
                query.Parameters.Add("@otp", request.LoyaltyPaymentOtp.Otp);
                query.Parameters.Add("@terminal", request.RequestContext.GetTerminalId());
                query.Parameters.Add("@storeId", request.RequestContext.GetDeviceConfiguration().StoreNumber);
                query.Parameters.Add("@dataAreaId", request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId);
                query.Parameters.Add("@createdDate", request.LoyaltyPaymentOtp.CreatedDate);
                query.Parameters.Add("@staffId", request.LoyaltyPaymentOtp.CreatedStaff);
                await dbContext.ExecuteNonQueryAsync(query).ConfigureAwait(false);
            }

            return new SaveLoyaltyPaymentOtpDataResponse();
        }
    }
}
