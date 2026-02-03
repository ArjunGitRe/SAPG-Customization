using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using TSC.CashHandOver.CRT.DataModel;
using TSC.CashHandOver.CRT.Messages;
using TSC.CashHandOver.CRT.Messages.CashHandOver;

namespace TSC.CashHandOver.CRT.DataServices
{
    public class CashierDataServices : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(GetAllCashiersDataRequest),
                    typeof(ValidateCashierRequest)
                    //typeof(GetPaymentMethodRequest)
                };

            }
        }
        public Task<Response> Execute(Request request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            Type reqType = request.GetType();
            if (reqType == typeof(GetAllCashiersDataRequest))
            {
                return GetAllCashiers((GetAllCashiersDataRequest)request);
            }
            else if (reqType == typeof(ValidateCashierRequest))
            {
                return IsCashierExist((ValidateCashierRequest)request);

            }

            else
            {
                string message = string.Format(CultureInfo.InvariantCulture, "Request '{0}' is not supported.", reqType);
                throw new NotSupportedException(message);
            }

        }

        private async Task<Response> GetAllCashiers(GetAllCashiersDataRequest request)
        {

            ThrowIf.Null(request, "request");
            List<Cashier> cashiers = new List<Cashier>();
            using (DatabaseContext databaseContext = new DatabaseContext(request.RequestContext))
            {
                GetAllCashiersDataRequest req = request as GetAllCashiersDataRequest;
                string query = "SELECT * from cashiermaster WHERE storeid = @storeid AND ITEMLINENUM = @lineNum";
                ParameterSet parameter = new ParameterSet();
                parameter.Add("@storeid", req.StoreNumber);
                var data = await databaseContext.ExecuteQueryDataSetAsync(query, parameter).ConfigureAwait(false);

                //DataRow row = data.Tables[0].Rows[0];
                foreach (DataRow row in data.Tables[0].Rows)
                {
                    Cashier cashier = new Cashier
                    {
                        Id = row["ID"].ToString(),
                        Name = row["NAME"].ToString()
                    };
                    cashiers.Add(cashier);
                }
            }


            return new GetAllCashiersDataResponse(cashiers);
        }

        private async Task<Response> IsCashierExist(ValidateCashierRequest request)
        {
            bool flag1 = false, flag2 = false;
            string message = string.Empty;
            ValidateCashierRequest req = request as ValidateCashierRequest;
            ThrowIf.Null(request, "request");
            flag1 = ValidateCashierinDB(req.CashierIn, req.RequestContext);
            if (!flag1)
            { message = "Incoming "; }
            flag2 = ValidateCashierinDB(req.CashierOut, req.RequestContext);
            if (!flag1 && !flag2)
            {
                message = message + " and Outgoing ";
            }
            else
            {
                if (!flag2)
                    message = message + "Outgoing ";
            }

            message = message + "cashier InValid";
            if (!flag1 || !flag2)
            {
                return new ValidateCashierResponse(false, message);
            }
            else
                return new ValidateCashierResponse(true, "success");

        }

        [Obsolete]
        private bool ValidateCashierinDB(string cashier, RequestContext req)
        {
            using (DatabaseContext databaseContext = new DatabaseContext(req))
            {
                var sqlQuery = new SqlQuery
                {
                    QueryString = $"SELECT Count(*) FROM [ax].[HCMWORKER] where PERSONNELNUMBER='" + cashier + "'"
                };
                //taxQuery.Parameters.Add("@storeId", resp.SalesOrder.StoreId);
                int count = databaseContext.ExecuteScalar<int>(sqlQuery);
                if (count > 0)
                {
                    return true;
                }
                else
                    return false;
            }



        }

    }
}

