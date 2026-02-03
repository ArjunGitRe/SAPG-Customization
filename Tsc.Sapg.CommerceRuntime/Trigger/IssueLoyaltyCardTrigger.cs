using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Enums;
using Tsc.Sapg.CommerceRuntime.Messages.CreateOTPMessage;
using Tsc.Sapg.CommerceRuntime.Messages.GetLoyaltySmsTemplateForSmsTypeMessage;
using Tsc.Sapg.CommerceRuntime.Messages.GetSmsSettingMessage;
using Tsc.Sapg.CommerceRuntime.Messages.SaveCustomerLoyaltyOtpMesssage;
using Tsc.Sapg.CommerceRuntime.Messages.SendSmsMessage;
using Tsc.Sapg.CommerceRuntime.Messages.SmsOptionMessage;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount;
using Tsc.Sapg.CommerceRuntime.Model;
using Tsc.Sapg.CommerceRuntime.Services;
using TSC.Extensions.Runtime.ItemCustomizations.SAPG.Model;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount.Data;
using Tsc.Sapg.CommerceRuntime.Messages.UpdateCustLoyaltySmsSend;

namespace Tsc.Sapg.CommerceRuntime.Trigger
{
    public class IssueLoyaltyCardTrigger : IRequestTriggerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] {
                    typeof(IssueLoyaltyCardServiceRequest)
                };
            }
        }

        public async Task OnExecuted(Request request, Response response)
        {

            long channelId = request.RequestContext.GetChannel().RecordId;

            GetConfigurationParametersDataRequest dataRe = new GetConfigurationParametersDataRequest(channelId);
            EntityDataServiceResponse<RetailConfigurationParameter> configRespo = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRe).ConfigureAwait(false);
            RetailConfigurationParameter loyaltyDiscountonIssue = configRespo.Where(x => x.Name.ToUpper() == "TSC_LOYALTY_DISC_REDEMPTION_OTP_ENABLED").FirstOrDefault();

            if (loyaltyDiscountonIssue.Value == "1"||loyaltyDiscountonIssue==null)
            {
                GetConfigurationParametersDataRequest dataRequ = new GetConfigurationParametersDataRequest(channelId);
                EntityDataServiceResponse<RetailConfigurationParameter> configRes = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequ).ConfigureAwait(false);
                RetailConfigurationParameter configurationParameterone = configRes.Where(x => x.Name.ToUpper() == "TSC_MOBILE_COUNTRY_CODE").FirstOrDefault();

                IssueLoyaltyCardServiceResponse issueLoyaltyResponse = response as IssueLoyaltyCardServiceResponse;
                GetConfigurationParametersDataRequest dataRequest = new GetConfigurationParametersDataRequest(request.RequestContext.GetPrincipal().ChannelId);
                EntityDataServiceResponse<RetailConfigurationParameter> configResp = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequest).ConfigureAwait(false);
                RetailConfigurationParameter configurationParameter = configResp.Where(x => x.Name.ToUpper() == "SEND_LOYALTY_SMS_SETTINGS").FirstOrDefault();
                //If this particular key is not configure then the configuration paramter will be null
                //In this case consider the dfault settings
                SendLoyaltySmsSettingsType sendLoyaltySmsSettingsType = SendLoyaltySmsSettingsType.NonInternational;
                int intValue = 0;


                if (configurationParameter != null)
                {
                    if (int.TryParse(configurationParameter.Value, out intValue))
                    {
                        //To see is SMS has to be send for UAE customer or all customers
                        sendLoyaltySmsSettingsType = (SendLoyaltySmsSettingsType)intValue;
                    }
                }
                GetCustomersServiceRequest getCustomersServiceRequest = new GetCustomersServiceRequest(QueryResultSettings.SingleRecord, issueLoyaltyResponse.LoyaltyCard.CustomerAccount);
                GetCustomersServiceResponse getCustomersServiceReponse = await request.RequestContext.ExecuteAsync<GetCustomersServiceResponse>(getCustomersServiceRequest).ConfigureAwait(false);
                Customer customer = getCustomersServiceReponse.Customers.First();
                if (sendLoyaltySmsSettingsType == SendLoyaltySmsSettingsType.NonInternational)
                {
                    if (!string.IsNullOrEmpty(customer.Phone) && customer.Phone.StartsWith(configurationParameterone.Value))
                    {
                        await SendSms(request, issueLoyaltyResponse, customer.Phone).ConfigureAwait(false);
                    }
                }
                else
                {
                    await SendSms(request, issueLoyaltyResponse, customer.Phone).ConfigureAwait(false);
                }
            }
        }

        public async Task SendSms(Request request, IssueLoyaltyCardServiceResponse res, string phone)
        {
            //UpdatePromotionSMSRealtimeResponse respo = null;
            bool updatedInBackOffice = false;

            GetLoyaltyCustomerSmsOptionRequest getLoyaltyCustomerSmsOptionRequest = new GetLoyaltyCustomerSmsOptionRequest(res.LoyaltyCard.CustomerAccount);
            GetLoyaltyCustomerSmsOptionResponse getLoyaltyCustomerSmsOptionResponse = await request.RequestContext.ExecuteAsync<GetLoyaltyCustomerSmsOptionResponse>(getLoyaltyCustomerSmsOptionRequest).ConfigureAwait(false);

            if (getLoyaltyCustomerSmsOptionResponse.LoyalitySMSType == LoyaltySMSType.NoSms)
            {
                return;
            }

            GetLoyaltyDiscountMappingForSmsTypeDataRequest getLoyaltySmsTemplateForSmsTypeDataRequest = new GetLoyaltyDiscountMappingForSmsTypeDataRequest(getLoyaltyCustomerSmsOptionResponse.LoyalitySMSType);
            GetLoyaltyDiscountMappingForSmsTypeDataResponse getLoyaltySmsTemplateForSmsTypeDataResponse = await request.RequestContext.ExecuteAsync<GetLoyaltyDiscountMappingForSmsTypeDataResponse>(getLoyaltySmsTemplateForSmsTypeDataRequest).ConfigureAwait(false);

            if (getLoyaltySmsTemplateForSmsTypeDataResponse.LoyaltyDiscountMapping != null)
            {
                CreateOtpRequest createOtpRequest = new CreateOtpRequest();
                CreateOtpResponse createOtpResponse = await request.RequestContext.ExecuteAsync<CreateOtpResponse>(createOtpRequest).ConfigureAwait(false);

                //Even if affiliation code is not configured we will try to create the entry.
                //If the customer comes the data can be updated manually agains t the entry to make it work.
                LoyaltyCustomerDiscountOtp couponOtp = new LoyaltyCustomerDiscountOtp
                {
                    CustomerId = res.LoyaltyCard.CustomerAccount,
                    Otp = createOtpResponse.OTP,
                    OtpUsed = false,
                    CreatedStore = request.RequestContext.GetDeviceConfiguration().StoreNumber,
                    CreatedTerminal = request.RequestContext.GetDeviceConfiguration().TerminalId,
                    CreatedStaff = request.RequestContext.GetPrincipal().UserId,
                    AffiliationCode = getLoyaltySmsTemplateForSmsTypeDataResponse.LoyaltyDiscountMapping.Affiliation ?? "",
                    DataAreaId = request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId
                };

                // Now you have a single instance of LoyaltyCustomerCouponOtp with the data.
                SaveCustomerLoyaltyOtpDataRequest req = new SaveCustomerLoyaltyOtpDataRequest(couponOtp);
                SaveCustomerLoyaltyOtpDataResponse saveCustomerLoyaltyOtpDataResponse = await request.RequestContext.ExecuteAsync<SaveCustomerLoyaltyOtpDataResponse>(req).ConfigureAwait(false);
                //Get Tempalte

                string message = SMSService.GetSmsTemplateAsync(getLoyaltySmsTemplateForSmsTypeDataResponse.LoyaltyDiscountMapping, createOtpResponse.OTP);
                //Get Settings
                GetSmsSettingsDataRequest settingReq = new GetSmsSettingsDataRequest();
                GetSmsSettingsDataResponse settingResp = await request.RequestContext.ExecuteAsync<GetSmsSettingsDataResponse>(settingReq).ConfigureAwait(false);
                //Send Sms
                SendSmsRequest smsRequest = new SendSmsRequest(settingResp.SmsSettings, message, phone);
                SendSmsResponse smsResponse = await request.RequestContext.ExecuteAsync<SendSmsResponse>(smsRequest).ConfigureAwait(false);

                couponOtp.Response = smsResponse.Response;

                if (smsResponse.Success)
                {
                    UpdateLoyaltyDiscountSmsStatusRealtimeRequest updateRealtimeReq = new UpdateLoyaltyDiscountSmsStatusRealtimeRequest(res.LoyaltyCard.CustomerAccount, LoyaltySmsStatus.Send);
                    UpdateLoyaltyDiscountSmsStatusRealtimeResponse updateRealtimeResp = await request.RequestContext.ExecuteAsync<UpdateLoyaltyDiscountSmsStatusRealtimeResponse>(updateRealtimeReq).ConfigureAwait(false);
                    updatedInBackOffice = updateRealtimeResp.Status;

                    //To do
                    //Update the local additional information to show the message has been sent
                    UpdateCustomerLoyaltySmsSendRequest updateCustomerLoyaltySmsSendRequest = new UpdateCustomerLoyaltySmsSendRequest(res.LoyaltyCard.CustomerAccount, LoyaltySmsStatus.Send);
                    UpdateCustomerLoyaltySmsSendResponse updateCustomerResponse = await request.RequestContext.ExecuteAsync<UpdateCustomerLoyaltySmsSendResponse>(updateCustomerLoyaltySmsSendRequest).ConfigureAwait(false);


                }

                UpdateLoyaltyDiscountOtpStatusDataRequest requ = new UpdateLoyaltyDiscountOtpStatusDataRequest(smsResponse.Response, res.LoyaltyCard.CustomerAccount, createOtpResponse.OTP, updatedInBackOffice, smsResponse.Success);
                UpdateLoyaltyDiscountOtpStatusDataResponse resp = await request.RequestContext.ExecuteAsync<UpdateLoyaltyDiscountOtpStatusDataResponse>(requ).ConfigureAwait(false);

            }
        }

        public Task OnExecuting(Request request)
        {
            return Task.CompletedTask;
        }
    }
}
