using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.RealtimeServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

using System.Linq;
using Tsc.Sapg.CommerceRuntime.Messages.SmsOptionMessage;
using Tsc.Sapg.CommerceRuntime.Enums;
using Tsc.Sapg.CommerceRuntime.Messages.InternationalCustomerMessage;
using System.Globalization;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount.Data;
using TSC.CommerceExtensions;
using Tsc.Sapg.CommerceRuntime.Model;
using System.Runtime;
using Tsc.Sapg.CommerceRuntime.Messages.SmsForOldCustomers;
using TSC.Extensions.Runtime.ItemCustomizations.SAPG.Model;
using Tsc.Sapg.CommerceRuntime.Messages.CreateOTPMessage;
using Tsc.Sapg.CommerceRuntime.Messages.GetLoyaltySmsTemplateForSmsTypeMessage;
using Tsc.Sapg.CommerceRuntime.Messages.GetSmsSettingMessage;
using Tsc.Sapg.CommerceRuntime.Messages.SaveCustomerLoyaltyOtpMesssage;
using Tsc.Sapg.CommerceRuntime.Messages.SendSmsMessage;
using Tsc.Sapg.CommerceRuntime.Messages.Store;
using Tsc.Sapg.CommerceRuntime.Messages.Customer;
using System.Collections.ObjectModel;
using Tsc.Sapg.CommerceRuntime.Messages.GetCustomerLoyaltyCard;
using Tsc.Sapg.CommerceRuntime.Messages.UpdateCustLoyaltySmsSend;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class CustomerLoyaltyService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetLoyaltyCustomerSmsOptionRequest),
                    typeof(InternationalCustomerCheckRequest),
                    typeof(ValidateLoyaltyCustomerOtpRequest),
                    typeof(SendSMSForOldCustomersRequest),
                    typeof(GetAffiliationDataRequest),
                    typeof (GetCustomerLoyaltyCardRequest)
                   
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
            else if (request is GetLoyaltyCustomerSmsOptionRequest)
            {
                return await GetLoyaltyCustomerSmsOption(request).ConfigureAwait(false);
            }
            else if (reqType == typeof(InternationalCustomerCheckRequest))
            {
                return await InternationalCustomerCheckAsync((InternationalCustomerCheckRequest)request).ConfigureAwait(false);
            }
            else if (request is ValidateLoyaltyCustomerOtpRequest validateLoyaltyCustomerOtpRequest)
            {
                return await ValidateCouponAsync(validateLoyaltyCustomerOtpRequest).ConfigureAwait(false);
            }
            else if (request is SendSMSForOldCustomersRequest sendSMSForOldCustomersRequest)
            {
                return await SmsForOldCustomers(sendSMSForOldCustomersRequest).ConfigureAwait(false);
            }
            else if (request is GetAffiliationDataRequest getCurrentCartAffiliationRequest)
            {
                return await GetCurrentCartAffiliationRequestAsync(getCurrentCartAffiliationRequest).ConfigureAwait(false);
            }
            else if (request is GetCustomerLoyaltyCardRequest getCustomerLoyaltyCardRequest)
            {
                return await GetLoyaltyCardData(getCustomerLoyaltyCardRequest).ConfigureAwait(false);
            }

            else
            {
                string message = string.Format("Request '{0}' is not supported.", "");
                Console.WriteLine(message);
                throw new NotSupportedException(message);
            }
        }

        private async Task<Response> GetLoyaltyCardData(GetCustomerLoyaltyCardRequest request)
        {
            GetCustomerLoyaltyCardsRequest loyaltyCardReq = new GetCustomerLoyaltyCardsRequest
            {
                CustomerAccountNumber = request.AccountNumber,
                QueryResultSettings = QueryResultSettings.AllRecords
            };
            GetCustomerLoyaltyCardsResponse getCustomerLoyaltyCardsResponse = await request.RequestContext.ExecuteAsync<GetCustomerLoyaltyCardsResponse>(loyaltyCardReq).ConfigureAwait(false);
            PagedResult<LoyaltyCard> loyaltyCards = getCustomerLoyaltyCardsResponse.LoyaltyCards;
            return new GetCustomerLoyaltyCardResponse(loyaltyCards);

        }


        private async Task<Response> GetCurrentCartAffiliationRequestAsync(GetAffiliationDataRequest request)
        {
            string sql = "SELECT * FROM [ext].[TSCRETAILAFFILIATIONSVIEW] WHERE NAME=@affiliation";
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                SqlQuery query = new SqlQuery();
                query.QueryString = sql;
                query.Parameters.Add("@affiliation", request.AffiliationName);
                PagedResult<Affiliation> result = await dbContext.ReadEntityAsync<Affiliation>(query).ConfigureAwait(false);
                return new GetAffiliationDataResponse(result);
            }


        }

        private async Task<Response> ValidateCouponAsync(ValidateLoyaltyCustomerOtpRequest request)
        {
            long channelId = request.RequestContext.GetChannel().RecordId;

            GetConfigurationParametersDataRequest dataRe = new GetConfigurationParametersDataRequest(channelId);
            EntityDataServiceResponse<RetailConfigurationParameter> configRespo = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRe).ConfigureAwait(false);
            RetailConfigurationParameter loyaltyDiscountonIssue = configRespo.Where(x => x.Name.ToUpper() == "TSC_LOYALTY_DISC_REDEMPTION_OTP_ENABLED").FirstOrDefault();

            if (loyaltyDiscountonIssue.Value == "1"|| loyaltyDiscountonIssue==null)
            {
                GetCustomerLoyaltyDiscountOtpDataRequest dataRequest = new GetCustomerLoyaltyDiscountOtpDataRequest(request.CustomerId);
                GetCustomerLoyaltyDiscountOtpDataResponse dataResponse =
                    await request.RequestContext.ExecuteAsync<GetCustomerLoyaltyDiscountOtpDataResponse>(dataRequest).ConfigureAwait(false);

                if (dataResponse.LoyaltyCustomerDiscountOtp == null)
                {
                    return new ValidateLoyaltyCustomerOtpResponse(false, "No discount found against this customer", "", null);
                }

                if (dataResponse.LoyaltyCustomerDiscountOtp.OtpUsed)
                {
                    return new ValidateLoyaltyCustomerOtpResponse(false, "Otp already used", "", null);
                }

                if (dataResponse.LoyaltyCustomerDiscountOtp.Otp != request.OTP)
                {
                    return new ValidateLoyaltyCustomerOtpResponse(false, "Invalid otp entered", "", null);
                }
                GetAffiliationDataRequest getAffiliationDataRequest = new GetAffiliationDataRequest(dataResponse.LoyaltyCustomerDiscountOtp.AffiliationCode);
                GetAffiliationDataResponse getAffiliationDataResponse = await request.RequestContext.ExecuteAsync<GetAffiliationDataResponse>(getAffiliationDataRequest).ConfigureAwait(false);
                if (getAffiliationDataResponse.Affiliation == null || getAffiliationDataResponse.Affiliation.TotalCount < 0)
                {
                    return new ValidateLoyaltyCustomerOtpResponse(false, "No Discount Found", "", null);
                }

                return new ValidateLoyaltyCustomerOtpResponse(true, "Success", dataResponse.LoyaltyCustomerDiscountOtp.AffiliationCode, getAffiliationDataResponse.Affiliation);
            }
            else
            {
                GetLoyaltyDiscountMappingForSmsTypeDataRequest getLoyaltyDiscountMapping = new GetLoyaltyDiscountMappingForSmsTypeDataRequest(LoyaltySMSType.SmsForCompleteDetails);
                GetLoyaltyDiscountMappingForSmsTypeDataResponse getLoyaltyDiscountMappingRes = await request.RequestContext.ExecuteAsync<GetLoyaltyDiscountMappingForSmsTypeDataResponse>(getLoyaltyDiscountMapping).ConfigureAwait(false);
                GetAffiliationDataRequest getAffiliationDataRequest = new GetAffiliationDataRequest(getLoyaltyDiscountMappingRes.LoyaltyDiscountMapping.Affiliation);
                GetAffiliationDataResponse getAffiliationDataResponse = await request.RequestContext.ExecuteAsync<GetAffiliationDataResponse>(getAffiliationDataRequest).ConfigureAwait(false);
                return new ValidateLoyaltyCustomerOtpResponse(true, "Success", getLoyaltyDiscountMappingRes.LoyaltyDiscountMapping.Affiliation, getAffiliationDataResponse.Affiliation);
            }
        }

        
        private async Task<Response> GetLoyaltyCustomerSmsOption(Request request)
        {
            //GetLoyaltyCustomerSmsOptionForIssueLoyaltyRequest
            GetLoyaltyCustomerSmsOptionRequest req = request as GetLoyaltyCustomerSmsOptionRequest;

            GetCustomersServiceRequest getCustomersServiceRequest = new GetCustomersServiceRequest(QueryResultSettings.SingleRecord, req.CustomerId);
            GetCustomersServiceResponse getCustomersServiceReponse = await request.RequestContext.ExecuteAsync<GetCustomersServiceResponse>(getCustomersServiceRequest).ConfigureAwait(false);
            Customer customer = getCustomersServiceReponse.Customers.FirstOrDefault();
            string dateString = "10/10/2022";
            string defaultDobString = "01/01/1900";
            DateTime parsedDate = DateTime.ParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            Model.CustomerAdditionalInfomation additionalInfo = customer.GetAdditionalInformation();
            //if (customer.CreatedDateTime < parsedDate)
            //{
            //    GetCustomerLoyaltyCardsRequest loyaltyCardReq = new GetCustomerLoyaltyCardsRequest
            //    {
            //        CustomerAccountNumber = customer.AccountNumber,
            //        QueryResultSettings = QueryResultSettings.AllRecords
            //    };
            //    GetCustomerLoyaltyCardsResponse getCustomerLoyaltyCardsResponse = await request.RequestContext.ExecuteAsync<GetCustomerLoyaltyCardsResponse>(request).ConfigureAwait(false);
            //    PagedResult<LoyaltyCard> loyaltyCards = getCustomerLoyaltyCardsResponse.LoyaltyCards;
            //    if(loyaltyCards.Any())
            //    {
            //        return new GetLoyaltyCustomerSmsOptionResponse(LoyaltySMSType.SmsForUpdateDetails);
            //    }

            //    return new GetLoyaltyCustomerSmsOptionResponse(LoyaltySMSType.SmsForUpdateDetails);
            //}
            //else 
            if (/*!string.IsNullOrEmpty(customer.Email) && */!string.IsNullOrEmpty(customer.Phone)
                && !string.IsNullOrEmpty(additionalInfo.Nationality)/* && additionalInfo.DateOfBirth.ToString("dd/MM/yyyy") != defaultDobString */
               && additionalInfo.Gender != (int)Gender.Unknown)
            {
                return new GetLoyaltyCustomerSmsOptionResponse(LoyaltySMSType.SmsForCompleteDetails);
            }
            else if (/*string.IsNullOrEmpty(customer.Email) ||*/ string.IsNullOrEmpty(customer.Phone)
                || string.IsNullOrEmpty(additionalInfo.Nationality)/* || additionalInfo.DateOfBirth.ToString("dd/MM/yyyy") == defaultDobString*/
                || additionalInfo.Gender == (int)Gender.Unknown)
            {
                return new GetLoyaltyCustomerSmsOptionResponse(LoyaltySMSType.SmsForPartialDetails);
            }
            else
            {
                return new GetLoyaltyCustomerSmsOptionResponse(LoyaltySMSType.NoSms);
            }
        }
        private async Task<Response> SmsForOldCustomers(SendSMSForOldCustomersRequest request)
        {
            bool updatedInBackOffice = false;
            SendSMSForOldCustomersRequest reque = request as SendSMSForOldCustomersRequest;
            GetCustomersServiceRequest getCustomersServiceRequest = new GetCustomersServiceRequest(QueryResultSettings.SingleRecord, reque.AccountNumber);
            GetCustomersServiceResponse getCustomersServiceReponse = await request.RequestContext.ExecuteAsync<GetCustomersServiceResponse>(getCustomersServiceRequest).ConfigureAwait(false);
            Customer customer = getCustomersServiceReponse.Customers.FirstOrDefault();
            GetLoyaltyDiscountMappingForSmsTypeDataRequest getLoyaltySmsTemplateForSmsTypeDataRequest = new GetLoyaltyDiscountMappingForSmsTypeDataRequest(LoyaltySMSType.SmsForUpdateDetails);
            GetLoyaltyDiscountMappingForSmsTypeDataResponse getLoyaltySmsTemplateForSmsTypeDataResponse = await request.RequestContext.ExecuteAsync<GetLoyaltyDiscountMappingForSmsTypeDataResponse>(getLoyaltySmsTemplateForSmsTypeDataRequest).ConfigureAwait(false);

            if (getLoyaltySmsTemplateForSmsTypeDataResponse.LoyaltyDiscountMapping != null)
            {
                CreateOtpRequest createOtpRequest = new CreateOtpRequest();
                CreateOtpResponse createOtpResponse = await request.RequestContext.ExecuteAsync<CreateOtpResponse>(createOtpRequest).ConfigureAwait(false);
                LoyaltyCustomerDiscountOtp couponOtp = new LoyaltyCustomerDiscountOtp
                {
                    CustomerId = customer.AccountNumber,
                    Otp = createOtpResponse.OTP,
                    OtpUsed = false,
                    CreatedStore = request.RequestContext.GetDeviceConfiguration().StoreNumber,
                    CreatedTerminal = request.RequestContext.GetDeviceConfiguration().TerminalId,
                    CreatedStaff = request.RequestContext.GetPrincipal().UserId,
                    AffiliationCode = getLoyaltySmsTemplateForSmsTypeDataResponse.LoyaltyDiscountMapping.Affiliation ?? "",
                    DataAreaId = request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId
                };
                SaveCustomerLoyaltyOtpDataRequest req = new SaveCustomerLoyaltyOtpDataRequest(couponOtp);
                SaveCustomerLoyaltyOtpDataResponse saveCustomerLoyaltyOtpDataResponse = await request.RequestContext.ExecuteAsync<SaveCustomerLoyaltyOtpDataResponse>(req).ConfigureAwait(false);
                string message = SMSService.GetSmsTemplateAsync(getLoyaltySmsTemplateForSmsTypeDataResponse.LoyaltyDiscountMapping, createOtpResponse.OTP);
                GetSmsSettingsDataRequest settingReq = new GetSmsSettingsDataRequest();
                GetSmsSettingsDataResponse settingResp = await request.RequestContext.ExecuteAsync<GetSmsSettingsDataResponse>(settingReq).ConfigureAwait(false);
                //Send Sms
                SendSmsRequest smsRequest = new SendSmsRequest(settingResp.SmsSettings, message, customer.Phone);
                SendSmsResponse smsResponse = await request.RequestContext.ExecuteAsync<SendSmsResponse>(smsRequest).ConfigureAwait(false);
                couponOtp.Response = smsResponse.Response;

                if (smsResponse.Success)
                {
                    UpdateLoyaltyDiscountSmsStatusRealtimeRequest updateRealtimeReq = new UpdateLoyaltyDiscountSmsStatusRealtimeRequest(customer.AccountNumber, LoyaltySmsStatus.Send);
                    UpdateLoyaltyDiscountSmsStatusRealtimeResponse updateRealtimeResp = await request.RequestContext.ExecuteAsync<UpdateLoyaltyDiscountSmsStatusRealtimeResponse>(updateRealtimeReq).ConfigureAwait(false);
                    updatedInBackOffice = updateRealtimeResp.Status;


                    //To do
                    //Update the local additional information to show the message has been sent
                    UpdateCustomerLoyaltySmsSendRequest updateCustomerLoyaltySmsSendRequest = new UpdateCustomerLoyaltySmsSendRequest(customer.AccountNumber, LoyaltySmsStatus.Send);
                    UpdateCustomerLoyaltySmsSendResponse updateCustomerResponse = await request.RequestContext.ExecuteAsync<UpdateCustomerLoyaltySmsSendResponse>(updateCustomerLoyaltySmsSendRequest).ConfigureAwait(false);

                }

                UpdateLoyaltyDiscountOtpStatusDataRequest requ = new UpdateLoyaltyDiscountOtpStatusDataRequest(smsResponse.Response, customer.AccountNumber, createOtpResponse.OTP, updatedInBackOffice, smsResponse.Success);
                UpdateLoyaltyDiscountOtpStatusDataResponse resp = await request.RequestContext.ExecuteAsync<UpdateLoyaltyDiscountOtpStatusDataResponse>(requ).ConfigureAwait(false);
                return new SendSMSForOldCustomersResponse(true);
            }
            return new SendSMSForOldCustomersResponse(false);
        }
        private async Task<Response> InternationalCustomerCheckAsync(InternationalCustomerCheckRequest request)
        {


            long channelId = request.RequestContext.GetChannel().RecordId;
            GetConfigurationParametersDataRequest dataRequest = new GetConfigurationParametersDataRequest(channelId);
            EntityDataServiceResponse<RetailConfigurationParameter> configResp = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequest).ConfigureAwait(false);
            RetailConfigurationParameter configurationParameter = configResp.Where(x => x.Name.ToUpper() == "TSC_MOBILE_COUNTRY_CODE").FirstOrDefault();
       
            GetCustomersServiceRequest getCustomersServiceRequest = new GetCustomersServiceRequest(QueryResultSettings.SingleRecord, request.CustomerId);
            GetCustomersServiceResponse getCustomersServiceReponse = await request.RequestContext.ExecuteAsync<GetCustomersServiceResponse>(getCustomersServiceRequest).ConfigureAwait(false);
            Customer customer = getCustomersServiceReponse.Customers.First();

            if (string.IsNullOrEmpty(customer.Phone))
            {
                throw new CommerceException("", "Phone number is required");
            }
            if (customer.Phone.StartsWith("+"+ configurationParameter.Value) || customer.Phone.StartsWith(configurationParameter.Value))
            {
                return new InternationalCustomerCheckResponse(false);
            }
            else
            {
                return new InternationalCustomerCheckResponse(true);
            }
        }
    }
}
