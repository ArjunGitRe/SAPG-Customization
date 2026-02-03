using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Controller;
using Tsc.Sapg.CommerceRuntime.Enums;
using Tsc.Sapg.CommerceRuntime.Messages.CreateOTPMessage;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension;
using Tsc.Sapg.CommerceRuntime.Messages.GetLoyaltySmsTemplateForSmsTypeMessage;
using Tsc.Sapg.CommerceRuntime.Messages.GetSmsSettingMessage;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount.Data;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount;
using Tsc.Sapg.CommerceRuntime.Messages.SaveCustomerLoyaltyOtpMesssage;
using Tsc.Sapg.CommerceRuntime.Messages.SendSmsMessage;
using Tsc.Sapg.CommerceRuntime.Messages.SmsOptionMessage;
using Tsc.Sapg.CommerceRuntime.Model;
using Tsc.Sapg.CommerceRuntime.Services;
using TSC.Extensions.Runtime.ItemCustomizations.SAPG.Model;
using Tsc.Sapg.CommerceRuntime.Messages.SmsForOldCustomers;
using TSC.CommerceExtensions;
using System.Runtime.CompilerServices;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Tsc.Sapg.CommerceRuntime.Messages.Store;
using Tsc.Sapg.CommerceRuntime.Messages.GetPhoneNumber;
using Tsc.Sapg.CommerceRuntime.Messages.PhonePrefix;
using Tsc.Sapg.CommerceRuntime.Messages.GetPhoneDetails;

