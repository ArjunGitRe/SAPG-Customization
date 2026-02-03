using Microsoft.Dynamics.Commerce.Runtime.Data.Types;
using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime;
using System;
using System.Collections.Generic;
using System.Text;
using TSC.CommerceExtensions;

namespace Tsc.Sapg.CommerceRuntime.Model.SqlType.Batch
{
   
    public class TscItemBatchType : TableType
    {
        private static class TableTypeFields
        {
            internal const string TransactionId = "TRANSACTIONID";

            internal const string LineNo = "LINENUM";

            internal const string ItemId = "ITEMID";

            internal const string InventBatchId = "INVENTBATCHID";
        }

        private const string TableTypeName = "EXT.TSCITEMBATCHTYPE";

        public TscItemBatchType(List<SalesLine> salesLines, string transactionId) : base(TableTypeName)
        {
            ThrowIf.Null(salesLines, "salesLines");
            CreateTableSchema();

            foreach (SalesLine salesLine in salesLines)
            {
                DataRow row = CreateDataRow(salesLine, transactionId);
                base.DataTable.Rows.Add(row);
            }
        }

        protected override void CreateTableSchema()
        {
            base.DataTable.Columns.Add(TableTypeFields.TransactionId, typeof(string));
            base.DataTable.Columns.Add(TableTypeFields.LineNo, typeof(decimal));
            base.DataTable.Columns.Add(TableTypeFields.ItemId, typeof(string));
            base.DataTable.Columns.Add(TableTypeFields.InventBatchId, typeof(decimal));
        }

        private DataRow CreateDataRow(SalesLine salesLine, string transactionId)
        {
            DataRow dataRow = base.DataTable.NewRow();

            dataRow[TableTypeFields.TransactionId] = transactionId;
            dataRow[TableTypeFields.LineNo] = salesLine.LineNumber;
            dataRow[TableTypeFields.ItemId] = salesLine.ItemId;
            string batchId = salesLine.GetInventBatch();
            dataRow[TableTypeFields.InventBatchId] = batchId;

            return dataRow;
        }

        

    }
    
}
