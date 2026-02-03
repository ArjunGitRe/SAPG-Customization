using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Data.Types;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using TSC.CashHandOver.CRT.DataModel;
using TSC.CashHandOver.CRT.Messages;
using TSC.CashHandOver.CRT.Messages.CashHandOver;
using TSC.CashHandOver.CRT.Types;

namespace TSC.CashHandOver.CRT.DataServices
{
    internal class PaymentMethodDataServices : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                         typeof(GetPaymentMethodRequest),
                         typeof(GetDenominationByCurrencyRequest),
                         typeof(InsertCashHandOverDetailsRequest)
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
            if (reqType == typeof(GetPaymentMethodRequest))
            {
                return GetPaymentMethodsAsync((GetPaymentMethodRequest)request);
            }
            if (reqType == typeof(GetDenominationByCurrencyRequest))
            {
                return GetAllDenominationByCurrency((GetDenominationByCurrencyRequest)request);
            }
            if (reqType == typeof(InsertCashHandOverDetailsRequest))
            {
                return InsertCashHandOverDetailsAsync((InsertCashHandOverDetailsRequest)request);
            }
            else
            {
                string message = string.Format(CultureInfo.InvariantCulture, "Request '{0}' is not supported.", reqType);
                throw new NotSupportedException(message);
            }
            
        }

        private async Task<Response> GetPaymentMethodsAsync(GetPaymentMethodRequest request)
        {

            ThrowIf.Null(request, "request");
            IList<PaymentMethod> paymentmethods = new List<PaymentMethod>();

         //Hardcoding because only cash type is using 
            PaymentMethod p1 = new PaymentMethod(0, "CASH");
            paymentmethods.Add(p1);

            return new GetPaymentMethodResponse(paymentmethods);




        }
        private async Task<Response> GetAllDenominationByCurrency(GetDenominationByCurrencyRequest request)
        {

            ThrowIf.Null(request, "request");
            IList<CashDenominations> cashDenominations = new List<CashDenominations>();

            GetDenominationByCurrencyRequest req = request as GetDenominationByCurrencyRequest;

            DataSet codeData;
            //using (DatabaseContext databaseContext = new DatabaseContext(req.RequestContext))
            //{
            //    string sql = $"SELECT [AMOUNT],[CURRENCY],StoreID FROM [ext].RETAILSTORECASHDECLARATIONTABLEVIEW where StoreId = '{req.RequestContext.GetDeviceConfiguration().StoreNumber}' AND CURRENCY='{req.Currency}'";
            //    codeData = await databaseContext.ExecuteQueryDataSetAsync(sql, new ParameterSet()).ConfigureAwait(false);
            //}
            using (DatabaseContext dbContext = new DatabaseContext(request.RequestContext))
            {
                string sql = @"SELECT [AMOUNT],[CURRENCY],StoreID FROM [ext].RETAILSTORECASHDECLARATIONTABLEVIEW where StoreId=@storeNumber AND CURRENCY=@currency ";

                ParameterSet parameters = new ParameterSet();
                
                parameters.Add("@storeNumber", request.RequestContext.GetDeviceConfiguration().StoreNumber);
                parameters.Add("@currency", req.Currency);
                codeData = await dbContext.ExecuteQueryDataSetAsync(sql, parameters).ConfigureAwait(false);
            }
            if (codeData != null)
            {
                foreach (DataRow dr in codeData.Tables[0].Rows)
                {

                    CashDenominations p1 = new CashDenominations()
                    {

                        DenominationName = dr["CURRENCY"].ToString(),
                        DenominationValue = Convert.ToDouble(dr["AMOUNT"])

                    };
                    cashDenominations.Add(p1);

                }

            }

            return new GetDenominationByCurrencyResponse(cashDenominations);

        }

        [Obsolete]
        private async Task<Response> InsertCashHandOverDetailsAsync(Request request)
        {
            try
            {
                //request.RequestContext.GetChannelConfiguration().InventLocationDataAreaId
                InsertCashHandOverDetailsRequest req = request as InsertCashHandOverDetailsRequest;
                using (CashHandOverHeaderType header = new CashHandOverHeaderType(req.HandOverDetails, request))
                using (CashHandOverLineType lines = new CashHandOverLineType(req.HandOverDetails.DenominationLines, request))
                using (DatabaseContext databaseContext = new DatabaseContext(req.RequestContext))
                {
                    ParameterSet parameters = new ParameterSet();
                    parameters.Add("@cashHandOverHeader", header.DataTable);
                    parameters.Add("@cashHandOverLines", lines.DataTable);

                    PagingInfo paging = new PagingInfo(1);
                    QueryResultSettings settings = new QueryResultSettings(paging);

                    int result = await databaseContext.ExecuteStoredProcedureNonQueryAsync("EXT.TSCINSERTCASHHANDOVERDETAILS", parameters, request.QueryResultSettings).ConfigureAwait(false);

                    return new InsertCashHandOverDetailsResponse("success", "");
                }
            }
            catch (Exception ex)
            {
                return new InsertCashHandOverDetailsResponse("error", ex.Message);
            }


        }



    }
}
