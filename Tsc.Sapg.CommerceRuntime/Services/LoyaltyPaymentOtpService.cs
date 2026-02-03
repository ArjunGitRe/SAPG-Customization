using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.CreateOTPMessage;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp.Data;
using Tsc.Sapg.CommerceRuntime.Messages.GetSmsSettingMessage;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using System.Linq;
using static System.Net.WebRequestMethods;
using Tsc.Sapg.CommerceRuntime.Messages.SendSmsMessage;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount;
using Tsc.Sapg.CommerceRuntime.Model;
using Microsoft.Dynamics.Commerce.Runtime.Data.Types;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyPaymentOtp.ExternalApp;
using Tsc.Sapg.CommerceRuntime.Model.ExternalApp;
using System.Collections.ObjectModel;
using Microsoft.Extensions.Logging.Abstractions;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    internal class LoyaltyPaymentOtpService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GenerateLoyaltyPaymentOtpRequest),
                    typeof(GenerateLoyaltyPaymentOtpAndSendSmsRequest),
                    typeof(SendLoyaltyPaymentOtpSmsRequest),
                    typeof(ValidateLoyaltyPaymentOtpRequest),
                    typeof(SearchLoyaltyPaymentOtpRequest)
                   // typeof (RemoveLoyaltyLineRequest)
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {
            Type reqType = request.GetType();

            if (reqType == typeof(GenerateLoyaltyPaymentOtpRequest))
            {
                return await this.GenerateLoyaltyPaymentOtpAsync((GenerateLoyaltyPaymentOtpRequest)request).ConfigureAwait(false);
            }
            else if (reqType == typeof(GenerateLoyaltyPaymentOtpAndSendSmsRequest))
            {
                return await this.HandleGenerateLoyaltyPaymentOtpAndSendSmsRequestAsync((GenerateLoyaltyPaymentOtpAndSendSmsRequest)request).ConfigureAwait(false);
            }
            else if (reqType == typeof(SendLoyaltyPaymentOtpSmsRequest))
            {
                return await this.HandleSendLoyaltyPaymentOtpSmsRequestAsync((SendLoyaltyPaymentOtpSmsRequest)request).ConfigureAwait(false);
            }
            else if (reqType == typeof(ValidateLoyaltyPaymentOtpRequest))
            {
                return await this.HandleValidateLoyaltyPaymentOtpRequestAsync((ValidateLoyaltyPaymentOtpRequest)request).ConfigureAwait(false);
            }
            else if (reqType == typeof(SearchLoyaltyPaymentOtpRequest))
            {
                return await this.HandleSearchLoyaltyPaymentOtpRequestAsync((SearchLoyaltyPaymentOtpRequest)request).ConfigureAwait(false);
            }
            //else if (reqType == typeof(RemoveLoyaltyLineRequest))
            //{
            //    return await this.RemoveLoyaltyLine((RemoveLoyaltyLineRequest)request).ConfigureAwait(false);
            //}
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }

        //private async Task<Response> RemoveLoyaltyLine(RemoveLoyaltyLineRequest request)
        //{

        //    if (string.IsNullOrWhiteSpace(request.CartId))
        //    {
        //        throw new ArgumentNullException("cartId");
        //    }
        //    CartSearchCriteria searchCriteria = new CartSearchCriteria(request.CartId);
        //    GetCartRequest requ = new GetCartRequest(searchCriteria, QueryResultSettings.SingleRecord);
        //    GetCartResponse getCartResponse = await request.RequestContext.ExecuteAsync<GetCartResponse>(requ).ConfigureAwait(false);
        //    Cart cart=new Cart();
        //    cart.CartLines.Clear();
        //    UpdateCartRequest lineUpdateRequest = new UpdateCartRequest(cart);
        //    var res = await request.RequestContext.ExecuteAsync<SaveCartResponse>(lineUpdateRequest).ConfigureAwait(false);
        //    return new RemoveLoyaltyLineResponse();
        //}

        private async Task<Response> HandleValidateLoyaltyPaymentOtpRequestAsync(ValidateLoyaltyPaymentOtpRequest request)
        {
            GetLoyaltyPaymentOtpDataRequest dataRequest = new GetLoyaltyPaymentOtpDataRequest(request.CustomerId, request.OTP);
            GetLoyaltyPaymentOtpDataResponse dataResponse = await request.RequestContext.ExecuteAsync<GetLoyaltyPaymentOtpDataResponse>(dataRequest).ConfigureAwait(false);

            if (dataResponse.LoyaltyPaymentOtp == null)
            {
                return new ValidateLoyaltyPaymentOtpResponse(false, "Invalid otp");
            }

            if (dataResponse.LoyaltyPaymentOtp.OtpValidated)
            {
                return new ValidateLoyaltyPaymentOtpResponse(false, "Otp already validated");
            }

            if (dataResponse.LoyaltyPaymentOtp.TransactionId != request.TransactionId)
            {
                return new ValidateLoyaltyPaymentOtpResponse(false, "Otp not valid on current transaction");
            }

            if (dataResponse.LoyaltyPaymentOtp.AmountPaid != request.AmountPaid)
            {
                return new ValidateLoyaltyPaymentOtpResponse(false, "Otp not valid for current payment");
            }

            return new ValidateLoyaltyPaymentOtpResponse(true, "success");

        }

        private async Task<Response> HandleSendLoyaltyPaymentOtpSmsRequestAsync(SendLoyaltyPaymentOtpSmsRequest request)
        {

            GetSmsSettingsDataRequest settingReq = new GetSmsSettingsDataRequest();
            GetSmsSettingsDataResponse settingResp = await request.RequestContext.ExecuteAsync<GetSmsSettingsDataResponse>(settingReq).ConfigureAwait(false);

            long channelId = request.RequestContext.GetChannel().RecordId;
            GetConfigurationParametersDataRequest dataRequest = new GetConfigurationParametersDataRequest(channelId);
            EntityDataServiceResponse<RetailConfigurationParameter> configResp = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequest).ConfigureAwait(false);
            RetailConfigurationParameter configurationParameter = configResp.Where(x => x.Name.ToUpper() == "LOYALTY_OTP_SMS_CONTENT").FirstOrDefault();

            if (configurationParameter == null || string.IsNullOrEmpty(configurationParameter.Value))
            {
                throw new CommerceException("", new ArgumentNullException("LOYALTY_OTP_SMS_CONTENT"), "OTP content is not configured");
            }

            if (request.LoyaltyPaymentOtp == null || string.IsNullOrEmpty(request.LoyaltyPaymentOtp.Otp))
            {
                throw new CommerceException("", new ArgumentNullException("Otp"), "OTP is not provided");
            }

            //OTP for SAPG Loyalty reduption is {{OTP}}.
            //OTP will be expired in 5 minutes.
            string content = configurationParameter.Value.Replace("{{OTP}}", request.LoyaltyPaymentOtp.Otp);

            SendSmsRequest smsRequest = new SendSmsRequest(settingResp.SmsSettings, content, request.Phone);
            SendSmsResponse smsResponse = await request.RequestContext.ExecuteAsync<SendSmsResponse>(smsRequest).ConfigureAwait(false);

            return new SendLoyaltyPaymentOtpSmsResponse();

        }

        private async Task<Response> HandleGenerateLoyaltyPaymentOtpAndSendSmsRequestAsync(GenerateLoyaltyPaymentOtpAndSendSmsRequest request)
        {
            GenerateLoyaltyPaymentOtpRequest req = new GenerateLoyaltyPaymentOtpRequest(request.LoyaltyPaymentOtp);
            GenerateLoyaltyPaymentOtpResponse resp = await request.RequestContext.ExecuteAsync<GenerateLoyaltyPaymentOtpResponse>(req).ConfigureAwait(false);

            GetCustomersServiceRequest getCustomersServiceRequest = new GetCustomersServiceRequest(QueryResultSettings.SingleRecord, request.CustomerId);
            GetCustomersServiceResponse getCustomersServiceReponse = await request.RequestContext.ExecuteAsync<GetCustomersServiceResponse>(getCustomersServiceRequest).ConfigureAwait(false);
            Customer customer = getCustomersServiceReponse.Customers.FirstOrDefault();

            SendLoyaltyPaymentOtpSmsRequest otpSmsReq = new SendLoyaltyPaymentOtpSmsRequest(request.LoyaltyPaymentOtp, customer.Phone);
            SendLoyaltyPaymentOtpSmsResponse otSmsResp = await request.RequestContext.ExecuteAsync<SendLoyaltyPaymentOtpSmsResponse>(otpSmsReq).ConfigureAwait(false);

            return new GenerateLoyaltyPaymentOtpAndSendSmsResponse();
        }

        private async Task<Response> GenerateLoyaltyPaymentOtpAsync(GenerateLoyaltyPaymentOtpRequest request)
        {
            CreateOtpRequest createOtpRequest = new CreateOtpRequest();
            CreateOtpResponse createOtpResponse = await request.RequestContext.ExecuteAsync<CreateOtpResponse>(createOtpRequest).ConfigureAwait(false);

            string otp = createOtpResponse.OTP;
            request.LoyaltyPaymentOtp.Otp = otp;

            SaveLoyaltyPaymentOtpDataRequest saveOtpDataReq = new SaveLoyaltyPaymentOtpDataRequest(request.LoyaltyPaymentOtp);
            await request.RequestContext.ExecuteAsync<SaveLoyaltyPaymentOtpDataResponse>(saveOtpDataReq).ConfigureAwait(false);

            return new GenerateLoyaltyPaymentOtpResponse(true, otp);
        }
   
        //Ideally this has to be places in data service but since it is dealing with two queriees and time is constrained we have placed it in the normal service
        private async Task<Response> HandleSearchLoyaltyPaymentOtpRequestAsync(SearchLoyaltyPaymentOtpRequest request)
        {
            DataTableModel model = request.SearchSettings;
            PagingInfo paging = new PagingInfo(model.Length, model.Start);
            QueryResultSettings queryResultSettings = new QueryResultSettings(paging);
            SqlPagedQuery sqlPagedQuery = new SqlPagedQuery(queryResultSettings);
            sqlPagedQuery.DatabaseSchema = "EXT";
            sqlPagedQuery.From = "TSCLOYALTYPAYMENTOTP";
            StringBuilder whereCondition = new StringBuilder();
            foreach(Column column in model.Columns)
            {
                sqlPagedQuery.Select.Add(column.Name);
            }
            if(sqlPagedQuery.Select.Count > 1)
            {
                sqlPagedQuery.Select.Add("RECID");
            }
            sqlPagedQuery.OrderBy = "CREATEDDATE DESC";
            if (!string.IsNullOrEmpty(model.Search.Value))
            {
                sqlPagedQuery.Where = "TRANSACTIONID like (@searchText) OR CUSTOMERID like (@searchText) OR CARDNUMBER like (@searchText) ";
                sqlPagedQuery.Parameters.Add("@searchText", $"%{model.Search.Value}%");
            }
            using (var dbContext = new DatabaseContext(request.RequestContext))
            {
                PagedResult<LoyaltyPaymentOtp> paymentOtps = await dbContext.ReadEntityAsync<LoyaltyPaymentOtp>(sqlPagedQuery).ConfigureAwait(false);

                Collection<LoyaltyPaymentOtp> paymentOtpsCOllection = new Collection<LoyaltyPaymentOtp>();
                if(paymentOtps.Results.Count > 0)
                {
                    paymentOtpsCOllection = new Collection<LoyaltyPaymentOtp>(paymentOtps.Results.ToList());
                }
                return new SearchLoyaltyPaymentOtpResponse(paymentOtpsCOllection, 0);
            }
        }
    }
}
