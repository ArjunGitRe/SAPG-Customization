using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model.Zatca
{
    public class ZatcaInvoice
    {
        public string BusinessProcessType { get; set; } = "reporting:1.0";
        public string customerType { get; set; }
        public string InvoiceId { get; set; }
        public string UniqueInvoiceIdentifier { get; set; }
        public string InvoiceIssueDate { get; set; }
        public string InvoiceIssueTime { get; set; }
        public string InvoiceTypeCode { get; set; }
        public string InvoiceTypeName { get; set; }
        public string InvoiceNote { get; set; }
        public string CurrencyCode { get; set; }
        public string TaxCurrencyCode { get; set; }
        public string BillingReferenceId { get; set; }
        //credit ,Debit note

        public string InvoiceCounterValue { get; set; }
        public string PreviousInvoiceHash { get; set; }

        public string QRCode { get; set; }

        public PartyDetails Seller { get; set; }

        public PartyDetails Buyer { get; set; }

        public decimal DiscountAmount { get; set; }
        public decimal ChargesAmount { get; set; }
        public decimal PrepaidAmount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal GrossAmount { get; set; }
        public decimal TaxAmount { get; set; }
        //Discount 
        //Charges
        public string TaxCategoryId { get; set; }
        // public decimal TaxCategoryRate { get; set; }
        public decimal TaxPercent { get; set; }
        public string TaxSchemeID { get; set; }

        public List<InvoiceLine> InvoiceLines { get; set; }
    }
    public class PartyDetails
    {
        public string CRN { get; set; }
        public string SchemeId { get; set; }

        public string Street { get; set; }
        public string BuildingNumber { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string District { get; set; }
        public string CountryCode { get; set; }
        public string VATNumber { get; set; }
        public string Name { get; set; }

    }

    public class InvoiceLine
    {
        public string ID { get; set; }
        public decimal Qty { get; set; }
        public string Unit { get; set; }
        public decimal NetAmount { get; set; }
        //Discout
        public decimal DiscountAmount { get; set; }
        //Charges

        public decimal ItemPrice { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal LineAmount { get; set; }
        public string ItemName { get; set; }
        public decimal ItemNetPrice { get; set; } //ItemPrice -DiscountAmount

        public string TaxCategoryId { get; set; }
        public decimal TaxCategoryRate { get; set; }

    }

    public enum CustomerType
    {
        B2C = 1,
        B2B = 2
    }
}
