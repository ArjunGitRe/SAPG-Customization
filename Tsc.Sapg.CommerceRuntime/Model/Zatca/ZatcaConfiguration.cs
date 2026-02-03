using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Model.Zatca
{
    public class ZatcaConfiguration
    {
        public string BusinessProcessType { get; set; }
        public string CustomerType { get; set; }
        public string CountryCodeType { get; set; }
        public string TaxScheme { get; set; }
        public string TaxCategory { get; set; }
        public string InvoiceTypeCode { get; set; }
        public string InvoiceTypeName { get; set; }
        public string ReturnInvoiceTypeCode { get; set; }
        public string SellerName { get; set; }

    }
}
