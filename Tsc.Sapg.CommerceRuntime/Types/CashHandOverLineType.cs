using Microsoft.Dynamics.Commerce.Runtime.Data.Types;
using Microsoft.Dynamics.Commerce.Runtime;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System.Numerics;
using TSC.CashHandOver.CRT.DataModel;

namespace TSC.CashHandOver.CRT.Types
{
    public sealed class CashHandOverLineType : TableType
    { 
        private static class TableTypeFields
        {
            internal const string CashHandOverID = "CASHHANDOVERID";

            internal const string Channel = "CHANNEL";

            internal const string LineNum = "LINENUM";

            internal const string AmountTendered = "AMOUNTTENDERED";

            internal const string Denomination = "DENOMINATION";

            internal const string DenominationQty = "DENOMINATIONQTY";

            internal const string Store = "STORE";
            internal const string Dataareaid = "DATAAREAID";


        }

        private DataRow CreateDataRow(CashHandOverLines cashHandOverLine,Request req)
        {
            DataRow dataRow = base.DataTable.NewRow();
            dataRow["CASHHANDOVERID"] = "";
            dataRow["CHANNEL"] = req.RequestContext.GetTerminal().ChannelId;
            dataRow["LINENUM"] = cashHandOverLine.LineNum;
            dataRow["AMOUNTTENDERED"] = cashHandOverLine.AmountTendered;
            dataRow["DENOMINATION"] = cashHandOverLine.Denomination;
            dataRow["DENOMINATIONQTY"] = cashHandOverLine.DenominationQty;
            dataRow["STORE"] = req.RequestContext.GetDeviceConfiguration().StoreNumber;
            dataRow["DATAAREAID"] = req.RequestContext.GetChannelConfiguration().InventLocationDataAreaId;

            return dataRow;
        }
        protected override void CreateTableSchema()
        {
            base.DataTable.Columns.Add("CASHHANDOVERID", typeof(string));
            base.DataTable.Columns.Add("CHANNEL", typeof(int));
            base.DataTable.Columns.Add("LINENUM", typeof(int));
            base.DataTable.Columns.Add("AMOUNTTENDERED", typeof(decimal));
            base.DataTable.Columns.Add("STORE", typeof(string));
            base.DataTable.Columns.Add("DENOMINATION", typeof(decimal));
            base.DataTable.Columns.Add("DENOMINATIONQTY", typeof(int));
            base.DataTable.Columns.Add("DATAAREAID", typeof(string));


        }


        public CashHandOverLineType(List<CashHandOverLines> lines,Request request) : base("ext.TSCCASHHANDOVERLINETYPE")
        {

            ThrowIf.Null(lines, "cashHandOverLine");
            CreateTableSchema();
            foreach (CashHandOverLines line in lines)
            {
                DataRow row = CreateDataRow(line,request);
                base.DataTable.Rows.Add(row);
            }


        }




    }
}


