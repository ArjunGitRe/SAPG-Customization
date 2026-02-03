using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Services.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace TSC.CashHandOver.CRT.Messages.CashHandOver
{
    public class GetRecepitPrintDetailsResponse : Response
    {
        public GetRecepitPrintDetailsResponse(string headerstr, string linestr, string footerstr, string printerName, string printerType, string terminal, string hardwareProfileId)
        {
            HeaderDetails = headerstr;
            LinesDetails = linestr;
            FooterDetails = footerstr;
            PrinterName = printerName;
            PrinterType = printerType;
            Terminal = terminal;
            HardwareProfileId = hardwareProfileId;


        }
        public string HeaderDetails { get; set; }
        public string LinesDetails { get; set; }
        public string FooterDetails { get; set; }
        public string PrinterName { get; set; }
        public string PrinterType { get; set; }
        public string Terminal { get; set; }
        public string HardwareProfileId { get; set; }

        //public GetRecepitPrintDetailsResponse(CashHandOverHeader headerdeatils, IEnumerable<CashHandOverLines> lineDetails)
        //{
        //    this.HeaderDetails = headerdeatils;
        //    this.LineDetails = lineDetails;
        //}
        //public IEnumerable<CashHandOverLines> LineDetails { get; set; }
        //public CashHandOverHeader HeaderDetails { get; set; }

    }
}
