using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data;
using Microsoft.Dynamics.Commerce.Runtime.Data.Types;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Retail.Diagnostics.Extensions;
using System;
using System.Collections.Generic;

using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSC.CashHandOver.CRT.DataModel;
using TSC.CashHandOver.CRT.Messages;
using TSC.CashHandOver.CRT.Messages.CashHandOver;

namespace TSC.CashHandOver.CRT.DataServices
{
    public class ReceiptDataServices : IRequestHandlerAsync
    {
        IEnumerable<Type> IRequestHandlerAsync.SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                         typeof(GetRecepitPrintDetailsRequest)
                };

            }
        }
        Task<Response> IRequestHandlerAsync.Execute(Request request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            Type reqType = request.GetType();
            if (reqType == typeof(GetRecepitPrintDetailsRequest))
            {
                return GetReceiptPrintDetails((GetRecepitPrintDetailsRequest)request);
            }
            else
            {
                string message = string.Format(CultureInfo.InvariantCulture, "Request '{0}' is not supported.", reqType);
                throw new NotSupportedException(message);
            }


        }


        private async Task<Response> GetReceiptPrintDetails(GetRecepitPrintDetailsRequest request)
        {

            ThrowIf.Null(request, "request");

            GetRecepitPrintDetailsRequest req = request as GetRecepitPrintDetailsRequest;

            DataSet currentShiftHeader, currentShiftLines;
            CashHandOverHeader cashHandOverHeader = new CashHandOverHeader();
            List<CashHandOverLines> cashHandOverLines = new List<CashHandOverLines>();
            int maxCharsPerLine =55 ;
            string remarks = "";
            decimal totalAmount = 0;
            string linesStrings = "-------------------------------------------------------\r\n";
            using (DatabaseContext databaseContext = new DatabaseContext(req.RequestContext))
            {
                string sql1 = $"SELECT TOP 1 *  FROM [ext].[RETAILTRANSACTIONCASHHANDOVER] Where TERMINAL=@terminalId order by SHIFTDATE desc";
                
                ParameterSet parameters = new ParameterSet();
                parameters.Add("@terminalId", request.RequestContext.GetDeviceConfiguration().TerminalId);
                currentShiftHeader = await databaseContext.ExecuteQueryDataSetAsync(sql1, parameters).ConfigureAwait(false);

                if (currentShiftHeader.Tables[0].Rows.Count > 0)
                {
                    var recId = currentShiftHeader.Tables[0].Rows[0]["RECID"];
                    remarks= currentShiftHeader.Tables[0].Rows[0]["REMARKS"].ToString();
                    string sql2 = $"select * from [ext].[RETAILTRANSACTIONCASHHANDOVERTRANS] b where CASHHANDOVERID=" + recId;
                    currentShiftLines = await databaseContext.ExecuteQueryDataSetAsync(sql2, new ParameterSet()).ConfigureAwait(false);

                    DataTable headerTable = currentShiftHeader.Tables[0];

                    {
                        cashHandOverHeader.Staff = headerTable.Rows[0]["STAFF"].ToString();
                        cashHandOverHeader.Store = headerTable.Rows[0]["STORE"].ToString();
                        cashHandOverHeader.Terminal = headerTable.Rows[0]["TERMINAL"].ToString();
                        cashHandOverHeader.Shift = headerTable.Rows[0]["SHIFT"].ToString();
                        cashHandOverHeader.CashierOut = headerTable.Rows[0]["CASHIEROUT"].ToString();
                        cashHandOverHeader.CashierIn = headerTable.Rows[0]["CASHIERIN"].ToString();
                        cashHandOverHeader.TransDate = Convert.ToDateTime(headerTable.Rows[0]["TRANSDATE"]);
                        cashHandOverHeader.TransTime = Convert.ToDateTime(headerTable.Rows[0]["TRANSTIME"].ToString());
                    }

                    foreach (DataRow dr in currentShiftLines.Tables[0].Rows)
                    {
                        CashHandOverLines line = new CashHandOverLines()
                        {
                            CashHandOverID = dr["CASHHANDOVERID"].ToString(),
                            DenominationQty = Convert.ToInt32(dr["DENOMINATIONQTY"]),
                            Denomination = Convert.ToDecimal(dr["DENOMINATION"]),
                            AmountTendered = Convert.ToDecimal(dr["AMOUNTTENDERED"])

                        };

                        string lines = string.Format("\r\n\t{0,10}:....{1,5}.....\t{2,10}\r\n", line.Denomination.ToString("0.00"), line.DenominationQty.ToString("00"), line.AmountTendered.ToString("0.00"));
                        linesStrings += lines;
                        totalAmount += line.AmountTendered;
                        cashHandOverLines.Add(line);

                    }

                }


            }
            string wrappedRemarks = WrapText(remarks, maxCharsPerLine);
            string headerString = string.Format("-------------------------------------------------------\r\nCash HandOver\r\n-------------------------------------------------------\r\nStore Id........:   {0}  Date.......:  {1}\r\nOperator ID.....:       {2}  Time.......:{3} \r\nRegister number.:   {4}  \r\nShift ID........: {5,12}  \r\nOutgoing Cashier: {6,12}  \r\nIncoming Cashier: {7,12} \r\n", cashHandOverHeader.Store, cashHandOverHeader.TransDate.ToString("d"), cashHandOverHeader.Staff, cashHandOverHeader.TransTime.ToString("HH:mm:ss tt"), cashHandOverHeader.Terminal, cashHandOverHeader.Shift, cashHandOverHeader.CashierOut, cashHandOverHeader.CashierIn);
            string footerString = string.Format("-------------------------------------------------------\r\nTOTAL.........................: {0,10}\r\n\r\nRemarks:\r\n {1}", totalAmount.ToString("0.00"), wrappedRemarks);


            GetPrintersDataRequest getPrintersDataRequest = new GetPrintersDataRequest(cashHandOverHeader.Terminal, ReceiptType.XReport, QueryResultSettings.AllRecords);
          
           var dt = await PrinterDetails(cashHandOverHeader.Terminal, cashHandOverHeader.Store, req.RequestContext).ConfigureAwait(false);
            string printerName = dt.Rows[0]["PRINTERDEVICENAME"].ToString();
            string printerType = dt.Rows[0]["PRINTER"].ToString();
            string terminal = dt.Rows[0]["TERMINALRECID"].ToString();
            string hardwareProfileId = dt.Rows[0]["HARDWAREPROFILE"].ToString();
            // string hardwareProfileId = getPrintersDataRequest.HardwareProfileId.ToString();

            //Name: "Microsoft Print to PDF",
            //           PrinterType: 2,
            //           Terminal: 68719479305,
            //           PrintBehaviorValue: 0,
            //           HardwareProfileId: "HW002",
            return new GetRecepitPrintDetailsResponse(headerString, linesStrings, footerString, printerName, printerType, terminal, hardwareProfileId);





        }

        private string WrapText(string text, int maxCharsPerLine)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            StringBuilder wrappedText = new StringBuilder();
            int charCount = 0;

            foreach (char c in text)
            {
                wrappedText.Append(c);
                charCount++;

                if (charCount >= maxCharsPerLine)
                {
                    wrappedText.AppendLine();
                    charCount = 0;
                }
            }

            return wrappedText.ToString();
        }

        private async Task<DataTable> PrinterDetails(string terminalId, string storeId, RequestContext requestContext)
        {


            DataSet codeData;
            using (DatabaseContext databaseContext = new DatabaseContext(requestContext))
            {
                string sql = $"SELECT * FROM [ext].RETAILHARDWAREPROFILEVIEW where TERMINALID=@terminalId";
                ParameterSet parameterSet = new ParameterSet();
                parameterSet.Add("@terminalId", terminalId);
                codeData = await databaseContext.ExecuteQueryDataSetAsync(sql, parameterSet).ConfigureAwait(false);
            }

            return codeData.Tables[0];
        }


    }

}

