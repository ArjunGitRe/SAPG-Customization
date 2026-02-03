using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher;
using Tsc.Sapg.CommerceRuntime.Messages.Store;
using TSC.CommerceExtensions;

namespace Tsc.Sapg.CommerceRuntime.Trigger
{
    public class GetDeviceConfigurationTrigger : IRequestTriggerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] { typeof(GetDeviceConfigurationRequest) };
            }
        }

        public async Task OnExecuted(Request request, Response response)
        {

            GetDeviceConfigurationResponse deviceConfig = (GetDeviceConfigurationResponse)response;
            string storeId = deviceConfig.DeviceConfiguration.StoreNumber;
            GetStoreNameDataRequest getRequest = new GetStoreNameDataRequest(storeId);
            GetStoreNameDataResponse resp = await request.RequestContext.ExecuteAsync<GetStoreNameDataResponse>(getRequest).ConfigureAwait(false);

            GetConfigurationParametersDataRequest dataRequest = new GetConfigurationParametersDataRequest(request.RequestContext.GetChannel().RecordId);
            EntityDataServiceResponse<RetailConfigurationParameter> configResp = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequest).ConfigureAwait(false);
            string loyatyTenderType = "";
            RetailConfigurationParameter tendertypeConfigurationParameter = configResp.Where(x => x.Name.ToUpper() == "TSC_LOYALTY_TENDRTYPE_ID").FirstOrDefault();
            if (tendertypeConfigurationParameter != null)
            {
                loyatyTenderType = tendertypeConfigurationParameter.Value;
            }
            string countryCode = "";
            RetailConfigurationParameter voucherConfigurationParameter = configResp.Where(x => x.Name.ToUpper() == "TSC_THRESHOLD_VOUCHER_ENABLED").FirstOrDefault();

            RetailConfigurationParameter defaultPrefix = configResp.Where(x => x.Name.ToUpper() == "TSC_MOBILE_COUNTRY_CODE").FirstOrDefault();
            if (defaultPrefix != null)
            {
                countryCode = defaultPrefix.Value;
            }
            string zatcaSeller = "";
            RetailConfigurationParameter zatcaSellerNameParameter = configResp.Where(x => x.Name.ToUpper() == "TSC_ZATCA_SELLERNAME").FirstOrDefault();
            if (zatcaSellerNameParameter != null)
            {
                zatcaSeller = zatcaSellerNameParameter.Value;
            }
            string loyaltyredumption = "";
            RetailConfigurationParameter loyaltyredumptionSmsEnabled = configResp.Where(x => x.Name.ToUpper() == "TSC_LOYALTY_POINTS_REDEMPTION_OTP_ENABLED").FirstOrDefault();
            if (loyaltyredumptionSmsEnabled != null)
            {
                loyaltyredumption = loyaltyredumptionSmsEnabled.Value;
            }

            string addressarabictextline1 = "";
            RetailConfigurationParameter addressarabictextlineone = configResp.Where(x => x.Name.ToUpper() == "TSC_STORE_ADDRESS_ARABICTEXT_LINE1").FirstOrDefault();
            if (addressarabictextlineone != null)
            {
                addressarabictextline1 = addressarabictextlineone.Value;
            }
            string addressarabictextline2 = "";
            RetailConfigurationParameter addressarabictextlinetwo = configResp.Where(x => x.Name.ToUpper() == "TSC_STORE_ADDRESS_ARABICTEXT_LINE2").FirstOrDefault();
            if (addressarabictextlinetwo != null)
            {
                addressarabictextline2 = addressarabictextlinetwo.Value;
            }
            string addressarabictextline3 = "";
            RetailConfigurationParameter addressarabictextlinethree = configResp.Where(x => x.Name.ToUpper() == "TSC_STORE_ADDRESS_ARABICTEXT_LINE3").FirstOrDefault();
            if (addressarabictextlinethree != null)
            {
                addressarabictextline3 = addressarabictextlinethree.Value;
            }

            string addressenglishtextline1 = "";
            RetailConfigurationParameter addressenglishtextlineone = configResp.Where(x => x.Name.ToUpper() == "TSC_STORE_ADDRESS_ENGLISHTEXT_LINE1").FirstOrDefault();
            if (addressenglishtextlineone != null)
            {
                addressenglishtextline1 = addressenglishtextlineone.Value;
            }
            string addressenglishtextline2 = "";
            RetailConfigurationParameter addressenglishtextlinetwo = configResp.Where(x => x.Name.ToUpper() == "TSC_STORE_ADDRESS_ENGLISHTEXT_LINE2").FirstOrDefault();
            if (addressenglishtextlinetwo != null)
            {
                addressenglishtextline2 = addressenglishtextlinetwo.Value;
            }
            string addressenglishtextline3 = "";
            RetailConfigurationParameter addressenglishtextlinethree = configResp.Where(x => x.Name.ToUpper() == "TSC_STORE_ADDRESS_ENGLISHTEXT_LINE3").FirstOrDefault();
            if (addressenglishtextlinethree != null)
            {
                addressenglishtextline3 = addressenglishtextlinethree.Value;
            }
           
            string tscQrInvoice = "";
            RetailConfigurationParameter tscQrInvoiceparameter = configResp.Where(x => x.Name.ToUpper() == "TSC_QR_INVOICE").FirstOrDefault();

            string defaultGiftCardId = "";
            RetailConfigurationParameter giftCodeParameter = configResp.Where(x => x.Name.ToUpper() == "TSC_GIFTCARDID").FirstOrDefault();
            if (giftCodeParameter != null)
            {
                defaultGiftCardId = giftCodeParameter.Value;
            }

            if (tscQrInvoiceparameter!= null)
            {
                tscQrInvoice = tscQrInvoiceparameter.Value;
            }

            string tscZatcaQr = "";
            RetailConfigurationParameter tsczatcaQrParameter = configResp.Where(x => x.Name.ToUpper() == "TSC_ZATCA_ENABLED").FirstOrDefault();
            if (tsczatcaQrParameter !=null)
            {
                tscZatcaQr = tsczatcaQrParameter.Value;
            }

            deviceConfig.DeviceConfiguration.ExtensionProperties.Add(new CommerceProperty("TSC_QR_INVOICE", tscQrInvoice));

            deviceConfig.DeviceConfiguration.ExtensionProperties.Add(new CommerceProperty("TSC_ZATCA_ENABLED", tscZatcaQr));
            deviceConfig.DeviceConfiguration.ExtensionProperties.Add(new CommerceProperty("TSC_STORE_ADDRESS_ARABICTEXT_LINE1", addressarabictextline1));
            deviceConfig.DeviceConfiguration.ExtensionProperties.Add(new CommerceProperty("TSC_STORE_ADDRESS_ARABICTEXT_LINE2", addressarabictextline2));
            deviceConfig.DeviceConfiguration.ExtensionProperties.Add(new CommerceProperty("TSC_STORE_ADDRESS_ARABICTEXT_LINE3", addressarabictextline3));
            deviceConfig.DeviceConfiguration.ExtensionProperties.Add(new CommerceProperty("TSC_STORE_ADDRESS_ENGLISHTEXT_LINE1", addressenglishtextline1));
            deviceConfig.DeviceConfiguration.ExtensionProperties.Add(new CommerceProperty("TSC_STORE_ADDRESS_ENGLISHTEXT_LINE2", addressenglishtextline2));
            deviceConfig.DeviceConfiguration.ExtensionProperties.Add(new CommerceProperty("TSC_STORE_ADDRESS_ENGLISHTEXT_LINE3", addressenglishtextline3));


            deviceConfig.DeviceConfiguration.ExtensionProperties.Add(new CommerceProperty("TSCSTORENAME", resp.StoreName));
            deviceConfig.DeviceConfiguration.ExtensionProperties.Add(new CommerceProperty("TSCLOYALTYTENDERTYPEID", loyatyTenderType));
            deviceConfig.DeviceConfiguration.ExtensionProperties.Add(new CommerceProperty("TSCDEFAULTCOUNTRYPREFIX", countryCode));
            deviceConfig.DeviceConfiguration.SetZatcaSellerName(zatcaSeller);
            deviceConfig.DeviceConfiguration.ExtensionProperties.Add(new CommerceProperty("TSC_LOYALTY_POINTS_REDEMPTION_OTP_ENABLED", loyaltyredumption));
            bool isVoucherEnabled = false;
            if(voucherConfigurationParameter != null && voucherConfigurationParameter.Value != null)
            {
                isVoucherEnabled = voucherConfigurationParameter.Value == "1" ? true : false;
            }
            deviceConfig.DeviceConfiguration.SetIsVoucherEnabled(isVoucherEnabled);
        }

        public async Task OnExecuting(Request request)
        {
            //GetThresholdVoucherRequest getVoucherDiscountRequest = new GetThresholdVoucherRequest();
            //await request.RequestContext.ExecuteAsync<GetThresholdVoucherResponse>(getVoucherDiscountRequest).ConfigureAwait(false);
            // return Task.CompletedTask;
        }
    }

}
