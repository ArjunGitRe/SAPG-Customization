using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using Microsoft.Dynamics.Retail.Diagnostics.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Country;
using Tsc.Sapg.CommerceRuntime.Messages.CustomerExtension;
using Tsc.Sapg.CommerceRuntime.Messages.Info;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Trigger
{
    public class GetCustomerAdditionalInformationTrigger : IRequestTriggerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] { typeof(GetCustomersServiceRequest)};
            }
        }


        public async Task OnExecuted(Request request, Response response)
        {
            GetCustomersServiceResponse getCust = (GetCustomersServiceResponse)response;
            if (getCust == null || getCust.Customers.Results == null || getCust.Customers.Results.Count == 0)
            {
                return;
            }

            List<string> accountNumbers = getCust.Customers.Results.Select(x => x.AccountNumber).ToList();
            GetCustomersAdditionalInformationRequest reqs = new GetCustomersAdditionalInformationRequest(accountNumbers);
            var custsDetails = await request.RequestContext.ExecuteAsync<GetCustomersAdditionalInformationResponse>(reqs).ConfigureAwait(false);
            //country Name
            string languageId = request.RequestContext.LanguageId;
          
            if (custsDetails != null && custsDetails.CustAddInfos != null && custsDetails.CustAddInfos.Count != 0)
            {
                GetCountryRegionsDataRequest getCountryReq = new GetCountryRegionsDataRequest(languageId);
                GetCountryRegionsDataResponse getCountryResp = await request.RequestContext.ExecuteAsync<GetCountryRegionsDataResponse>(getCountryReq).ConfigureAwait(false);

                GetMarketingChannelInformationRequest getMarketingChannelsReq = new GetMarketingChannelInformationRequest();
                GetMarketingChannelInformationResponse getMarketingChannelsResp = await request.RequestContext.ExecuteAsync<GetMarketingChannelInformationResponse>(getMarketingChannelsReq).ConfigureAwait(false);

                for (int i = 0; i < custsDetails.CustAddInfos.Count; i++)
                {
                    var additionalInfo = custsDetails.CustAddInfos[i];
                    int gender = additionalInfo.Gender;
                    DateTimeOffset dob = additionalInfo.DateOfBirth;
                    string nationality = additionalInfo.Nationality;
                    string city = additionalInfo.City;
                    string marketingChannel = additionalInfo.MarketingChannel;
                    string trn = additionalInfo.TrnNumber;
                    int promoSmsEnabled = additionalInfo.PromotionSms;
                    int loyaltyPromotion = additionalInfo.LoyaltyPromotion;
                    int interPromotion = additionalInfo.InternationalLoyaltyPromotion;
                    string prefix = additionalInfo.PhonePrefix;
                    Model.CountryRegion CountryName = getCountryResp.CountryRegions.FirstOrDefault(x => x.CountryRegionId == custsDetails.CustAddInfos[i].Nationality);
                    MarketingChannel marketInfo = getMarketingChannelsResp.MarketingChannels.FirstOrDefault(x => x.TypeId == custsDetails.CustAddInfos[i].MarketingChannel);

                    Customer customer = getCust.Customers.Results.First(x => x.AccountNumber == custsDetails.CustAddInfos[i].AccountNumber);

                    customer.ExtensionProperties.Add(new CommerceProperty("TSCGENDER", gender));
                    customer.ExtensionProperties.Add(new CommerceProperty("TSCGENDERPREVIOUSVALUE", gender));
                    customer.ExtensionProperties.Add(new CommerceProperty("TSCGENDERSTRING", ((Gender)gender).ToString()));

                    string formattedDate = Convert.ToString(dob.ToString("dd/MM/yyyy"));
                    customer.ExtensionProperties.Add(new CommerceProperty("TSCDATEOFBIRTH", formattedDate));
                    customer.ExtensionProperties.Add(new CommerceProperty("TSCDATEOFBIRTHPREVIOUSVALUE", formattedDate));
                    customer.ExtensionProperties.Add(new CommerceProperty("TSCDATEOFBIRTHSTRING", formattedDate));

                    customer.ExtensionProperties.Add(new CommerceProperty("TSCNATIONALITY", nationality));
                    customer.ExtensionProperties.Add(new CommerceProperty("TSCNATIONALITYPREVIOUSVALUE", nationality));
                    customer.ExtensionProperties.Add(new CommerceProperty("TSCNATIONALITYSTRING", CountryName != null ? CountryName.ShortName : string.Empty));

                    customer.ExtensionProperties.Add(new CommerceProperty("TSCEMAILPREVIOUSVALUE", customer.Email));

                    customer.ExtensionProperties.Add(new CommerceProperty("TSCCITY", city));

                    customer.ExtensionProperties.Add(new CommerceProperty("TSCMARKETING", marketingChannel));
                    customer.ExtensionProperties.Add(new CommerceProperty("TSCMARKETINGSTRING", marketInfo != null ? marketInfo.Description : string.Empty));

                    customer.ExtensionProperties.Add(new CommerceProperty("TSCTRNNUMBER", trn));
                    customer.ExtensionProperties.Add(new CommerceProperty("TSCPROMOSMS", promoSmsEnabled));
                    customer.ExtensionProperties.Add(new CommerceProperty("TSCLOYALTYPROMO", loyaltyPromotion));
                    customer.ExtensionProperties.Add(new CommerceProperty("TSCLOYALTYPROMOMOB", interPromotion));
                    customer.ExtensionProperties.Add(new CommerceProperty("TSCCODEPREFIX", prefix));
                }
            }

        }

        public Task OnExecuting(Request request)
        {
            return Task.CompletedTask;
        }
    }
}
