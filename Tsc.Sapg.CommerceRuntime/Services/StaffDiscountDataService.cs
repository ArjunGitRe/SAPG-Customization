using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Tsc.Sapg.CommerceRuntime.Messages.GetStaffDiscountMessage;
using Tsc.Sapg.CommerceRuntime.Messages.RemoveStaffDiscountMessage;
using Tsc.Sapg.CommerceRuntime.Messages.StaffDiscount.Data;
using Tsc.Sapg.CommerceRuntime.Messages.UpdateStaffDiscount;

namespace Tsc.Sapg.CommerceRuntime.Services
{

    public class StaffDiscountDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(UpdateStaffDiscountPurchaseDetailDataRequest)
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {
            if (request is UpdateStaffDiscountPurchaseDetailDataRequest updateStaffDiscountPurchaseDetailDataRequest)
            {
                return await HandleUpdateStaffDiscountPurchaseDetailDataRequestAsync(updateStaffDiscountPurchaseDetailDataRequest).ConfigureAwait(false);
            }
            throw new NotSupportedException();
        }

        private async Task<Response> HandleUpdateStaffDiscountPurchaseDetailDataRequestAsync(UpdateStaffDiscountPurchaseDetailDataRequest request)
        {
            string staffid = "";
            AttributeValueBase attributeValue = request.SalesTransaction.AttributeValues.FirstOrDefault(x => x.Name == "STAFFDISCOUNTSTAFF");
            
            if(attributeValue != null)
            {
                staffid = attributeValue.ToString();
            }
            //try
            //{

                string sql = @"INSERT INTO [ext].[TSCEMPPURCHDETAIL] ([PERSONNELNUMBER],[RECEIPTID],[TRANSACTIONID],[AMOUNT],[COMMENTS],[STOREID],[STAFFID],[EXPCATEGORY],[DATAAREAID],
                               [MODIFIEDDATETIME],[CREATEDDATETIME])
                                VALUES(@custid,@recptId,@transId,@disAmount,'This is a comment',@storeID,@staffID,'CategoryXYZ',@dataAreaId,@createdDate,@modifiedDate)";
                using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
                {
                    SqlQuery sqlQuery = new SqlQuery();
                    sqlQuery.QueryString = sql;
                    sqlQuery.Parameters.Add("@custid", request.SalesTransaction.CustomerId);
                    sqlQuery.Parameters.Add("@recptId", request.SalesTransaction.ReceiptId);
                    sqlQuery.Parameters.Add("@transId", request.SalesTransaction.Id);
                    sqlQuery.Parameters.Add("@disAmount", request.SalesTransaction.DiscountAmount);
                    sqlQuery.Parameters.Add("@storeID", request.SalesTransaction.StoreId);
                    sqlQuery.Parameters.Add("@staffID", staffid);
                    sqlQuery.Parameters.Add("@dataAreaId", request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId);
                    sqlQuery.Parameters.Add("@createdDate", request.SalesTransaction.CreatedDateTime);
                    sqlQuery.Parameters.Add("@modifiedDate", request.SalesTransaction.ModifiedDateTime);
                    await dbContext.ExecuteNonQueryAsync(sqlQuery).ConfigureAwait(false);
                }
                return new UpdateStaffDiscountPurchaseDetailDataResponse("Inserted");
            //}
            //catch (Exception ex)
            //{

            //    return new UpdateStaffDiscountPurchaseDetailDataResponse("Error on Insertion");
            //}
        }
    }
}
