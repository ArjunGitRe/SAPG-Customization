using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Report;
using Tsc.Sapg.CommerceRuntime.Messages.Store;
using Tsc.Sapg.CommerceRuntime.Model.Zatca;
using Newtonsoft.Json.Linq;
using 
    omerType = Tsc.Sapg.CommerceRuntime.Model.Zatca.CustomerType;
using Tsc.Sapg.CommerceRuntime.Messages.Zatca;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using Tsc.Sapg.CommerceRuntime.Enums;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Trigger
{
    public class SaveCartTrigger : IRequestTriggerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] {
                    typeof(SaveSalesTransactionDataRequest),
                    typeof(GetStoreDetailsDataRequest)
                };
            }
        }

        public async Task OnExecuted(Request request, Response response)
        {
            bool isLoggingEnabled = await IsLoggingEnabledAsync(request.RequestContext);
            try
            {
                if (request is SaveSalesTransactionDataRequest)
                {
                    SaveSalesTransactionDataRequest saveSalesTransactionDataRequest = (SaveSalesTransactionDataRequest)request;
                    SalesTransaction salesTransaction = saveSalesTransactionDataRequest.SalesTransaction;
                    var (isZatcaEnabled, zatcaConfig, storeDetails, taxNumber,custDetails, custTrnResponse) = await GetZatcaConfigurationAndStoreDetails(request.RequestContext, salesTransaction);
                    if (!isZatcaEnabled)
                    {
                        return;
                    }
                    string jsonRequest = await CreateZatcaInvoiceJson(request.RequestContext,salesTransaction, storeDetails, taxNumber, zatcaConfig.BusinessProcessType, zatcaConfig.CustomerType, zatcaConfig.CountryCodeType,
                                                                     zatcaConfig.TaxScheme, zatcaConfig.TaxCategory, zatcaConfig.InvoiceTypeCode, zatcaConfig.InvoiceTypeName, custDetails, custTrnResponse,zatcaConfig.ReturnInvoiceTypeCode,zatcaConfig.SellerName);
                    await SendInvoiceToApi(jsonRequest, request);


                }
            }
            catch (Exception ex)
            {
                if (isLoggingEnabled)
                {
                    SaveSalesTransactionDataRequest saveSalesTransactionDataRequest = (SaveSalesTransactionDataRequest)request;
                    SalesTransaction salesTransaction = saveSalesTransactionDataRequest.SalesTransaction;
                    await LogErrorAsync(request.RequestContext, salesTransaction.Id, salesTransaction.ReceiptId, $"Error saving QR code: {ex.ToString()}", null);
                }
                
            }
           
        }

        private async Task<(bool isZatcaEnabled, ZatcaConfiguration config, StoreInfoModel storeDetails, string taxNumber, ZatcaCustomerModel custDetails,string CustTRN)> GetZatcaConfigurationAndStoreDetails(RequestContext requestContext, SalesTransaction salesTransaction)
        {
            bool isLoggingEnabled = await IsLoggingEnabledAsync(requestContext);
            try
            {
                // Get configuration parameters
                long channelId = requestContext.GetChannel().RecordId;
                GetConfigurationParametersDataRequest dataRequest = new GetConfigurationParametersDataRequest(channelId);
                EntityDataServiceResponse<RetailConfigurationParameter> configResp = await requestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequest).ConfigureAwait(false);

                // Check if ZATCA is enabled
                var configurationEnableParameter = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_ZATCA_ENABLED");
                bool isZatcaEnabled = configurationEnableParameter != null && configurationEnableParameter.Value == "1";

                if (!isZatcaEnabled)
                {
                    return (false, null, null, null,null,null);
                }

                // Get ZATCA configuration
                var zatcaConfig = new ZatcaConfiguration
                {
                    BusinessProcessType = GetParameterValue(configResp, "TSC_ZATCA_BUSINESS_PROCESS_TYPE"),
                    CustomerType = GetParameterValue(configResp, "TSC_ZATCA_CUSTOMER_TYPE"),
                    CountryCodeType = GetParameterValue(configResp, "TSC_ZATCA_COUNTRY_CODE"),
                    TaxScheme = GetParameterValue(configResp, "TSC_ZATCA_TAX_SCHEME"),
                    TaxCategory = GetParameterValue(configResp, "TSC_ZATCA_TAX_CATEGORY"),
                    InvoiceTypeCode = GetParameterValue(configResp, "TSC_ZATCA_INVOICE_TYPE_CODE"),
                    InvoiceTypeName = GetParameterValue(configResp, "TSC_ZATCA_INVOICE_TYPE_NAME"),
                    ReturnInvoiceTypeCode = GetParameterValue(configResp, "TSC_ZATCA_INVOICE_RETURN_TYPE_CODE"),
                    SellerName =GetParameterValue(configResp, "TSC_ZATCA_SELLERNAME")

                };

                // Get store details
                GetStoreDetailsDataRequest getInfoRequest = new GetStoreDetailsDataRequest(salesTransaction.StoreId);
                GetStoreDetailsDataResponse storeinfoResponse = await requestContext.ExecuteAsync<GetStoreDetailsDataResponse>(getInfoRequest).ConfigureAwait(false);
                StoreInfoModel storeDetails = storeinfoResponse.StoreDetails.Results.FirstOrDefault();

                //get Buyer Details
                
                GetCustomerZatcaDataRequest getCustInfo = new GetCustomerZatcaDataRequest(salesTransaction.CustomerId);
                GetCustomerZatcaDataResponse getCustResp = await requestContext.ExecuteAsync<GetCustomerZatcaDataResponse>(getCustInfo).ConfigureAwait(false);

                //Get Customer TRN

                GetCustomerTRNRequest getCustTrnRequest = new GetCustomerTRNRequest(salesTransaction.CustomerId);
                GetCustomerTRNResponse custTrnResponse = await requestContext.ExecuteAsync<GetCustomerTRNResponse>(getCustTrnRequest).ConfigureAwait(false);

                // Get tax number
                TaxNumberRequest taxRequest = new TaxNumberRequest(salesTransaction.StoreId);
                TaxNumberResponse taxResponse = await requestContext.ExecuteAsync<TaxNumberResponse>(taxRequest).ConfigureAwait(false);

                return (true, zatcaConfig, storeDetails, taxResponse.TaxNumber, getCustResp.ZatcaCustModel.FirstOrDefault(), custTrnResponse.CustTrnNumber);
            }
            catch (Exception ex)
            {
                if (isLoggingEnabled)
                {
                    await LogErrorAsync(requestContext, salesTransaction.Id, salesTransaction.ReceiptId, $"Error in GetZatcaConfigurationAndStoreDetails: {ex.ToString()}", null);
                }
                return (false, null, null, null,null,null);
            }
           
        }

        private string GetParameterValue(EntityDataServiceResponse<RetailConfigurationParameter> configResp, string parameterName)
        {
            return configResp.FirstOrDefault(x => x.Name.ToUpper() == parameterName)?.Value;
        }

        public Task OnExecuting(Request request)
        {
            return Task.CompletedTask;
        }

        public async Task<string> CreateZatcaInvoiceJson(RequestContext requestContext,SalesTransaction salesTransaction, StoreInfoModel storeDetails, string taxNumber,string businessProcessType,string customerType,string countryCodeType, string taxScheme,string taxCatagory,string invoiceTypeCode, string invoiceTypeName, ZatcaCustomerModel custDetails, string custTrnResponse,string returnInvoiceTypeCode,string sellerName)
        {
            bool isLoggingEnabled = await IsLoggingEnabledAsync(requestContext);
            try
            {
                DateTime transactionDateTime = salesTransaction.CreatedDateTime.DateTime.ToUniversalTime();

                bool isReturn = salesTransaction.IsReturnByReceipt;

                //Get the appropriate invoice type code
                string actualInvoiceTypeCode = isReturn ? returnInvoiceTypeCode : invoiceTypeCode;
                string billingReferenceId = "";
                string orginalReceiptId = "";
                if (isReturn)
                {
                    billingReferenceId = salesTransaction.SalesLines[0].ReturnTransactionId;
                    GetOrginalReceiptIdDataRequest recRequest = new GetOrginalReceiptIdDataRequest(billingReferenceId);
                    GetOrginalReceiptIdDataResponse recResponse = await requestContext.ExecuteAsync<GetOrginalReceiptIdDataResponse>(recRequest);
                    orginalReceiptId = recResponse.OriginalReceiptId;

                }

                var zatcaInvoice = new ZatcaInvoice
                {
                    BusinessProcessType = businessProcessType,
                    customerType = customerType,
                    InvoiceId = salesTransaction.ReceiptId,
                    UniqueInvoiceIdentifier = "",
                    InvoiceIssueDate = transactionDateTime.ToString("yyyy-MM-dd"),
                    InvoiceIssueTime = transactionDateTime.ToString("HH:mm:ss"),
                    InvoiceTypeCode = actualInvoiceTypeCode,
                    InvoiceTypeName = invoiceTypeName,
                    InvoiceNote = "",
                    CurrencyCode = countryCodeType,
                    TaxCurrencyCode = "",
                    BillingReferenceId = orginalReceiptId,
                    InvoiceCounterValue = "",
                    PreviousInvoiceHash = "",
                    QRCode = "",
                    Seller = new PartyDetails
                    {
                        Name = sellerName,
                        VATNumber = taxNumber,
                        CountryCode = storeDetails.ISOCODE,
                        District = storeDetails.DICTRICTNAME ?? "",
                        PostalCode = storeDetails.ZIPCODE,
                        City = storeDetails.CITY,
                        BuildingNumber = storeDetails.STOREADDRESS,
                        Street = storeDetails.STREET,
                        SchemeId = "CRN",
                        CRN = ""
                    },
                    Buyer = new PartyDetails
                    {
                        Name = custDetails.FIRSTNAME ?? "",
                        VATNumber = custTrnResponse ??"",
                        CountryCode = storeDetails.ISOCODE,
                        District = "",
                        PostalCode = custDetails.ZIPCODE ?? "",
                        City = custDetails.CITY ?? "",
                        BuildingNumber = "",
                        Street = custDetails.STREET ?? "",
                        SchemeId = "",
                        CRN = ""
                    },
                    DiscountAmount = salesTransaction.DiscountAmount,
                    ChargesAmount = 0,
                    PrepaidAmount = 0,
                    NetAmount = salesTransaction.NetAmountWithoutTax,
                    GrossAmount = salesTransaction.TotalAmount,
                    TaxAmount = salesTransaction.TaxAmount,
                    TaxCategoryId = taxCatagory,
                    TaxPercent = salesTransaction.TaxLines.FirstOrDefault()?.Percentage ?? 0,
                    TaxSchemeID = taxScheme,

                    InvoiceLines = salesTransaction.SalesLines.Select(line => new InvoiceLine
                    {
                        ID = line.LineId,
                        Qty = line.Quantity,
                        Unit = line.UnitOfMeasureSymbol,
                        NetAmount = line.NetAmount,
                        DiscountAmount = line.DiscountAmount,
                        ItemPrice = line.Price,
                        TaxAmount = line.TaxAmount,
                        LineAmount = line.TotalAmount,
                        ItemName = line.Description,
                        ItemNetPrice = line.NetPrice,
                        TaxCategoryId = taxCatagory,
                        TaxCategoryRate = line.TaxRatePercent
                    }).ToList()
                };
                string jsonRequest = JsonConvert.SerializeObject(new { store = storeDetails.StoreNumber, zatcaInvoice });
                return await Task.FromResult(jsonRequest);
            }
            catch (Exception ex)
            {
                if (isLoggingEnabled)
                {
                    await LogErrorAsync(requestContext, salesTransaction.Id, salesTransaction.ReceiptId, $"Error in CreateZatcaInvoiceJson: {ex.ToString()}", null);
                }
                throw ex;
            }
            

        }

        private async Task LogErrorAsync(RequestContext requestContext, string transactionId, string receiptId, string errorMessage, string jsonRequest)
        {
            bool isLoggingEnabled = await IsLoggingEnabledAsync(requestContext);
            if (!isLoggingEnabled)
            {
                return;
            }
            var logModel = new LogModel
            {
                TRANSACTIONID = transactionId,
                RECEIPTID = receiptId,
                ERRORMESSAGE = errorMessage,
                JSONREQUEST = jsonRequest
            };

            var logRequest = new SaveZatcaLogDataRequest(logModel);
            await requestContext.ExecuteAsync<SaveZatcaLogDataResponse>(logRequest).ConfigureAwait(false);

            var qrCodeModel = new QrCodeModel
            {
                TransactionId = transactionId,
                Store = requestContext.GetDeviceConfiguration().StoreNumber,
                Terminal = requestContext.GetDeviceConfiguration().TerminalId,
                DATAAREAID = requestContext.GetChannelConfiguration().InventLocationDataAreaId,
                RECEIPTID = receiptId,
                QRCODE = string.Empty,
                TRANSDATE = DateTime.UtcNow,
                STATUS = 2,
                ERRORMESSAGE = errorMessage
            };

            var qrCodeRequest = new SaveQrCodeDataRequest(qrCodeModel);
            await requestContext.ExecuteAsync<SaveQrCodeDataResponse>(qrCodeRequest).ConfigureAwait(false);
        }
        

        private async Task<bool> IsLoggingEnabledAsync(RequestContext requestContext)
        {
            try
            {
                long channelId = requestContext.GetChannel().RecordId;
                GetConfigurationParametersDataRequest dataRequest = new GetConfigurationParametersDataRequest(channelId);
                EntityDataServiceResponse<RetailConfigurationParameter> configResp = await requestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequest).ConfigureAwait(false);
                var logEnableParameter = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_LOG_ENABLE");
                return logEnableParameter != null && logEnableParameter.Value == "1";
            }
            catch
            {
                return false;
            }
        }

        private async Task<string> SendInvoiceToApi(string jsonRequest, Request request)
        {
            bool isLoggingEnabled = await IsLoggingEnabledAsync(request.RequestContext);
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                    
                    long channelId = request.RequestContext.GetChannel().RecordId;
                    GetConfigurationParametersDataRequest dataRequest = new GetConfigurationParametersDataRequest(channelId);
                    EntityDataServiceResponse<RetailConfigurationParameter> configResp = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequest).ConfigureAwait(false);
                    


                    RetailConfigurationParameter genQrApiParameter = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_ZATCA_GEN_QR");
                    RetailConfigurationParameter clientIdParameter = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_ZATCA_CLIENT_ID");
                    RetailConfigurationParameter clientSecretParameter = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_ZATCA_CLIENT_SECRET");

                    // Set ClientId and ClientSecret as headers
                    client.DefaultRequestHeaders.Add("ClientId", clientIdParameter.Value);
                    client.DefaultRequestHeaders.Add("ClientSecret", clientSecretParameter.Value);

                    // Prepare the content
                    var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                    try
                    {
                        // Second API call
                        var genQRApiContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                        HttpResponseMessage genQRResponse = await client.PostAsync(genQrApiParameter.Value, genQRApiContent);
                        if (!genQRResponse.IsSuccessStatusCode)
                        {
                            string responseContent = await genQRResponse.Content.ReadAsStringAsync();
                            throw new Exception($"Second API call failed: {responseContent}");
                        }

                        // Handle the response from the genQr API call 
                        string genQRResponseContent = await genQRResponse.Content.ReadAsStringAsync();

                        // Parse the JSON response
                        var jsonResponse = JsonConvert.DeserializeObject<JObject>(genQRResponseContent);

                        // Extract the "data" field
                        string qrCodeData = jsonResponse["data"]?.ToString();

                        if (string.IsNullOrEmpty(qrCodeData))
                        {
                            throw new Exception("QR code data is missing from the response");
                        }

                        //save

                        SaveSalesTransactionDataRequest saveSalesTransactionDataRequest = (SaveSalesTransactionDataRequest)request;
                        SalesTransaction salesTransaction = saveSalesTransactionDataRequest.SalesTransaction;
                        QrCodeModel qrCodeModel = new QrCodeModel
                        {
                            TransactionId = salesTransaction.Id,
                            Store = request.RequestContext.GetDeviceConfiguration().StoreNumber,
                            Terminal = request.RequestContext.GetDeviceConfiguration().TerminalId,
                            DATAAREAID = request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId,
                            RECEIPTID = salesTransaction.ReceiptId,
                            QRCODE = qrCodeData,
                            TRANSDATE = DateTime.UtcNow,
                            STATUS = 1,
                            ERRORMESSAGE = ""

                        };
                    

                    
                    try
                    {
                        // Save QR code data to the database
                        SaveQrCodeDataRequest saveQrCodeDataRequest = new SaveQrCodeDataRequest(qrCodeModel);
                        SaveQrCodeDataResponse saveQrCodeDataResponse = await request.RequestContext.ExecuteAsync<SaveQrCodeDataResponse>(saveQrCodeDataRequest).ConfigureAwait(false);

                        if (saveQrCodeDataResponse == null)
                        {
                            throw new Exception("Failed to save QR code data to the database");
                        }
                    }
                    catch (Exception ex)
                    {
                            
                            if (isLoggingEnabled)
                            {
                               
                                await LogErrorAsync(request.RequestContext, salesTransaction.Id, salesTransaction.ReceiptId, $"Error saving QR code: {ex.ToString()}", jsonRequest);

                            }

                            throw ex;
                    }
                    
                       return qrCodeData;

                    }
                    catch (Exception ex)
                    {

                        /*if (isLoggingEnabled)
                        {
                            SaveSalesTransactionDataRequest saveSalesTransactionDataRequest = (SaveSalesTransactionDataRequest)request;
                            SalesTransaction salesTransaction = saveSalesTransactionDataRequest.SalesTransaction;
                           
                            await LogErrorAsync(request.RequestContext, salesTransaction.Id, salesTransaction.ReceiptId, $"Error in API call: {ex.ToString()}", jsonRequest);
                        }*/
                       
                        throw ex;
                    }
                }

            }
            catch (Exception ex)
            {
                /*if (isLoggingEnabled)
                {
                    SaveSalesTransactionDataRequest saveSalesTransactionDataRequest = (SaveSalesTransactionDataRequest)request;
                    SalesTransaction salesTransaction = saveSalesTransactionDataRequest.SalesTransaction;
                    await LogErrorAsync(request.RequestContext, salesTransaction.Id, salesTransaction.ReceiptId, $"Error in API call: {ex.ToString()}", jsonRequest);
                }*/
                
                throw ex;
            }
           
        }
    }
}
