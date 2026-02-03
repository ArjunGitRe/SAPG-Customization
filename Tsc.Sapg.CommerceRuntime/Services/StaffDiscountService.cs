using Microsoft.Dynamics.Commerce.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Tsc.Sapg.CommerceRuntime.Model;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using Microsoft.Dynamics.Commerce.Runtime.RealtimeServices.Messages;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.GetStaffDiscountMessage;
using Tsc.Sapg.CommerceRuntime.Messages.RemoveStaffDiscountMessage;
using Tsc.Sapg.CommerceRuntime.Messages.UpdateStaffDiscount;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    
     public class StaffDiscountService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[] 
                {
                    typeof(GetStaffDiscountRequest),
                    typeof(UpdateStaffDiscountLimitRequest),
                    typeof(RemoveDiscountRequest)
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            if (request is GetStaffDiscountRequest)
            {
                GetStaffDiscountResponse response = await HandleGetStaffDisocuntRequest(request).ConfigureAwait(false);
                return response;
            }
            else if(request is UpdateStaffDiscountLimitRequest)
            {
                UpdateStaffDiscountLimitResponse response = await HandleUpdateStaffDiscountLimitRequest(request).ConfigureAwait(false);
                return response;
            }
            else if (request is RemoveDiscountRequest)
            {
                RemoveDiscountResponse response = await HandleRemoveDiscountRequest(request).ConfigureAwait(false);
                return response;
            }
            else
            {
                string message = string.Format(CultureInfo.InvariantCulture, "Request '{0}' is not supported.",request.GetType());
                //RetailLogger.Log.GenericWarningEvent(message);
                throw new NotSupportedException(message);
            }
        }

        private static  async Task<GetStaffDiscountResponse> HandleGetStaffDisocuntRequest(Request request)
        {
            GetStaffDiscountResponse response = null;
            StaffDiscount discount = new StaffDiscount();
       
            GetStaffDiscountRequest staffDisocuntRequest = request as GetStaffDiscountRequest;
            string staffId = staffDisocuntRequest.StaffId;
            try
            {
                InvokeExtensionMethodRealtimeRequest transactionService = new InvokeExtensionMethodRealtimeRequest("getStaffDetails",staffId, 0);
                InvokeExtensionMethodRealtimeResponse results =
                     await request.RequestContext.ExecuteAsync<InvokeExtensionMethodRealtimeResponse>(transactionService).ConfigureAwait(false);
                discount.Status = "00";
                discount.AffiliationName = results.Result[4].ToString();
                discount.DiscountCode = results.Result[3].ToString();
                discount.DiscountBalance = decimal.Parse(results.Result[2].ToString());
                discount.EmployeeName = results.Result[5].ToString();
                discount.EmployeeId = staffId;
                discount.BusinessUnit = results.Result[6].ToString();
                discount.LastPurchaseDate = DateTime.Parse(results.Result[7].ToString());
                discount.LastPurchaseAmount = decimal.Parse(results.Result[9].ToString());


            }
            catch (HeadquarterTransactionServiceException exception)
            {
                discount.Status = "ERR001";
                discount.Message = exception.LocalizedMessage;
            }
            catch (Exception ex)
            {
                discount.Status = "ERR002";
                discount.Message = ex.Message;
            }
            response = new GetStaffDiscountResponse(discount);
            return response;
        }


        private static async Task<UpdateStaffDiscountLimitResponse> HandleUpdateStaffDiscountLimitRequest(Request request)
        {
            //UpdateStaffDiscountLimitResponse response = null;
            UpdateStaffDiscountLimitRequest updateLimitRequest = request as UpdateStaffDiscountLimitRequest;
            string staffId = updateLimitRequest.StaffId;
            decimal amountUsed = updateLimitRequest.DiscountAmount;
            string transactionId = updateLimitRequest.TransactionId;
            decimal transactionAmount = updateLimitRequest.TransactionAmount;
            string status = "";
            string message = "";
            DateTime currentDateTime = DateTime.Now;
            string formattedDateTime = currentDateTime.ToString("yyyy-MM-dd");
            try
            {
                InvokeExtensionMethodRealtimeRequest transactionService = new InvokeExtensionMethodRealtimeRequest("updateUsedAmount", staffId, amountUsed, transactionId, transactionAmount, formattedDateTime, "");
                InvokeExtensionMethodRealtimeResponse results =
                     await request.RequestContext.ExecuteAsync<InvokeExtensionMethodRealtimeResponse>(transactionService).ConfigureAwait(false);
                status = "00";
                message = "Updated";

            }
            catch (HeadquarterTransactionServiceException exception)
            {
                status = "ERR001";
                message = exception.LocalizedMessage;
            }
            catch (Exception ex)
            {
                status = "ERR002";
                message = ex.Message;
            }
            return new UpdateStaffDiscountLimitResponse(status, message);
        }

        private static async Task<RemoveDiscountResponse> HandleRemoveDiscountRequest(Request request)
        {
            RemoveDiscountRequest req = (RemoveDiscountRequest)request;
            string cartId = req.CartId;
            string couponCode = req.CouponCode;
            UpdateCouponCodesOnCartServiceRequest updateRequest = new UpdateCouponCodesOnCartServiceRequest(cartId, new List<string> { couponCode }, Microsoft.Dynamics.Commerce.Runtime.DataModel.CouponCodesOperation.Remove);
            UpdateCartServiceResponse updateResponse =await request.RequestContext.ExecuteAsync<UpdateCartServiceResponse>(updateRequest).ConfigureAwait(false);
            string code = updateResponse.Cart.DiscountCodes.Where(x => x == couponCode).FirstOrDefault();
            string status = "01";
            if (string.IsNullOrEmpty(code))
            {
                status = "00";
            }
            return new RemoveDiscountResponse(status);
        }

      
    }

}
