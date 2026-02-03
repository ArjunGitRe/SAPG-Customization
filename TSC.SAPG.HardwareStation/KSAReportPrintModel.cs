using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace TSC.Sapg.HardwareStation
{
    public class KSAReportPrintModel
    {
        public SalesOrder SalesOrder { get; set; }
        public string TaxNumber { get; set; }
        public ItemName[] ProductNameList { get; set; }
        public ItemNamesArabic[] ItemNamesArabic { get; set; }
        public string CountryName { get; set; }
        public string CustomerTrn { get; set; }
        public string AddressArabicOne { get; set; }

        public string AddressArabicTwo { get; set; }

        public string AddressArabicThree { get; set; }

        public string AddressEnglishOne { get; set; }

        public string AddressEnglishTwo { get; set; }

        public string AddressEnglishThree { get; set; }
        public string ZatcaText { get; set; }
        public string CustomerAddress { get; set; }

    }
}
