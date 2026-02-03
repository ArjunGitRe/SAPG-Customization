using System;
using FastReport;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Model;
using Tsc.Sapg.CommerceRuntime.Model.KSAReport;

namespace ReportGenerator
{
    public class Program
    {
        private static List<ReportModel> businessObjects;
        private static List<KSAReportModel> businessObjectsKSA;
        static void Main(string[] args)
        {
            using (Report report = new Report())
            {

                businessObjects = new List<ReportModel>();
                report.Load(@"K:\Repos\Tsc.Sapg.Customization\POS\Report\TaxInvoiceReport.frx");
                report.Dictionary.RegisterBusinessObject(new List<ReportModel>(), "ReportModel", 3, true);
                report.RegisterData(businessObjects, "ReportModel");
                 report.Save(@"K:\Repos\Tsc.Sapg.Customization\POS\Report\TaxInvoiceReport.frx");

                //report.Dictionary.RegisterData(businessObjects, "ReportModel", true);










                businessObjectsKSA = new List<KSAReportModel>();
                report.Load(@"K:\Repos\Tsc.Sapg.Customization\POS\KSAReport\KSAReport.frx");
                report.Dictionary.RegisterBusinessObject(new List<KSAReportModel>(), "KSAReportModel", 3, true);
                report.RegisterData(businessObjectsKSA, "KSAReportModel");
                report.Save(@"K:\Repos\Tsc.Sapg.Customization\POS\KSAReport\KSAReport.frx");
            }
        }
    }
}

