using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Data.Types;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.ArabicNameList;
using Tsc.Sapg.CommerceRuntime.Messages.Item;
using Tsc.Sapg.CommerceRuntime.Model;
using DataRow = Microsoft.Dynamics.Commerce.Runtime.Data.Types.DataRow;
using DataSet = Microsoft.Dynamics.Commerce.Runtime.Data.Types.DataSet;

namespace Tsc.Sapg.CommerceRuntime.DataSevices
{
    public class ItemDataService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetItemNameForProductsDataRequest),
                    typeof(GetArabicDescriptionListRequest)
                };
            }
        }

        public async Task<Response> Execute(Request request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            Type reqType = request.GetType();

            if (reqType == typeof(GetItemNameForProductsDataRequest))
            {
                return await this.GetArabicNameAsync((GetItemNameForProductsDataRequest)request).ConfigureAwait(false);
            }

            if (reqType == typeof(GetArabicDescriptionListRequest))
            {
                return await this.GetArabicNameListAsync((GetArabicDescriptionListRequest)request).ConfigureAwait(false);
            }
            else
            {
                string message = string.Format("Request '{0}' is not Supported", reqType);
            }
            throw new NotImplementedException();
        }


        public async Task<Response> GetArabicNameAsync(GetItemNameForProductsDataRequest request)
        {
            string sql = @"SELECT NAME,PRODUCT FROM EXT.ECORESPRODUCTTRANSLATIONVIEW WHERE PRODUCT IN (@productIds)  AND LANGUAGEID = 'ar-ae'";

            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {

                SqlQuery query = new SqlQuery();

                StringBuilder whereCondition = new StringBuilder();
                foreach (long productId in request.ProductIds)
                {
                    whereCondition.Append($"{productId}, ");
                }
                string parameterValue = whereCondition.ToString().Trim().Trim(',');
                sql = sql.Replace("@productIds", parameterValue);
                query.QueryString = sql;
                //query.Parameters.Add("@productIds", parameterValue);
                DataSet resultList = await dbContext.ExecuteQueryDataSetAsync(sql, new ParameterSet()).ConfigureAwait(false);

                List<ItemName> itemNames = new List<ItemName>();

                foreach (DataRow item in resultList.Tables[0].Rows)
                {

                    long productId = Convert.ToInt64(item["PRODUCT"]);
                    string name = Convert.ToString(item["NAME"]);

                    // Create a new ItemName object and add it to the list.
                    itemNames.Add(new ItemName { ProductId = productId, Name = name });


                }

                return new GetItemNameForProductsDataResponse(itemNames);
            }

        }
        public async Task<Response> GetArabicNameListAsync(GetArabicDescriptionListRequest request)
        {
            try
            {
                string sql = @"SELECT NAME,PRODUCT FROM EXT.ECORESPRODUCTTRANSLATIONVIEW WHERE PRODUCT IN (@productIds)  AND LANGUAGEID = 'ar-ae'";

                using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
                {

                    SqlQuery query = new SqlQuery();

                    StringBuilder whereCondition = new StringBuilder();
                    foreach (long productId in request.ProductIds)
                    {
                        whereCondition.Append($"{productId}, ");
                    }
                    string parameterValue = whereCondition.ToString().Trim().Trim(',');
                    sql = sql.Replace("@productIds", parameterValue);
                    query.QueryString = sql;
                    //query.Parameters.Add("@productIds", parameterValue);
                    DataSet resultList = await dbContext.ExecuteQueryDataSetAsync(sql, new ParameterSet()).ConfigureAwait(false);

                    List<ItemNamesArabic> itemNames = new List<ItemNamesArabic>();

                    foreach (DataRow item in resultList.Tables[0].Rows)
                    {

                        long productId = Convert.ToInt64(item["PRODUCT"]);
                        string name = Convert.ToString(item["NAME"]);

                        // Create a new ItemName object and add it to the list.
                        itemNames.Add(new ItemNamesArabic { ProductId = productId, Name = name });


                    }

                    return new GetArabicDescriptionListResponse(itemNames);
                }
            }
            catch (Exception ex)
            {
                return new GetArabicDescriptionListResponse(null);
            }
        }

    }
}

