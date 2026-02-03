using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using PlanetWrapper.Models.Transaction;
using PlanetWrapper.Models;
using PlanetWrapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.PlanetData;
using Tsc.Sapg.CommerceRuntime.Messages.SendSmsMessage;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.Data;
using Newtonsoft.Json;
using Tsc.Sapg.CommerceRuntime.Messages.Item;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Tsc.Sapg.CommerceRuntime.Messages.GetPhoneNumber;
using System.IO;
using System.Net.Http;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class PlanetIntegrationService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(SendDataPlanetIntegrationRequest),
                    typeof(CancelDataPlanetIntegrationRequest),
                    typeof(GetTaxFreeCodeRequest)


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
            else if (request is SendDataPlanetIntegrationRequest)
            {
                return PlanetDataServiceRequest((SendDataPlanetIntegrationRequest)request);
            }
            else if (request is CancelDataPlanetIntegrationRequest)
            {
                return CancelPlanetDataServiceRequest((CancelDataPlanetIntegrationRequest)request);
            }
            else if (request is GetTaxFreeCodeRequest)
            {
                return GetTaxFreeCodeAsync((GetTaxFreeCodeRequest)request);
            }
            else
            {
                string message = string.Format("Request '{0}' is not supported.", "");

                throw new NotSupportedException(message);
            }
        }
        private async Task<Response> CancelPlanetDataServiceRequest(CancelDataPlanetIntegrationRequest request)
        {
            GetSalesOrderDetailsByTransactionIdServiceRequest transactionIdServiceRequest = new GetSalesOrderDetailsByTransactionIdServiceRequest(request.TransactionId, SearchLocation.All);
            GetSalesOrderDetailsServiceResponse salesTransaction = await request.RequestContext.ExecuteAsync<GetSalesOrderDetailsServiceResponse>(transactionIdServiceRequest).ConfigureAwait(false);

            GetPlanetIntegrationDataRequest getRequest = new GetPlanetIntegrationDataRequest(salesTransaction.SalesOrder.Id);
            GetPlanetIntegrationDataResponse getResponse = await request.RequestContext.ExecuteAsync<GetPlanetIntegrationDataResponse>(getRequest).ConfigureAwait(false);

            GetAuthenticationDetailsPlanetIntegrationRequest authReq = new GetAuthenticationDetailsPlanetIntegrationRequest(salesTransaction.SalesOrder.TerminalId);
            GetAuthenticationDetailsPlanetIntegrationResponse authResp = await request.RequestContext.ExecuteAsync<GetAuthenticationDetailsPlanetIntegrationResponse>(authReq).ConfigureAwait(false);

            long channelId = request.RequestContext.GetChannel().RecordId;
            GetConfigurationParametersDataRequest dataRequest = new GetConfigurationParametersDataRequest(channelId);
            EntityDataServiceResponse<RetailConfigurationParameter> configResp = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequest).ConfigureAwait(false);
            RetailConfigurationParameter configurationAuthParameter = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_PLANET_AUTH_URL");
            RetailConfigurationParameter configurationTransParameter = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_PLANET_NEW_TRAS_URL");
            RetailConfigurationParameter configurationCancelParameter = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_PLANET_CANCEL_TRANS_URL");

            AuthenticationResponse getTokenResponse = await AuthenticationService.GetToken(configurationAuthParameter.Value, authResp.AuthenticatePlanetDetails.TscClientId, authResp.AuthenticatePlanetDetails.TscClientSecret, authResp.AuthenticatePlanetDetails.TscGrandType).ConfigureAwait(false);
            CancelRefundTransaction cancelTransaction = cancelPlanetTransactionAsync(getResponse);
            //string jsontype = JsonConvert.SerializeObject(cancelTransaction);
            CancelRefundTransactionResponse transCancelResp = await TransactionService.CancelTaxRefundTransaction(configurationCancelParameter.Value, getTokenResponse.AccessToken, cancelTransaction).ConfigureAwait(false);

            if (transCancelResp != null && transCancelResp.TagNumber != null && !string.IsNullOrEmpty(transCancelResp.TagNumber))
            {
                CancelPlanetTaxRefundNumberRequest cancelPlanetTaxReq = new CancelPlanetTaxRefundNumberRequest(getResponse.PlanetDetails, getResponse.PlanetDetails.TransactionId, transCancelResp.TagNumber);
                CancelPlanetTaxRefundNumberResponse cancelPlanetTaxResp = await request.RequestContext.ExecuteAsync<CancelPlanetTaxRefundNumberResponse>(cancelPlanetTaxReq).ConfigureAwait(false);

            }
            return new CancelDataPlanetIntegrationResponse();
        }


        private async Task<Response> PlanetDataServiceRequest(SendDataPlanetIntegrationRequest request)
        {
            try
            {
                if (request.SalesTransactionDetails == null)
                {
                    GetSalesOrderDetailsByTransactionIdServiceRequest transactionIdServiceRequest = new GetSalesOrderDetailsByTransactionIdServiceRequest(request.TransactionId, SearchLocation.All);
                    GetSalesOrderDetailsServiceResponse salesTransaction = await request.RequestContext.ExecuteAsync<GetSalesOrderDetailsServiceResponse>(transactionIdServiceRequest).ConfigureAwait(false);
                    request.SalesTransactionDetails = salesTransaction.SalesOrder;
                }


                GetPlanetIntegrationDataRequest getRequest = new GetPlanetIntegrationDataRequest(request.SalesTransactionDetails.Id);
                GetPlanetIntegrationDataResponse getResponse = await request.RequestContext.ExecuteAsync<GetPlanetIntegrationDataResponse>(getRequest).ConfigureAwait(false);

                GetAuthenticationDetailsPlanetIntegrationRequest authReq = new GetAuthenticationDetailsPlanetIntegrationRequest(request.SalesTransactionDetails.TerminalId);
                GetAuthenticationDetailsPlanetIntegrationResponse authResp = await request.RequestContext.ExecuteAsync<GetAuthenticationDetailsPlanetIntegrationResponse>(authReq).ConfigureAwait(false);

                long channelId = request.RequestContext.GetChannel().RecordId;
                GetConfigurationParametersDataRequest dataRequest = new GetConfigurationParametersDataRequest(channelId);
                EntityDataServiceResponse<RetailConfigurationParameter> configResp = await request.RequestContext.ExecuteAsync<EntityDataServiceResponse<RetailConfigurationParameter>>(dataRequest).ConfigureAwait(false);
                RetailConfigurationParameter configurationAuthParameter = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_PLANET_AUTH_URL");
                RetailConfigurationParameter configurationTransParameter = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_PLANET_NEW_TRAS_URL");
                RetailConfigurationParameter configurationCancelParameter = configResp.FirstOrDefault(x => x.Name.ToUpper() == "TSC_PLANET_CANCEL_TRANS_URL");

                List<long> productIds = request.SalesTransactionDetails.SalesLines.Select(line => line.ProductId).ToList();
                GetItemNameProductsDataRequest getNameRequest = new GetItemNameProductsDataRequest(productIds);
                GetItemNameProductsDataResponse productNamesResponse = await request.RequestContext.ExecuteAsync<GetItemNameProductsDataResponse>(getNameRequest).ConfigureAwait(false);


                AuthenticationResponse getTokenResponse = await AuthenticationService.GetToken(configurationAuthParameter.Value, authResp.AuthenticatePlanetDetails.TscClientId, authResp.AuthenticatePlanetDetails.TscClientSecret, authResp.AuthenticatePlanetDetails.TscGrandType).ConfigureAwait(false);

                NewTransaction newTransaction = createPlanetTransactionAsync(getResponse, request.SalesTransactionDetails, authResp, productNamesResponse);

                string jsontype = JsonConvert.SerializeObject(newTransaction);
                NewTransactionResponse transResp = await TransactionService.NewTransaction(configurationTransParameter.Value, getTokenResponse.AccessToken, newTransaction).ConfigureAwait(false);

                if (transResp != null && transResp.TaxRefundResponse != null && !string.IsNullOrEmpty(transResp.TaxRefundResponse.TaxRefundTagNumber))
                {
                    UpdatePlanetTaxRefundNumberRequest updatePlanetTaxReq = new UpdatePlanetTaxRefundNumberRequest(getResponse.PlanetDetails, getResponse.PlanetDetails.TransactionId, transResp.TaxRefundResponse.TaxRefundTagNumber);
                    UpdatePlanetTaxRefundNumberResponse updatePlanetTaxResp = await request.RequestContext.ExecuteAsync<UpdatePlanetTaxRefundNumberResponse>(updatePlanetTaxReq).ConfigureAwait(false);

                }
                else
                {
                    throw new DataValidationException(DataValidationErrors.Microsoft_Dynamics_Commerce_Runtime_InvalidRequest,
                            transResp.Message)
                    { LocalizedMessage = transResp.Message };

                }

                //catch(HttpRequestException wex)
                //{
                //    wex.
                //    using (var stream = new StreamReader(wex..GetResponseStream()))
                //    {
                //        var resp =await stream.ReadToEndAsync().ConfigureAwait(false);
                //    }
                //}
                //catch (Exception ex)
                //{
                //    throw ex;
                //}
            }
            catch (CommerceException ex)
            {

                throw new DataValidationException(DataValidationErrors.Microsoft_Dynamics_Commerce_Runtime_InvalidRequest,
                             ex.Message)
                { LocalizedMessage = ex.Message };

            }

            return new SendDataPlanetIntegrationResponse();
        }
        public CancelRefundTransaction cancelPlanetTransactionAsync(GetPlanetIntegrationDataResponse getResponse)
        {
            string tagNumber = getResponse.PlanetDetails.TaxRefundCode;
            string note = "";
            return new CancelRefundTransaction
            {
                TagNumber = tagNumber,
                Note = note,
            };
        }

        private async Task<Response> GetTaxFreeCodeAsync(GetTaxFreeCodeRequest GetTaxFreeCodeRequest)
        {
            try
            {
                string query = @"SELECT TAXREFUNDCODE
                FROM [ext].[RETAILTRANSACTIONPLANETTRANS]
                WHERE TRANSACTIONID = @transId";
                SqlQuery sqlQuery = new SqlQuery();
                sqlQuery.QueryString = query;
                sqlQuery.Parameters.Add("@transId", GetTaxFreeCodeRequest.TransactionId);
                using (DatabaseContext dbContext = new DatabaseContext(GetTaxFreeCodeRequest.RequestContext))
                {
                    string code = await dbContext.ExecuteScalarAsync<string>(sqlQuery).ConfigureAwait(false);
                    return new GetTaxFreeCodeResponse(code, true);
                }
            }
            catch (Exception ex)
            {
                return new GetTaxFreeCodeResponse(ex.ToString(), false);
            }
        }

        public NewTransaction createPlanetTransactionAsync(GetPlanetIntegrationDataResponse getResponse, SalesTransaction salesTransaction, GetAuthenticationDetailsPlanetIntegrationResponse authResp, GetItemNameProductsDataResponse productNames)
        {
            //decimal grossMinusNet = salesTransaction.AmountPaid - salesTransaction.GrossAmount;

            bool issueTaxRefundTag = true;
            TimeZoneInfo uaeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arabian Standard Time");
            DateTime currentDateTime = DateTime.Now;
            DateTime DateUtc = currentDateTime.ToUniversalTime();
            DateTime dateUae = TimeZoneInfo.ConvertTimeFromUtc(DateUtc, uaeTimeZone);
            string date = dateUae.ToString("yyyy-MM-ddTHH:mm");          
            string receiptNumber = salesTransaction.ReceiptId;
            string terminal = authResp.AuthenticatePlanetDetails.TscTerminalId;
            string taxFreeId = "";
            string type = "RECEIPT";
            decimal totalBeforeVAT = salesTransaction.NetAmountWithoutTax;
            decimal vatIncl = salesTransaction.TaxAmount;
            decimal total = salesTransaction.AmountPaid;
            string description = salesTransaction.Name;
            var transactionItems = new List<TransactionItem>();



            foreach (var salesItem in salesTransaction.SalesLines)
            {
                string productName = productNames.ProductName.FirstOrDefault(p => p.ProductId == salesItem.ProductId).Name;

                var transactionItem = new TransactionItem
                {
                    //Price before VAT and after discount
                    UnitPrice = salesItem.NetAmountPerUnit,
                    Quantity = salesItem.Quantity,
                    //Net amount of the item before VAT (unitPrice * quantity).
                    NetAmount = salesItem.NetAmount,
                    VatAmount = salesItem.TaxAmount,
                    GrossAmount = salesItem.NetAmount + salesItem.TaxAmount,
                    Description = productName,
                    Code = salesItem.ItemId,
                    SerialNumber = salesItem.SerialNumber,
                    VatRate = 5,
                    //Todo Parameterize
                    VatCode = "5",
                    MerchandiseGroup = authResp.AuthenticatePlanetDetails.TscMerchandiseGroup,
                    TaxRefundEligible = true,
                };

                transactionItems.Add(transactionItem);
            }
            string firstName = getResponse.PlanetDetails.FirstName;
            string lastName = getResponse.PlanetDetails.LastName;
            string nationality = getResponse.PlanetDetails.Nationality;
            string countryOfResidence = getResponse.PlanetDetails.CountryOfResidence;
            string phoneNumber = getResponse.PlanetDetails.PhoneNumber;
            var birth = new Birth
            {
                Date = getResponse.PlanetDetails.BirthDate.ToString("yyyy-MM-dd"),
            };
            var shopperIdentityDocument = new ShopperIdentityDocument
            {
                Type = getResponse.PlanetDetails.ShopperIdentityDocumentType,
                IssuedBy = getResponse.PlanetDetails.ShopperIdentityDocumentIssuedBy,
                Number = getResponse.PlanetDetails.ShopperIdentityDocumentNumber,
            };


            return new NewTransaction
            {
                IssueTaxRefundTag = issueTaxRefundTag,
                Date = date,
                ReceiptNumber = receiptNumber,
                Terminal = terminal,
                TaxFreeId = taxFreeId,
                Type = type,
                Order = new Order
                {
                    TotalBeforeVAT = totalBeforeVAT,
                    VatIncl = vatIncl,
                    Total = total,
                    Items = transactionItems, // Use the list of TransactionItem objects
                },
                Shopper = new Shopper
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Nationality = nationality,
                    CountryOfResidence = countryOfResidence,
                    PhoneNumber = phoneNumber,
                    Birth = birth,
                    ShopperIdentityDocument = shopperIdentityDocument

                }
            };
        }
    }
}
