using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using static Tsc.Sapg.CommerceRuntime.Model.ReportModel;

namespace Tsc.Sapg.CommerceRuntime.Model.KSAReport
{
    [DataContract]
    public class KSAReportModel
    {
        
        [DataMember]
        public DateTime InvoiceDate { get; set; }
        [DataMember]
        public string TrnNumber { get; set; }
        [DataMember]
        public string InvoiceDateStr { get; set; }

        [DataMember]
        public string InvoiceNumber { get; set; }
        [DataMember]
        public string Reference { get; set; }
        [DataMember]
        public string CustomerTRN { get; set; }
        [DataMember]
        public string VatIssuedBy { get; set; }
        [DataMember]
        public string CustAccNumber { get; set; }
        [DataMember]
        public string CustomerName { get; set; }
        [DataMember]
        public string CustomerAddress { get; set; }
        [DataMember]
        public List<KSASalesOrders> SalesOrderList { get; set; }
        [DataMember]
        public decimal GrossValue { get; set; }
        [DataMember]
        public decimal LineDiscount { get; set; }
        [DataMember]
        public decimal InvoiceDiscountPer { get; set; }
        [DataMember]
        public decimal InvoiceDiscount { get; set; }
        [DataMember]
        public decimal VATTotal { get; set; }
        [DataMember]
        public decimal GrandTotal { get; set; }
        [DataMember]
        public string AmountInWords { get; set; }
        [DataMember]
        public string SalesOrderId { get; set; }

        [DataMember]
        public string AddressArabicOne { get; set; }
        [DataMember]
        public string AddressArabicTwo { get; set; }
        [DataMember]
        public string AddressArabicThree { get; set; }

        [DataMember]
        public string AddressEnglishOne { get; set; }
        [DataMember]
        public string AddressEnglishTwo { get; set; }
        [DataMember]
        public string AddressEnglishThree { get; set; }

        [DataMember]
        public string ZatcaText { get; set; }
        [DataMember]
        public decimal SubTotal { get; set; }
       
        public class KSASalesOrders
        {
            [DataMember]
            public string ItemId { get; set; }
            [DataMember]
            public string Description { get; set; }
            [DataMember]
            public string Unit { get; set; }
            [DataMember]
            public string ItemNameArabic { get; set; }
            [DataMember]
            public decimal Quantity { get; set; }
            [DataMember]
            public decimal PriceSar { get; set; }
            [DataMember]
            public decimal Value { get; set; }
            [DataMember]
            public decimal Discount { get; set; }
            [DataMember]
            public decimal VatPercent { get; set; }
            [DataMember]
            public decimal Vat { get; set; }
            [DataMember]
            public decimal Total { get; set; }
        }
    }
}
