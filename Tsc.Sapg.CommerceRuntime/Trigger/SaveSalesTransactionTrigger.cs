using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.DataAccess.SqlServer;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Enums;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount;
using Tsc.Sapg.CommerceRuntime.Messages.LoyaltyCustomerDiscount.Data;
using TSC.CommerceExtensions;
using PlanetWrapper;
using PlanetWrapper.Models;
using PlanetWrapper.Models.Transaction;
using Tsc.Sapg.CommerceRuntime.Model;
using Tsc.Sapg.CommerceRuntime.Model.SqlType.Batch;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.Data;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails;
using System.Transactions;
using Newtonsoft.Json;
using Tsc.Sapg.CommerceRuntime.Messages.PlanetIntegrationDetails.PlanetData;
using Tsc.Sapg.CommerceRuntime.Messages.UpdateIntCustomerLoyalty;
using Tsc.Sapg.CommerceRuntime.Messages.UpdateLoyaltyUsed;
using System.Net;
using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using Tsc.Sapg.CommerceRuntime.Messages.StaffDiscount.Data;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Extensions.Logging;
using Tsc.Sapg.CommerceRuntime.Messages.ThresholdVoucher.Data;
using Microsoft.Dynamics.Commerce.Runtime.RealtimeServices.Messages;
using Tsc.Sapg.CommerceRuntime.Model.Zatca;
using CustomerType = Tsc.Sapg.CommerceRuntime.Model.Zatca.CustomerType;

namespace Tsc.Sapg.CommerceRuntime.Trigger
{