namespace Tsc.Sapg.CommerceRuntime.Trigger
{
    public class SaveCustomerAdditionalInformationTrigger : IRequestTriggerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] { typeof(SaveCustomerServiceRequest) };
            }
        }

        public async Task OnExecuted(Request request, Response response)
        {
            try
            {
                string defaultDate = "1900/01/01";
                DateTime defaultParsedDate = DateTime.Parse(defaultDate);
                long channelId = request.RequestContext.GetChannel().RecordId;
                GetConfigurationParametersDataRequest dataRequest = new GetConfigurationParametersDataRequest(channelId);
                EntityDataServiceResponse<RetailConfigurationParameter> configResp = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequest).ConfigureAwait(false);
                RetailConfigurationParameter configurationParameterDate = configResp.Where(x => x.Name.ToUpper() == "TSC_UPDATE_LOYALTY_CUSTOMER_DATE").FirstOrDefault();
                //string dateString = "10/10/2022";
                DateTime parsedDate = DateTime.Parse(configurationParameterDate.Value);
                SaveCustomerServiceRequest saveCust = (SaveCustomerServiceRequest)request;
                var createOrUpdateInfo =  GetCustomerAdditionalInformation(saveCust);
                CreateOrUpdateCustomerAdditionalInformationRequest saveOrUpdateRequest = new CreateOrUpdateCustomerAdditionalInformationRequest(createOrUpdateInfo);
                await saveCust.RequestContext.ExecuteAsync<CreateOrUpdateCustomerAdditionalInformationResponse>(saveOrUpdateRequest).ConfigureAwait(false);
                if (saveCust.IsExistingCustomer)
                {
                    GetCustomersServiceRequest getCustomersServiceRequest = new GetCustomersServiceRequest(QueryResultSettings.SingleRecord, saveCust.CustomerToSave.AccountNumber);
                    GetCustomersServiceResponse getCustomersServiceReponse = await request.RequestContext.ExecuteAsync<GetCustomersServiceResponse>(getCustomersServiceRequest).ConfigureAwait(false);
                    Customer customer = getCustomersServiceReponse.Customers.FirstOrDefault();

                    Model.CustomerAdditionalInfomation additionalInfo = customer.GetAdditionalInformation();
                    if (additionalInfo.PromotionSms == 0 && additionalInfo.DateOfBirth != null && additionalInfo.DateOfBirth != defaultParsedDate && additionalInfo.Gender != 0
                         && !string.IsNullOrEmpty(additionalInfo.Nationality) && !string.IsNullOrEmpty(customer.Email))
                    {
                        //Check if any loyalty cards exist and if the cusomer is before the mentioned date. Create a request reposne and handle it incusotmerloyalty service
                        GetCustomerLoyaltyCardsRequest loyaltyCardReq = new GetCustomerLoyaltyCardsRequest
                        {
                            CustomerAccountNumber = customer.AccountNumber,
                            QueryResultSettings = QueryResultSettings.AllRecords
                        };
                        GetCustomerLoyaltyCardsResponse getCustomerLoyaltyCardsResponse = await request.RequestContext.ExecuteAsync<GetCustomerLoyaltyCardsResponse>(loyaltyCardReq).ConfigureAwait(false);
                        PagedResult<LoyaltyCard> loyaltyCards = getCustomerLoyaltyCardsResponse.LoyaltyCards;
                        if (loyaltyCards.Any())
                        {
                            if (customer.CreatedDateTime < parsedDate)
                            {
                                SendSMSForOldCustomersRequest sendSMSForOldCustomersRequest = new SendSMSForOldCustomersRequest(saveCust.CustomerToSave.AccountNumber);
                                SendSMSForOldCustomersResponse sendSMSForOldCustomersResponse = await request.RequestContext.ExecuteAsync<SendSMSForOldCustomersResponse>(sendSMSForOldCustomersRequest).ConfigureAwait(false);
                            }

                            //return new GetLoyaltyCustomerSmsOptionResponse(LoyaltySMSType.SmsForUpdateDetails);


                        }
                    }

                }
            }
            catch(Exception ex) { 
            }

        }

        public async Task OnExecuting(Request request)
        {
            SaveCustomerServiceRequest saveCustRequest = (SaveCustomerServiceRequest)request;
            Customer customer = saveCustRequest.CustomerToSave;
            if (customer.Phone == null || customer.Phone == "")
            {
                CommerceProperty numberPrefix = customer.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCCODEPREFIX");
                int prefix = numberPrefix == null ? 0 : Convert.ToInt32(numberPrefix.Value.IntegerValue);
                CommerceProperty phone = customer.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCPHONE");

                string phonenumber = phone == null ? "" : phone.Value.StringValue;
                if (phonenumber == null || phonenumber == "")
                {
                    // throw new CommerceException("", "Number cannot be null");
                    throw new DataValidationException(DataValidationErrors.Microsoft_Dynamics_Commerce_Runtime_CustomerPhoneNumberExceedsMaximumLength,
                                 "Number cannot be null")
                    { LocalizedMessage = "Number cannot be null" };

                }

                GetCountryWisePhoneNumberLengthRequest req = new GetCountryWisePhoneNumberLengthRequest(prefix, "");
                GetCountryWisePhoneNumberLengthResponse res = await request.RequestContext.ExecuteAsync<GetCountryWisePhoneNumberLengthResponse>(req).ConfigureAwait(false);
                if (res.MobileNumberLength != phonenumber.Length)
                {
                    throw new DataValidationException(DataValidationErrors.Microsoft_Dynamics_Commerce_Runtime_CustomerPhoneNumberExceedsMaximumLength,
                                 "Invalid phone number")
                    { LocalizedMessage = "Invalid phone number" };

                 

                }
                string PrefixAndNumber = prefix + phonenumber;
                CheckPhoneNumberExistsRequest checkPhoneNumberExistsRequest = new CheckPhoneNumberExistsRequest(PrefixAndNumber);
                CheckPhoneNumberExistsResponse checkPhoneNumberExistsResponse = await request.RequestContext.ExecuteAsync<CheckPhoneNumberExistsResponse>(checkPhoneNumberExistsRequest).ConfigureAwait(false);
                if (checkPhoneNumberExistsResponse.Count == 0)
                {
                    customer.Phone = PrefixAndNumber;
                }
                else
                {
                    // throw new CommerceException("", "Duplicate Phone Number");
                    throw new DataValidationException(DataValidationErrors.Microsoft_Dynamics_Commerce_Runtime_CustomerPhoneNumberExceedsMaximumLength,
                               "Duplicate Phone Number")
                    { LocalizedMessage = "Duplicate Phone Number" };

                }


                if (string.IsNullOrEmpty(saveCustRequest.CustomerToSave.Phone))
                {
                    //  throw new CommerceException("", "Phone number is mandatory");
                    throw new DataValidationException(DataValidationErrors.Microsoft_Dynamics_Commerce_Runtime_CustomerPhoneNumberExceedsMaximumLength,
                                "Phone number is mandatory")
                    { LocalizedMessage = "Phone number is mandatory" };

                }
            }

        }


      
        public CustomerAdditionalInfomation GetCustomerAdditionalInformation(SaveCustomerServiceRequest request)
        {
            Customer customer = request.CustomerToSave;
            CommerceProperty genderExtension = customer.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCGENDER");
            int gender = genderExtension == null ? (int)Gender.Unknown : genderExtension.Value.IntegerValue.HasValue ? genderExtension.Value.IntegerValue.Value : (int)Gender.Unknown;

            CommerceProperty dobExtension = customer.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCDATEOFBIRTH");
            DateTime dob = dobExtension == null ? DateTime.Parse("1900-01-01") : DateTime.ParseExact(dobExtension.Value.StringValue, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            CommerceProperty nationalityExtension = customer.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCNATIONALITY");
            string nationality = nationalityExtension == null ? "" : nationalityExtension.Value.StringValue;

            CommerceProperty cityExtension = customer.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCCITY");
            string city = cityExtension == null ? "" : cityExtension.Value.StringValue;

            CommerceProperty marketinExtension = customer.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCMARKETING");
            string marketing = marketinExtension == null ? "" : marketinExtension.Value.StringValue;

            CommerceProperty trnExtension = customer.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCTRNNUMBER");
            string trn = trnExtension == null ? "" : trnExtension.Value.StringValue;

            CommerceProperty proSmsExtension = customer.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCPROMOSMS");
            int proSms = proSmsExtension == null ? 0 : Convert.ToInt32(proSmsExtension.Value.IntegerValue);

            CommerceProperty numberPrefix = customer.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCCODEPREFIX");
            string prefix = numberPrefix == null ? "" : numberPrefix.Value.IntegerValue.ToString();


            //CommerceProperty phone = customer.ExtensionProperties.SingleOrDefault(p => p.Key == "TSCPHONE");
            //string phonenumber = phone == null ? "" : phone.Value.StringValue;
            
           
            CustomerAdditionalInfomation custAddInfo = new CustomerAdditionalInfomation()
            {
                AccountNumber = customer.AccountNumber,
                Gender = gender,
                DateOfBirth = dob,
                Nationality = nationality,
                City = city,
                MarketingChannel = marketing,
                TrnNumber = trn,
                PromotionSms = proSms,
                InternationalLoyaltyPromotion = 0,
                PhonePrefix = prefix,
                LoyaltyPromotion = 0
                
              
            };
            return custAddInfo;
        }

    }
}
