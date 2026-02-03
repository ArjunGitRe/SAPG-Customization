using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace TSC.Sapg.HardwareStation
{
    public class SalesReportPrintRequest
    {
        public SalesOrder SalesOrder { get; set; }
        public string TaxNumber { get; set; }
        public ItemName[] ProductNameList { get; set; }
        public string CountryName { get; set; }
        public string CustomerTrn { get; set; }
    
        public string CustomerAddress { get; set; }
        public string StoreTradeLiscence { get; set; }
        public string UnitAddress { get; set; }
    }
}
