using Microsoft.Dynamics.Commerce.Runtime.Hosting.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using FastReport;
using FastReport.Export.PdfSimple;
using FastReport.Web;
using System.Threading.Tasks;
using System.IO;
using System.Reflection;

using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime;
using Tsc.Sapg.CommerceRuntime.Model;
using Tsc.Sapg.CommerceRuntime.Messages.Item;
using System.Linq;
using TSC.CommerceExtensions;
using Microsoft.Dynamics.Commerce.Runtime.DataServices.Messages;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using Microsoft.Dynamics.Retail.PaymentSDK.Portable;
using static Tsc.Sapg.CommerceRuntime.Model.ReportModel;
using Request = Microsoft.Dynamics.Commerce.Runtime.Messages.Request;
using Tsc.Sapg.CommerceRuntime.Model.KSAReport;

namespace TSC.Sapg.HardwareStation
{
    [RoutePrefix("PrintReport")]
    public class ReportPrinterController : IController
    {
        private static string[] units = { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
        private static string[] tens = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

        [HttpPost]
        public async Task<string> SavePdf(IEndpointContext context, SalesReportPrintRequest data)
        {

            string taxNum = data.TaxNumber;
            string base64file = "";
            string fileSavePath = GetFilePath();
            try
            {
                if (!Directory.Exists(fileSavePath))
                {
                    Directory.CreateDirectory(fileSavePath);
                }
                string filePath = Path.Combine(fileSavePath, $"{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.pdf");
                if (!File.Exists(filePath))
                {
                    string templateDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                    string templatePath = Directory.GetParent(templateDirectory).FullName;
                    templatePath += "\\POS\\Report\\TaxInvoiceReport.frx";

                    ReportModel printReportModel = await CreateReportModelAsync(data.SalesOrder, taxNum, data).ConfigureAwait(false); ;

                    using (Report report = new Report())
                    {
                        using (PDFSimpleExport export = new PDFSimpleExport())
                        {
                            report.Load(templatePath);
                            report.RegisterData(new List<ReportModel>() { printReportModel }, "ReportModel");
                            report.Prepare();

                            report.Export(export, filePath);

                            byte[] bytes = File.ReadAllBytes(filePath);
                            base64file = Convert.ToBase64String(bytes);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return await Task.FromResult(base64file).ConfigureAwait(false);
        }
        [HttpPost]
        public async Task<string> SaveKSAReport(IEndpointContext context, KSAReportPrintModel data)
        {

            string taxNum = data.TaxNumber;
            string base64file = "";
            string fileSavePath = GetFilePath();
            try
            {
                if (!Directory.Exists(fileSavePath))
                {
                    Directory.CreateDirectory(fileSavePath);
                }
                string filePath = Path.Combine(fileSavePath, $"{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.pdf");
                if (!File.Exists(filePath))
                {
                    string templateDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                    string templatePath = Directory.GetParent(templateDirectory).FullName;
                    templatePath += "\\POS\\KSAReport\\KSAReport.frx";

                    KSAReportModel printReportModel = await KSACreateReportModelAsync(data.SalesOrder, taxNum, data).ConfigureAwait(false); ;

                    using (Report report = new Report())
                    {
                        using (PDFSimpleExport export = new PDFSimpleExport())
                        {
                            report.Load(templatePath);
                            report.RegisterData(new List<KSAReportModel>() { printReportModel }, "KSAReportModel");
                            report.Prepare();

                            report.Export(export, filePath);

                            byte[] bytes = File.ReadAllBytes(filePath);
                            base64file = Convert.ToBase64String(bytes);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return await Task.FromResult(base64file).ConfigureAwait(false);
        }

        private async Task<ReportModel> CreateReportModelAsync(SalesOrder salesOrder, string taxNumber, SalesReportPrintRequest productDescription)
        {
            try
            {
                string productName = "";
                SalesOrder order = salesOrder;
                string totalInwords = ConvertAmount(salesOrder.TotalAmount);
                string totalVatInwords = ConvertAmount(salesOrder.TaxAmount);
                List<ReportModel.SalesOrders> salesOrderList = new List<ReportModel.SalesOrders>();
                foreach (SalesLine salesLine in order.ActiveSalesLines)
                {
                    if (productDescription.ProductNameList != null && productDescription.ProductNameList.Length > 0)
                    {
                        productName = productDescription.ProductNameList?.Where(p => p.ProductId == salesLine.ProductId)
                            .FirstOrDefault()?.Name;
                    }

                    var item = new ReportModel.SalesOrders
                    {
                        ItemCode = salesLine.ItemId,
                        Description = productName,
                        Unit = salesLine.UnitOfMeasureSymbol,
                        Price = salesLine.Price,
                        Qty = salesLine.Quantity,
                        TaxableValue = salesLine.Price,
                        DiscountPercentage = salesOrder.TotalManualDiscountPercentage,
                        DiscountAmount = salesLine.DiscountAmount,
                        NetTaxableValue = salesLine.Price,
                        VAT = salesLine.TaxAmount,
                        VATPercentage = salesLine.TaxRatePercent,
                        NetAmountInclVAT = salesLine.TotalAmount
                    };


                    salesOrderList.Add(item);
                }
                IEnumerable<CommerceProperty> invDate = productDescription.SalesOrder.ExtensionProperties.Where(ext => ext.Key == "TSCTRANSDATEEXTENSION");
                return new ReportModel
                {
                    ReceiptNumber = salesOrder.ReceiptId,
                    CustomerName = salesOrder.CustomerName,
                    TRN = taxNumber,
                    //InvoiceDate = salesOrder.TransactionDate.DateTime,
                    InvoiceDateStr= invDate.First().Value.StringValue,
                    DeliveryName = salesOrder.CustomerName,
                    Country = productDescription.CountryName,
                    SalesID = salesOrder.SalesId,
                    TotalPrice = salesOrder.NetAmountWithoutTax,
                    TotalDiscAmt = salesOrder.DiscountAmount,
                    TotalAmount = salesOrder.TotalAmount,
                    TotalAmountInWords = totalInwords,
                    VatPerInWords = totalVatInwords,
                    VatPer = salesOrder.TaxAmount,
                    SalesOrderList = salesOrderList,
                    CustomerTrnNumber = productDescription.CustomerTrn,
                    CustAccNumber = salesOrder.CustomerId,
                    CustomerAddress = productDescription.CustomerAddress,
                    StoreTradeLiscence=productDescription.StoreTradeLiscence,
                    UnitAddress = productDescription.UnitAddress

                };
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }



        public static string ConvertAmount(decimal amount)
        {
            try
            {
                long amountInt = (long)amount;
                long amountDec = (long)Math.Round((amount - (decimal)amountInt) * 100);

                if (amountDec == 0)
                {
                    return ConvertInt(amountInt) + " Only.";
                }
                else
                {
                    return ConvertInt(amountInt) + " Point " + ConvertDecimalToWords(amountDec) + " Only.";
                }
            }
            catch (Exception e)
            {
                // TODO: handle exception  
            }
            return "";
        }

        public static string ConvertDecimalToWords(long number)
        {
            string decimalWords = "";
            string decimalPart = number.ToString("D2");

            for (int i = 0; i < decimalPart.Length; i++)
            {
                int digit = int.Parse(decimalPart[i].ToString());
                decimalWords += units[digit] + " ";
            }

            return decimalWords.Trim();
        }

        public static string ConvertInt(long i)
        {
            if (i < 20)
            {
                return units[i];
            }
            if (i < 100)
            {
                return tens[i / 10] + ((i % 10 > 0) ? " " + ConvertInt(i % 10) : "");
            }
            if (i < 1000)
            {
                return units[i / 100] + " Hundred" + ((i % 100 > 0) ? " And " + ConvertInt(i % 100) : "");
            }
            if (i < 100000)
            {
                return ConvertInt(i / 1000) + " Thousand " + ((i % 1000 > 0) ? " " + ConvertInt(i % 1000) : "");
            }
            if (i < 10000000)
            {
                return ConvertInt(i / 100000) + " Lakh " + ((i % 100000 > 0) ? " " + ConvertInt(i % 100000) : "");
            }
            if (i < 1000000000)
            {
                return ConvertInt(i / 10000000) + " Crore " + ((i % 10000000 > 0) ? " " + ConvertInt(i % 10000000) : "");
            }
            return ConvertInt(i / 1000000000) + " Arab " + ((i % 1000000000 > 0) ? " " + ConvertInt(i % 1000000000) : "");
        }







        private async Task<KSAReportModel> KSACreateReportModelAsync(SalesOrder salesOrder, string taxNumber, KSAReportPrintModel ksaproductDescription)
        {
            string productName = "";
            string productArabicName = "";
            try
            {
                SalesOrder order = salesOrder;
                string totalInwords = ConvertAmount(salesOrder.TotalAmount);
                List<KSAReportModel.KSASalesOrders> salesOrderList = new List<KSAReportModel.KSASalesOrders>();
                foreach (SalesLine salesLine in order.ActiveSalesLines)
                {
                     productName = ksaproductDescription.ProductNameList
                           .Where(p => p.ProductId == salesLine.ProductId)
                            .FirstOrDefault()?.Name;


                     productArabicName = ksaproductDescription.ItemNamesArabic
                        .Where(p => p.ProductId == salesLine.ProductId)
                         .FirstOrDefault()?.Name;
                    

                    var item = new KSAReportModel.KSASalesOrders
                    {
                        ItemId = salesLine.ItemId,
                        Description = productName,
                        ItemNameArabic = productArabicName,
                        Unit = salesLine.UnitOfMeasureSymbol,
                        Quantity = salesLine.Quantity,
                        PriceSar = salesLine.GrossAmount / salesLine.Quantity,
                        Value = salesLine.GrossAmount,
                        Discount = salesLine.DiscountAmount,
                        Vat = salesLine.TaxAmount,
                        VatPercent = salesLine.TaxRatePercent,
                        Total = salesLine.GrossAmount - salesLine.DiscountAmount
                    };

                    salesOrderList.Add(item);
                }
                decimal totalVatAmount = salesOrderList.Sum(item => item.Vat);

                decimal subTotal = salesOrderList.Sum(item => item.Total);
                decimal grossValue = salesOrderList.Sum(item => item.Value);
                IEnumerable<CommerceProperty> invDate = ksaproductDescription.SalesOrder.ExtensionProperties.Where(ext => ext.Key == "TSCTRANSDATEEXTENSION");
                return new KSAReportModel
                {
                    //InvoiceDate = salesOrder.TransactionDate.DateTime,
                    InvoiceDateStr = invDate.First().Value.StringValue,
                    InvoiceNumber = salesOrder.ReceiptId,
                    Reference = "",
                    CustomerName = salesOrder.CustomerName,
                    CustomerTRN = ksaproductDescription.CustomerTrn,
                    VatIssuedBy = "Saudi Arabia",
                    CustAccNumber = salesOrder.CustomerId,
                    CustomerAddress = ksaproductDescription.CustomerAddress,
                    GrossValue = grossValue,
                    LineDiscount = salesOrder.LineDiscount,
                    InvoiceDiscountPer = salesOrder.DiscountAmount,
                    InvoiceDiscount = salesOrder.DiscountAmount,
                    VATTotal = totalVatAmount,
                    SubTotal = subTotal,
                    GrandTotal = grossValue - salesOrder.DiscountAmount + totalVatAmount,
                    SalesOrderId = salesOrder.SalesId,
                    AmountInWords = totalInwords,
                    SalesOrderList = salesOrderList,
                    TrnNumber = ksaproductDescription.TaxNumber,
                    AddressArabicOne = ksaproductDescription.AddressArabicOne,
                    AddressArabicTwo = ksaproductDescription.AddressArabicTwo,
                    AddressArabicThree = ksaproductDescription.AddressArabicThree,
                    AddressEnglishOne = ksaproductDescription.AddressEnglishOne,
                    AddressEnglishTwo = ksaproductDescription.AddressEnglishTwo,
                    AddressEnglishThree = ksaproductDescription.AddressEnglishThree,
                    ZatcaText = ksaproductDescription.ZatcaText,


                };
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }

        public static string GetFilePath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));
        }
    }
}
