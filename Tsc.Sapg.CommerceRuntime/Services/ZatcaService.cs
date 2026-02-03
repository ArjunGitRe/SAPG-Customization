using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.Report;
using Tsc.Sapg.CommerceRuntime.Messages.Store;
using Tsc.Sapg.CommerceRuntime.Messages.Zatca;
using Tsc.Sapg.CommerceRuntime.Messages.Zatca.Send;
using Tsc.Sapg.CommerceRuntime.Model;
using Tsc.Sapg.CommerceRuntime.Model.Zatca;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class ZatcaService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(SendZatcaRequest),
                    


                };
            }
        }

        public Task<Response> Execute(Request request)
        {
            Type reqType = request.GetType();
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }
            else if (request is SendZatcaRequest)
            {
                return ZatcaServiceRequest((SendZatcaRequest)request);
            }
            else
            {
                string message = string.Format("Request '{0}' is not supported.", "");

                throw new NotSupportedException(message);
            }
        }


        private async Task<Response> ZatcaServiceRequest(SendZatcaRequest request)
        {
            if (request.SalesTransaction == null)
            {
                GetSalesOrderDetailsByTransactionIdServiceRequest transactionIdServiceRequest = new GetSalesOrderDetailsByTransactionIdServiceRequest(request.TransactionId, SearchLocation.All);
                GetSalesOrderDetailsServiceResponse salesTransaction = await request.RequestContext.ExecuteAsync<GetSalesOrderDetailsServiceResponse>(transactionIdServiceRequest).ConfigureAwait(false);
                request.SalesTransaction = salesTransaction.SalesOrder;
            }

            bool isLoggingEnabled = await IsLoggingEnabledAsync(request.RequestContext);
            try
            {
                var (isZatcaEnabled, zatcaConfig, storeDetails, taxNumber, custDetails, custTrnResponse) = await GetZatcaConfigurationAndStoreDetails(request.RequestContext, request.SalesTransaction);
                if (!isZatcaEnabled)
                {
                    return new SendZatcaResponse();
                }

                string jsonRequest = await CreateZatcaInvoiceJson(request.RequestContext,request.SalesTransaction,storeDetails,taxNumber,zatcaConfig.BusinessProcessType,
                                      zatcaConfig.CustomerType,zatcaConfig.CountryCodeType,zatcaConfig.TaxScheme,zatcaConfig.TaxCategory,zatcaConfig.InvoiceTypeCode,
                                      zatcaConfig.InvoiceTypeName,custDetails,custTrnResponse,zatcaConfig.ReturnInvoiceTypeCode, zatcaConfig.SellerName);

                await SendInvoiceToApi(jsonRequest, request);

                return new SendZatcaResponse();
                

            }
            catch (Exception ex)
            {
                if (isLoggingEnabled)
                {
                    await LogErrorAsync(request.RequestContext, request.SalesTransaction.Id, request.SalesTransaction.ReceiptId, $"Error in ZatcaServiceRequest: {ex.ToString()}", null);
                }
                
                throw;
            }
        }
        private async Task<(bool isZatcaEnabled, ZatcaConfiguration config, StoreInfoModel storeDetails, string taxNumber, ZatcaCustomerModel custDetails, string CustTRN)> GetZatcaConfigurationAndStoreDetails(RequestContext requestContext, SalesTransaction salesTransaction)
        {
            bool isLoggingEnabled = await IsLoggingEnabledAsync(requestContext);
            try
            {
                long channelId = requestContext.GetChannel().RecordId;
                GetConfigurationParametersDataRequest dataRequest = new GetConfigurationParametersDataRequest(channelId);
                EntityDataServiceResponse<RetailConfigurationParameter> configResp = await requestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequest).ConfigureAwait(false);

                var configurationEnableParameter = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_ZATCA_ENABLED");
                bool isZatcaEnabled = configurationEnableParameter != null && configurationEnableParameter.Value == "1";

                if (!isZatcaEnabled)
                {
                    return (false, null, null, null, null, null);
                }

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
                    SellerName = GetParameterValue(configResp, "TSC_ZATCA_SELLERNAME")
                };

                GetStoreDetailsDataRequest getInfoRequest = new GetStoreDetailsDataRequest(salesTransaction.StoreId);
                GetStoreDetailsDataResponse storeinfoResponse = await requestContext.ExecuteAsync<GetStoreDetailsDataResponse>(getInfoRequest).ConfigureAwait(false);
                StoreInfoModel storeDetails = storeinfoResponse.StoreDetails.Results.FirstOrDefault();

                GetCustomerZatcaDataRequest getCustInfo = new GetCustomerZatcaDataRequest(salesTransaction.CustomerId);
                GetCustomerZatcaDataResponse getCustResp = await requestContext.ExecuteAsync<GetCustomerZatcaDataResponse>(getCustInfo).ConfigureAwait(false);

                GetCustomerTRNRequest getCustTrnRequest = new GetCustomerTRNRequest(salesTransaction.CustomerId);
                GetCustomerTRNResponse custTrnResponse = await requestContext.ExecuteAsync<GetCustomerTRNResponse>(getCustTrnRequest).ConfigureAwait(false);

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
                return (false, null, null, null, null, null);
            }
        }
        private string GetParameterValue(EntityDataServiceResponse<RetailConfigurationParameter> configResp, string parameterName)
        {
            return configResp.FirstOrDefault(x => x.Name.ToUpper() == parameterName)?.Value;
        }
        private async Task<string> CreateZatcaInvoiceJson(RequestContext requestContext,SalesTransaction salesTransaction,StoreInfoModel storeDetails,string taxNumber,
                  string businessProcessType,string customerType,string countryCodeType,string taxScheme,string taxCatagory,string invoiceTypeCode,
                  string invoiceTypeName,ZatcaCustomerModel custDetails,string custTrnResponse,string returnInvoiceTypeCode, string sellerName)
        {
            bool isLoggingEnabled = await IsLoggingEnabledAsync(requestContext);
            try
            {
                DateTime transactionDateTime = salesTransaction.CreatedDateTime.DateTime.ToUniversalTime();

                bool isReturn = salesTransaction.IsReturnByReceipt;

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
                        VATNumber = custTrnResponse ?? "",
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
                        ID = line.ItemId,
                        Qty = line.Quantity,
                        Unit = line.UnitOfMeasureSymbol,
                        NetAmount = line.NetAmount,
                        DiscountAmount = line.DiscountAmount,
                        ItemPrice = line.Price,
                        TaxAmount = line.TaxAmount,
                        LineAmount = line.TotalAmount,
                        ItemName = line.ItemId,
                        ItemNetPrice = (decimal)line.OriginalPrice,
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

                        SendZatcaRequest SalesTransactionDataRequest = (SendZatcaRequest)request;
                        SalesTransaction salesTransaction = SalesTransactionDataRequest.SalesTransaction;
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
                            // Update QR code data to the database
                            UpdateZatcaRequest updateQrCodeDataRequest = new UpdateZatcaRequest(qrCodeModel, salesTransaction.Id);
                            UpdateZatcaResponse updateQrCodeDataResponse = await request.RequestContext.ExecuteAsync<UpdateZatcaResponse>(updateQrCodeDataRequest).ConfigureAwait(false);

                            if (updateQrCodeDataResponse == null)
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
                            SendZatcaRequest SalesTransactionDataRequest = (SendZatcaRequest)request;
                            SalesTransaction salesTransaction = SalesTransactionDataRequest.SalesTransaction;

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
                    SendZatcaRequest SalesTransactionDataRequest = (SendZatcaRequest)request;
                    SalesTransaction salesTransaction = SalesTransactionDataRequest.SalesTransaction;
                    await LogErrorAsync(request.RequestContext, salesTransaction.Id, salesTransaction.ReceiptId, $"Error in API call: {ex.ToString()}", jsonRequest);
                }*/

                throw ex;
            }

        }
    }
}
