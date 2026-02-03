using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Models.Receipt
{
    public class ZatcaModel
    {
        public string SellersName { get; set; }
        public string VatRegistrationNumber { get; set; }
        public DateTime TimeStamp { get; set; }
        public decimal InvoiceTotalWithVAT { get; set; }
        public decimal VATTotal { get; set; }
    }
}