    public class SaveSalesTransactionTrigger : IRequestTriggerAsync
    {
            /*
         1. Updating batches on lines to db after the transaction is saved
         */

        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] { 
                    typeof(SaveSalesTransactionDataRequest)
                };
            }
        }

        
        public async Task OnExecuted(Request request, Response response)
        {
          
            if (request is SaveSalesTransactionDataRequest)
            {
                SaveSalesTransactionDataRequest saveSalesTransactionDataRequest = (SaveSalesTransactionDataRequest)request;
                
                SalesTransaction salesTransaction = saveSalesTransactionDataRequest.SalesTransaction;


                if (salesTransaction.EntryStatus == Microsoft.Dynamics.Commerce.Runtime.DataModel.TransactionStatus.Voided)
                {
                    object voucherCode = salesTransaction.GetProperty("TSCTHRESHOLDVOUCHERCODE");
                    if (voucherCode != null)
                    {
                        try
                        {
                            await ReinstateCouponAsync(request.RequestContext, voucherCode.ToString());
                        }
                        finally
                        {

                        }
                    }
                }
 
                GetPlanetIntegrationDataResponse getResponse = await getplanetdetailsAsync(request, salesTransaction).ConfigureAwait(false);
                if (getResponse != null && getResponse.PlanetDetails != null)
                {
                    await NewTransactionAsync(saveSalesTransactionDataRequest, getResponse).ConfigureAwait(false);
                }
                SaveSalesTransactionDataRequest saveSalesRequest = (SaveSalesTransactionDataRequest)request;
                
                if (saveSalesRequest.SalesTransaction.EntryStatus == Microsoft.Dynamics.Commerce.Runtime.DataModel.TransactionStatus.Normal
                      && saveSalesRequest.SalesTransaction.ExtensibleSalesTransactionType == ExtensibleSalesTransactionType.Sales)
                {
                    
                    await UpdateBatch(saveSalesRequest).ConfigureAwait(false);
                    await UpdateLoyaltyDiscountInformationAsync(request).ConfigureAwait(false);
                    //await UpdateAsRedeemed(request.RequestContext, cart).ConfigureAwait(false);

                    //await NewTransactionAsync(salesTransactions, getResponse).ConfigureAwait(false);
                }
                if (saveSalesTransactionDataRequest.SalesTransaction.AttributeValues.Count>0)
                {
                    UpdateStaffDiscountPurchaseDetailDataRequest updateStaffDiscountPurch=new UpdateStaffDiscountPurchaseDetailDataRequest(saveSalesTransactionDataRequest.SalesTransaction);
                    UpdateStaffDiscountPurchaseDetailDataResponse res = await request.RequestContext.ExecuteAsync<UpdateStaffDiscountPurchaseDetailDataResponse>(updateStaffDiscountPurch).ConfigureAwait(false);
   
                }

          
              
            }
            
            //return Task.CompletedTask;
        }

        async Task ReinstateCouponAsync(RequestContext context, string voucherCode)
        {
            InvokeExtensionMethodRealtimeRequest reinstateVoucherRealTimeRequest = new InvokeExtensionMethodRealtimeRequest("ResetVoucherCouponRedeemedStatus", voucherCode);
            InvokeExtensionMethodRealtimeResponse updateVoucherRedeemedRealTimeResponse = await context.ExecuteAsync<InvokeExtensionMethodRealtimeResponse>(reinstateVoucherRealTimeRequest)
                .ConfigureAwait(false);

        }


        public async Task<GetPlanetIntegrationDataResponse> getplanetdetailsAsync(Request request, SalesTransaction salesTransaction)
        {
            try
            {
             GetPlanetIntegrationDataRequest getRequest = new GetPlanetIntegrationDataRequest(salesTransaction.Id);
           
            GetPlanetIntegrationDataResponse getResponse = await request.RequestContext.ExecuteAsync<GetPlanetIntegrationDataResponse>(getRequest).ConfigureAwait(false);
             return getResponse;
            }
            catch (Exception e) { 
             return null;
            }
           
        }

        public async Task OnExecuting(Request request)
        {
            

        }
        public async Task UpdateLoyaltyDiscountInformationAsync(Request request)
        {
            try
            {
                SaveSalesTransactionDataRequest req = request as SaveSalesTransactionDataRequest;
                bool loyaltyDiscountUsed = req.SalesTransaction.CheckLoyaltyCustomerDiscountApplied();
                if (loyaltyDiscountUsed)
                {
                    bool isInternationalCustomerDiscount = req.SalesTransaction.CheckLoyaltyDiscountIsForInternationalCustomer();
                    if (isInternationalCustomerDiscount)
                    {
                        string customerId = req.SalesTransaction.CustomerId;

                        //Update realtime
                        UpdateInternationalCustLoyaltyDiscountStatusRealtimeRequest updateRtsRequest = new UpdateInternationalCustLoyaltyDiscountStatusRealtimeRequest(customerId, LoyaltyDiscountStatus.Used);
                        UpdateInternationalCustLoyaltyDiscountStatusRealtimeResponse resp = await request.RequestContext.ExecuteAsync<UpdateInternationalCustLoyaltyDiscountStatusRealtimeResponse>(updateRtsRequest).ConfigureAwait(false);
                        if(resp.Status==true)
                        {
                            UpdateInternationalCustomerLoyaltyDiscountUsedRequest reque = new UpdateInternationalCustomerLoyaltyDiscountUsedRequest(customerId, LoyaltyDiscountStatus.Used);
                            UpdateInternationalCustomerLoyaltyDiscountUsedResponse response= await request.RequestContext.ExecuteAsync<UpdateInternationalCustomerLoyaltyDiscountUsedResponse>(reque).ConfigureAwait(false);
                        }
                    }
                    else
                    {
                        string otp = req.SalesTransaction.GetLoyaltyDiscountOtp();
                        string customerId = req.SalesTransaction.CustomerId;
                        if (!string.IsNullOrEmpty(otp))
                        {
                            SaveRedeemedLoyaltyDiscountOtpDataRequest saveRedeemedReq = new SaveRedeemedLoyaltyDiscountOtpDataRequest(customerId, otp);
                            await request.RequestContext.ExecuteAsync<SaveRedeemedLoyaltyDiscountOtpDataResponse>(saveRedeemedReq).ConfigureAwait(false);

                            UpdateLoyaltyCustomerDiscountAsUsedDataRequest updateReq = new UpdateLoyaltyCustomerDiscountAsUsedDataRequest(customerId, otp);
                            await request.RequestContext.ExecuteAsync<UpdateLoyaltyCustomerDiscountAsUsedDataResponse>(updateReq).ConfigureAwait(false);

                        }
                        UpdateLoyaltyDiscountStatusRealtimeRequest updateRtsRequest = new UpdateLoyaltyDiscountStatusRealtimeRequest(customerId, LoyaltyDiscountStatus.Used);
                        UpdateLoyaltyDiscountStatusRealtimeResponse resp = await request.RequestContext.ExecuteAsync<UpdateLoyaltyDiscountStatusRealtimeResponse>(updateRtsRequest).ConfigureAwait(false);

                        if(resp.PromotionRtsResponse)
                        {
                            SetLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequest setLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequest =
                                new SetLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequest(req.SalesTransaction.CustomerId, req.SalesTransaction.GetLoyaltyDiscountOtp());
                            SetLoyaltyDiscountRedeemedUpdatedInBackOfficeDataResponse updateLoyaltyCustomerDiscountOtpAsRemeedInBackOfficeResponse =
                                await request.RequestContext.ExecuteAsync<SetLoyaltyDiscountRedeemedUpdatedInBackOfficeDataResponse>(setLoyaltyDiscountRedeemedUpdatedInBackOfficeDataRequest).ConfigureAwait(false);

                            //update in local if redeemed
                            UpdateCustomerLoyaltyUsedRequest updateCustomerLoyaltyUsedRequest = new UpdateCustomerLoyaltyUsedRequest(customerId, LoyaltyDiscountStatus.Used);
                            UpdateCustomerLoyaltyUsedResponse updateCustomerLoyaltyUsedResponse = await request.RequestContext.ExecuteAsync<UpdateCustomerLoyaltyUsedResponse>(updateCustomerLoyaltyUsedRequest).ConfigureAwait(false);
                        }

                    }
                }
            }
            catch(Exception ex)
            {
                //Log
            }
        }


        private async Task UpdateBatch(SaveSalesTransactionDataRequest request)
        {
            TscItemBatchType batchType = new TscItemBatchType(request.SalesTransaction.SalesLines.ToList(), request.SalesTransaction.Id);
            using (SqlServerDatabaseContext dbContext = new SqlServerDatabaseContext(request.RequestContext))
            {
                ParameterSet parameters = new ParameterSet();
                parameters.Add("@batchInfo", batchType);
                await dbContext.ExecuteStoredProcedureNonQueryAsync("EXT.TSCUPDATEBATCHONSALESLINE", parameters, null).ConfigureAwait(false);
            }
        }


        // Method to get authentication token
        public async Task<AuthenticationResponse> NewTransactionAsync(SaveSalesTransactionDataRequest request, GetPlanetIntegrationDataResponse getResponse)
        {
            try
            {
                //SalesTransaction salesTransaction = new SalesTransaction();
                SaveSalesTransactionDataRequest saveSalesTransactionDataRequest = request;

                SalesTransaction salesTransactions = saveSalesTransactionDataRequest.SalesTransaction;

                SendDataPlanetIntegrationRequest sendRequest = new SendDataPlanetIntegrationRequest(salesTransactions.Id, salesTransactions);
                SendDataPlanetIntegrationResponse sendResponse = await request.RequestContext.ExecuteAsync<SendDataPlanetIntegrationResponse>(sendRequest).ConfigureAwait(false);

                
            }
            catch (Exception ex)
            {

                throw ex;
            }
           return new AuthenticationResponse();
        }
       
        // Method to create a new transaction
       
        /*public NewTransaction createTransactionAsync(GetPlanetIntegrationDataResponse getResponse, SalesTransaction salesTransaction, AuthenticatePlanetIntegrationResponse authResp)
        {
            // Calculate the difference between GrossAmount and NetAmount
            decimal grossMinusNet = salesTransaction.AmountPaid - salesTransaction.GrossAmount;

            bool issueTaxRefundTag = true;
            DateTime currentDateTime = DateTime.Now;
            string date = currentDateTime.ToString("yyyy-MM-ddTHH:mm");

            //string date = salesTransaction.TransactionDate.ToString("yyyy-MM-ddTHH:mm");
            string receiptNumber = salesTransaction.ReceiptId;
            string terminal = authResp.AuthenticatePlanetDetails.TscTerminalId;
            string taxFreeId = "";
            string type = "RECEIPT";
            decimal totalBeforeVAT = salesTransaction.NetAmountWithoutTax;
            decimal vatIncl = grossMinusNet;
            decimal total = salesTransaction.AmountPaid;
    
            var transactionItems = new List<TransactionItem>();

            foreach (var salesItem in salesTransaction.SalesLines)
            {
                var transactionItem = new TransactionItem
                {
                    UnitPrice = salesItem.NetPrice.ToString(),
                    Quantity = salesItem.Quantity,
                    NetAmount = salesItem.NetAmount,
                    VatAmount = salesItem.TaxAmount,
                    GrossAmount = salesItem.NetAmount + salesItem.TaxAmount,
                    Description = salesItem.Description,
                    Code = salesItem.ItemId,
                    SerialNumber = salesItem.SerialNumber,
                    VatRate = 5,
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
        }*/

        // Method to cancel a refund transaction
       /* public CancelRefundTransaction CancelRefundTransactionAsync()
        {
            string tagNumber = "";
            string note = "";
            return new CancelRefundTransaction
            {
                TagNumber = tagNumber,
                Note = note,
            };
        }*/
    }
}
