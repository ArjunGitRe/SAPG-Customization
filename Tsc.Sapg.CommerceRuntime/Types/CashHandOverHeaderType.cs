using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Data.Types;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Configuration;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Text;
using TSC.CashHandOver.CRT.DataModel;

namespace TSC.CashHandOver.CRT.Types
{
    public sealed class CashHandOverHeaderType : TableType
    {
        private static class TableTypeFields
        {
            internal const string Terminal = "TERMINAL";

            internal const string BusinessDate = "BUSSINESSDATE";

           // internal const string Channel = "CHANNEL";

            internal const string Staff = "STAFF";

            internal const string Currency = "CURRENCY";

            internal const string Store = "STORE";

            internal const string TransDate = "TRANSDATE";

            internal const string TransTime = "TRANSTIME";

            internal const string Shift = "SHIFT";

            internal const string ShiftDate = "SHIFTDATE";
            internal const string PosCurrency = "POSCURRENCY";
            internal const string AmountTendered = "AMOUNTTENDERED";

            internal const string CashierOut = "CASHIEROUT";
            internal const string CashierIn = "CASHIERIN";
            internal const string Tendertype = "TENDERTYPE";
            internal const string Remarks = "REMARKS";
            internal const string Dataareaid = "DATAAREAID";


        }
        private DataRow CreateDataRow(CashHandOverHeader cashHandOverHeader,Request req)
        {
            DataRow dataRow = base.DataTable.NewRow();
            dataRow["TERMINAL"] = req.RequestContext.GetTerminal().TerminalId;
            dataRow["BUSSINESSDATE"] = cashHandOverHeader.BusinessDate;
            //dataRow["CHANNEL"] = req.RequestContext.GetTerminal().ChannelId;
            dataRow["STAFF"] = req.RequestContext.GetPrincipal().UserId;
            dataRow["CURRENCY"] = cashHandOverHeader.Currency;
            dataRow["STORE"] = req.RequestContext.GetDeviceConfiguration().StoreNumber;
            dataRow["TRANSDATE"] = cashHandOverHeader.TransDate;
            dataRow["TRANSTIME"] = cashHandOverHeader.TransTime;
            dataRow["SHIFT"] = req.RequestContext.GetPrincipal().ShiftId;
            dataRow["SHIFTDATE"] = cashHandOverHeader.ShiftDate;

            dataRow["POSCURRENCY"] = req.RequestContext.GetChannelConfiguration().Currency;
            dataRow["AMOUNTTENDERED"] = cashHandOverHeader.AmountTendered;
            dataRow["CASHIEROUT"] = cashHandOverHeader.CashierOut;
            dataRow["CASHIERIN"] = cashHandOverHeader.CashierIn;
            dataRow["TENDERTYPE"] = cashHandOverHeader.Tendertype;
            dataRow["REMARKS"] = cashHandOverHeader.Remarks;
            dataRow["DATAAREAID"] = req.RequestContext.GetChannelConfiguration().InventLocationDataAreaId;

            return dataRow;
        }
        protected override void CreateTableSchema()
        {
            base.DataTable.Columns.Add("TERMINAL", typeof(string));
            base.DataTable.Columns.Add("BUSSINESSDATE", typeof(DateTime));
           // base.DataTable.Columns.Add("CHANNEL", typeof(string));
            base.DataTable.Columns.Add("CURRENCY", typeof(string));
            base.DataTable.Columns.Add("STAFF", typeof(string));

            base.DataTable.Columns.Add("STORE", typeof(string));
            base.DataTable.Columns.Add("TRANSDATE", typeof(DateTime));
            base.DataTable.Columns.Add("TRANSTIME", typeof(DateTime));
            base.DataTable.Columns.Add("POSCURRENCY", typeof(string));
            base.DataTable.Columns.Add("AMOUNTTENDERED", typeof(decimal));

            base.DataTable.Columns.Add("SHIFT", typeof(string));
            base.DataTable.Columns.Add("SHIFTDATE", typeof(DateTime));
            
            base.DataTable.Columns.Add("CASHIEROUT", typeof(string));
            base.DataTable.Columns.Add("CASHIERIN", typeof(string));
            base.DataTable.Columns.Add("TENDERTYPE", typeof(string));
            base.DataTable.Columns.Add("REMARKS", typeof(string));
            base.DataTable.Columns.Add("DATAAREAID", typeof(string));
        }


        public CashHandOverHeaderType(CashHandOverHeader cashHandOverHeader,Request req) : base("ext.TSCCASHHANDOVERHEADERTYPE")
        {

            ThrowIf.Null(cashHandOverHeader, "cashHandOverHeader");
            CreateTableSchema();
            DataRow row = CreateDataRow(cashHandOverHeader,req);
            base.DataTable.Rows.Add(row);
        }

      

     
    }
}