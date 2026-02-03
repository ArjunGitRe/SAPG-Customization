using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Framework.Helpers;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using PlanetWrapper.Models.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
//using Microsoft.Dynamics.Commerce.Runtime.ElectronicReporting
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.GetOrginalReceiptNumber;
using Tsc.Sapg.CommerceRuntime.Messages.Item;
using Tsc.Sapg.CommerceRuntime.Messages.Store;
using Tsc.Sapg.CommerceRuntime.Models.Receipt;
using Tsc.Sapg.CommerceRuntime.Services;
using TSC.CommerceExtensions;
using Microsoft.Dynamics.Commerce.Runtime.Localization.Services.Messages;
using Tsc.Sapg.CommerceRuntime.Messages.StoreTradeLicense;
using Tsc.Sapg.CommerceRuntime.Messages.Zatca;
using Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher;
using Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data;
using Tsc.Sapg.CommerceRuntime.Models.ThresholdVouchers;

namespace Tsc.Sapg.CommerceRuntime
{
    public class GetCustomReceiptFieldsService :IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] {
                    typeof(GetSalesTransactionCustomReceiptFieldServiceRequest)                   

                };
            }
        }
        public async Task<Response> Execute(Request request)
        {
            Type requestedType = request.GetType();

            if (requestedType == typeof(GetSalesTransactionCustomReceiptFieldServiceRequest))
            {
                return await this.GetCustomReceiptFieldForSalesTransactionReceipts((GetSalesTransactionCustomReceiptFieldServiceRequest)request).ConfigureAwait(false);
            }


            //throw new NotSupportedException(string.Format("Request '{0}' is not supported.", request.GetType()));
            throw new NotImplementedException();
        }



        /*private async Task<GetCustomReceiptFieldServiceResponse> GetCustomReceiptFieldForSalesTransactionReceipts(GetSalesTransactionCustomReceiptFieldServiceRequest request)
        {

            string receiptFieldName = request.CustomReceiptField;
            
            SalesOrder salesOrder = request.SalesOrder;
            
    
            string returnValue = null;

            switch (receiptFieldName.ToUpper())
            {
                case "ITEMNAMEAR":
                    {
                        object arabicNameFetchProp = salesOrder.GetProperty("TSCARABICNAMEFETCHED");
                        if (arabicNameFetchProp == null)
                        {
                            List<long> productIds = new List<long>();
                            foreach(SalesLine salesLine in salesOrder.SalesLines)
                            {
                                long productId = salesLine.ProductId;
                                productIds.Add(productId);
                            }
                            
                            GetItemNameForProductsRequest getRequest = new GetItemNameForProductsRequest(productIds);
                            GetItemNameForProductsResponse response = await request.RequestContext.ExecuteAsync<GetItemNameForProductsResponse>(getRequest).ConfigureAwait(false);
                            foreach (SalesLine salesLine in salesOrder.SalesLines)
                            {
                                string arabicName = response.ProductName.Where(x => x.ProductId == salesLine.ProductId).Select(x => x.Name).FirstOrDefault();
                                salesLine.SetProperty("TSCITEMARABICNAME",arabicName);
                            }
                            salesOrder.SetProperty("TSCARABICNAMEFETCHED", 1);
                            
                        }
                        
                        if(request.SalesLine!= null)
                        {
                            object arabicNameProp = request.SalesLine.GetProperty("TSCITEMARABICNAME");

                            returnValue = arabicNameProp == null ? "" : Convert.ToString(arabicNameProp);
                        }
                        else 
                        returnValue = "";



                    }
                    break;
            }
            return new GetCustomReceiptFieldServiceResponse(returnValue);
        }*/
        private  async Task<string> GetItemNameArabicAsync(SalesOrder salesOrder, SalesLine salesLine, RequestContext requestContext)
        {
            object arabicNameFetchProp = salesOrder.GetProperty("TSCARABICNAMEFETCHED");
            if (arabicNameFetchProp == null)
            {
                List<long> productIds = new List<long>();
                foreach (SalesLine line in salesOrder.SalesLines)
                {
                    long productId = line.ProductId;
                    productIds.Add(productId);
                }

                GetItemNameForProductsDataRequest getRequest = new GetItemNameForProductsDataRequest(productIds);
                GetItemNameForProductsDataResponse response = await requestContext.ExecuteAsync<GetItemNameForProductsDataResponse>(getRequest).ConfigureAwait(false);
                foreach (SalesLine line in salesOrder.SalesLines)
                {
                    string arabicName = response.ProductName.Where(x => x.ProductId == line.ProductId).Select(x => x.Name).FirstOrDefault();
                    line.SetProperty("TSCITEMARABICNAME", arabicName);
                }
                salesOrder.SetProperty("TSCARABICNAMEFETCHED", 1);
            }

            if (salesLine != null)
            {
                object arabicNameProp = salesLine.GetProperty("TSCITEMARABICNAME");
                return arabicNameProp == null ? "" : Convert.ToString(arabicNameProp);
            }
            else
            {
                return "";
            }
        }


      

        private async Task<GetCustomReceiptFieldServiceResponse> GetCustomReceiptFieldForSalesTransactionReceipts(GetSalesTransactionCustomReceiptFieldServiceRequest request)
        {
            string receiptFieldName = request.CustomReceiptField;
            SalesOrder salesOrder = request.SalesOrder;
            string storeNumber = salesOrder.StoreId;
            SalesLine salesLine = request.SalesLine;
            //Customer customer = new Customer();
            string returnValue = null;
            try
            {
                switch (receiptFieldName.ToUpper())
                {

                    case "ITEMNAMEAR":
                        {
                            if (request.SalesLine != null)
                            {
                                returnValue = await GetItemNameArabicAsync(salesOrder, request.SalesLine, request.RequestContext).ConfigureAwait(false);
                            }
                            else
                            {
                                returnValue = "";
                            }
                        }
                        break;
                    case "STORENAMEAR":
                        {

                            GetStoreArabicNameDataRequest getRequest = new GetStoreArabicNameDataRequest(storeNumber);
                            GetStoreArabicNameDataResponse response = await request.RequestContext.ExecuteAsync<GetStoreArabicNameDataResponse>(getRequest).ConfigureAwait(false);
                            returnValue = response.StoreArName;
                        }
                        break;
                    case "RECEIPTHEADER":
                        {
                            if (salesOrder.IsReturnByReceipt)
                            {
                                returnValue = "Tax Credit Note";

                            }
                            else
                            {
                                returnValue ="Tax Invoice";
                            }
                           
                        }
                        break;
                    case "TAXABLEAMOUNT":
                        {
                            decimal totalAmount = salesOrder.AmountPaid;
                            decimal vatAmount = salesOrder.TaxAmount;
                            decimal taxableAmount = totalAmount - vatAmount;
                            string formattedValue = (taxableAmount >= 0) ? taxableAmount.ToString("0.00") : $"({Math.Abs(taxableAmount):0.00})";
                            returnValue = formattedValue;
                        }
                        break;
                    case "CUSTMOBNO":
                        {
                            string custid = salesOrder.CustomerId;
                            GetCustomersServiceRequest getCustomersServiceRequest = new GetCustomersServiceRequest(QueryResultSettings.SingleRecord, custid);
                            GetCustomersServiceResponse getCustomersServiceResponse = await request.RequestContext.ExecuteAsync<GetCustomersServiceResponse>(getCustomersServiceRequest).ConfigureAwait(false);
                            Customer customer = getCustomersServiceResponse.Customers.First();
                            returnValue = customer.Phone;
                        }
                        break;
                    case "TOTALWITHOUTDIS":
                        {
                           decimal totalDiscount=salesOrder.DiscountAmount;
                            decimal total = salesOrder.AmountPaid;
                            decimal retValue = total + totalDiscount;
                            string formattedValue = (retValue >= 0) ? retValue.ToString("0.00") : $"({Math.Abs(retValue):0.00})";
                            returnValue = formattedValue;
                        }
                        break;
                    case "ORIGINALRECEIPTIDVALUE":
                        {
                            if (salesOrder.IsReturnByReceipt)
                            {
                                string returnTransId = salesOrder.SalesLines[0].ReturnTransactionId;
                                GetOrginalReceiptNumberRequest getOrginalReceiptNumberRequest = new GetOrginalReceiptNumberRequest(returnTransId);
                                GetOrginalReceiptNumberResponse getOrginalReceiptNumberResponse = await request.RequestContext.ExecuteAsync<GetOrginalReceiptNumberResponse>(getOrginalReceiptNumberRequest).ConfigureAwait(false);
                                returnValue = getOrginalReceiptNumberResponse.ReceiptId;

                            }
                            else
                            {

                                returnValue = string.Empty;
                            }

                        }
                        break;
                    case "ORIGINALRECEIPTID":
                        {
                            if (salesOrder.IsReturnByReceipt)
                            {
                                returnValue = "Org Rcpt Id..:";

                            }
                            else
                            {

                                returnValue = string.Empty;
                            }

                        }
                        break;
                    case "ZATCAQR":
                        {
                            GetQrCodeDataRequest qrRequest = new GetQrCodeDataRequest(salesOrder.Id);
                            GetQrCodeDataResponse qrResponse = await request.RequestContext.ExecuteAsync<GetQrCodeDataResponse>(qrRequest).ConfigureAwait(false);
                            string qrText = qrResponse.QrCode;

                            // Get configuration parameters
                            long channelId = request.RequestContext.GetChannel().RecordId;
                            GetConfigurationParametersDataRequest dataRequest = new GetConfigurationParametersDataRequest(channelId);
                            EntityDataServiceResponse<RetailConfigurationParameter> configResp = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequest).ConfigureAwait(false);
                            RetailConfigurationParameter qrCodeHeightParam = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_ZATCA_QR_HEIGHT");
                            int qrCodeSize = 250; // Default value
                            if (qrCodeHeightParam != null && int.TryParse(qrCodeHeightParam.Value, out int size))
                            {
                                qrCodeSize = size;
                            }
                            var qrCodeRequest = new EncodeQrCodeServiceRequest(qrText)
                            {
                                Width = qrCodeSize,// Replace with desired QR code width
                                Height = qrCodeSize // Replace with desired QR code height
                            };
                            EncodeQrCodeServiceResponse qrCodeDataResponse = await request.RequestContext.ExecuteAsync<EncodeQrCodeServiceResponse>(qrCodeRequest).ConfigureAwait(false);
                            returnValue = $"<I:{qrCodeDataResponse.QRCode}>";
                        } 
                        break;
                    case "TSCTRADELISCENCE":
                        {

                            GetStoreTradeLiscenceRequest getRequest = new GetStoreTradeLiscenceRequest(storeNumber);
                            GetStoreTradeLiscenceResponse response = await request.RequestContext.ExecuteAsync<GetStoreTradeLiscenceResponse>(getRequest).ConfigureAwait(false);
                            returnValue = response.StoreTradeLiscence;
                        }
                        break;
                    case "THRESHOLDVOUNUM":
                        {
                            string voucherNumber = salesOrder.GetThresholdVoucherNumber();
                            returnValue = voucherNumber;
                        }
                        break;
                    case "THRESHOLDVOUVALID":
                        {
                            DateTime voucherValid = salesOrder.GetThresholdVoucherValidity();
                            returnValue = voucherValid.ToString("yyyy-MM-dd");
                            if(returnValue == "1900-01-01")
                            {
                                returnValue = "";
                            }
                        }
                        break;
                    case "THRESHOLDVOUVALUE":
                        {
                            decimal value = salesOrder.GetThresholdVoucherValue();
                            returnValue = value.ToString();
                            if (value == 0)
                            {
                                returnValue = "";
                            }
                        }
                        break;
                    case "THRESHOLDDISMETHOD":
                        {
                            GetThresholdVoucherRequest getThresholdVoucherReq = new GetThresholdVoucherRequest();
                            GetThresholdVoucherResponse getThresholdVoucherResponse =
                                await request.RequestContext.ExecuteAsync<GetThresholdVoucherResponse>(getThresholdVoucherReq).ConfigureAwait(false);
                            GetThresholdVoucherTiersDataRequest voucherTierDataReq = new GetThresholdVoucherTiersDataRequest(getThresholdVoucherResponse.ThresholdVoucher.VoucherId);
                            GetThresholdVoucherTiersDataResponse voucherTierDataResp =
                                await request.RequestContext.ExecuteAsync<GetThresholdVoucherTiersDataResponse>(voucherTierDataReq).ConfigureAwait(false);

                            long voucherTierId = GetTierToBeTriggered(voucherTierDataResp.ThresholdVoucherTiers.ToList());
                            ThresholdVoucherTier voucherTier = voucherTierDataResp.ThresholdVoucherTiers.Where(x => x.Id == voucherTierId).First();


                            if (voucherTier.DiscountMethod == DiscountMethod.PercentageOff)
                            {
                                returnValue = "%";
                            }
                            else if (voucherTier.DiscountMethod == DiscountMethod.AmountOff)
                            {
                                returnValue = request.RequestContext.GetDeviceConfiguration().Currency;
                            }


                        }
                        break;
                }
            }
            catch(Exception ex)
            {
                
                returnValue = "";
            }
            

            return new GetCustomReceiptFieldServiceResponse(returnValue);
        }

        private long GetTierToBeTriggered(List<ThresholdVoucherTier> thresholdVoucherTiers)
        {
            long voucherTierId = thresholdVoucherTiers.Select(x => x.Id).FirstOrDefault();
            return voucherTierId;
        }
    }
}
