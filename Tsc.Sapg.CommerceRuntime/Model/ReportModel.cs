using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Tsc.Sapg.CommerceRuntime.Model
{
    [DataContract]
    public class ReportModel
    {

        [DataMember]
        public string ReceiptNumber { get; set; }

        [DataMember]
        public string CustomerName { get; set; }
        [DataMember]
        public string InvoiceDateStr { get; set; }
        [DataMember]
        public string TRN { get; set; }

        [DataMember]
        public DateTime InvoiceDate { get; set; }

        [DataMember]
        public string DeliveryName { get; set; }

        [DataMember]
        public string Country { get; set; }

        [DataMember]
        public string SalesID { get; set; }

        [DataMember]
        public decimal TotalPrice { get; set; }

        [DataMember]
        public decimal TotalDiscAmt { get; set; }

        [DataMember]
        public string TotalAmountInWords { get; set; }
        [DataMember]
        public decimal TotalAmount { get; set; }

        [DataMember]
        public decimal VatPer { get; set; }
        [DataMember]
        public string VatPerInWords { get; set; }

        [DataMember]
        public List<SalesOrders> SalesOrderList { get; set; }

        [DataMember]
        public string CustReference { get; set; }

        [DataMember]
        public string CustRequisition { get; set; }

        [DataMember]
        public string PaymentTerms { get; set; }

        [DataMember]
        public string Remarks { get; set; }

        [DataMember]
        public DateTime DueDate { get; set; }

        [DataMember]
        public DateTime DeliveryDate { get; set; }

        [DataMember]
        public string ShipmentTerms { get; set; }

        [DataMember]
        public decimal ExchangeRate { get; set; }
        [DataMember]
        public string  CustomerTrnNumber { get; set; }
        [DataMember]
        public string CustAccNumber { get; set; }
        [DataMember]
        public string CustomerAddress { get; set; }
        [DataMember]
        public string StoreTradeLiscence { get; set; }
        [DataMember]
        public string UnitAddress { get; set; }

        public class SalesOrders
        {
            [DataMember]
            public string ItemCode { get; set; }

            [DataMember]
            public string Description { get; set; }
            [DataMember]
            public string Unit { get; set; }

            [DataMember]
            public decimal Price { get; set; }

            [DataMember]
            public decimal Qty { get; set; }

            [DataMember]
            public decimal TaxableValue { get; set; }

            [DataMember] 
            public decimal DiscountPercentage { get; set; }

            [DataMember]
            public decimal DiscountAmount { get; set; }

            [DataMember]
            public decimal NetTaxableValue { get; set; }

            [DataMember]
            public decimal VAT { get; set; }

            [DataMember]
            public decimal VATPercentage { get; set; }

            [DataMember]
            public decimal NetAmountInclVAT { get; set; }
        }
    }
}
