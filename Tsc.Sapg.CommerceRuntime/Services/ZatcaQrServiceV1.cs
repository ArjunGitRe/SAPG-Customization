using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Models.Receipt;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class ZatcaQrServiceV1
    {
        public static string GetERecipetDataQREncoded(ZatcaModel data)
        {
            string qrText = string.Empty;
            try
            {

                using (var msTlv = new MemoryStream())
                {
                    string timeStamp = data.TimeStamp.ToUniversalTime().ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'Z'");
                    string invoiceTotal = data.InvoiceTotalWithVAT.ToString("0.00");
                    string vatTotal = data.VATTotal.ToString("0.00");

                    WriteTlv(msTlv, 1, System.Text.Encoding.UTF8.GetBytes(data.SellersName));
                    WriteTlv(msTlv, 2, System.Text.Encoding.UTF8.GetBytes(data.VatRegistrationNumber));
                    WriteTlv(msTlv, 3, System.Text.Encoding.UTF8.GetBytes(timeStamp));
                    WriteTlv(msTlv, 4, System.Text.Encoding.UTF8.GetBytes(invoiceTotal));
                    WriteTlv(msTlv, 5, System.Text.Encoding.UTF8.GetBytes(vatTotal));



                    msTlv.Position = 0;
                    var buffer = new byte[msTlv.Length];
                    msTlv.Read(buffer, 0, buffer.Length);
                    qrText = Convert.ToBase64String(buffer);
                    //qrText = "AQxCb2JzIFJlY29yZHMCDzMxMDEyMjM5MzUwMDAwMwMUMjAyMi0wNC0yNVQxNTozMDowMFoEBzEwMDAuMDAFBjE1MC4wMA==";
                }
            }
            catch (Exception ex)
            {



            }
            return qrText;
        }

        private static string StringToHex(string normString)

        {

            byte[] ba = Encoding.Default.GetBytes(normString);

            var hexString = BitConverter.ToString(ba);

            return hexString.Replace("-", "");

        }

        private static void WriteTlv(Stream stream, uint tag, byte[] value)

        {

            WriteTag(stream, tag);



            int length = value?.Length ?? 0;

            WriteLength(stream, length);



            if (value == null)
            {
                return;
            }

            stream.Write(value, 0, length);

        }

        private static void WriteTag(Stream stream, uint tag)

        {

            var firstByte = true;

            for (int i = 3; i >= 0; i--) // shift out the bytes

            {

                byte thisByte = (byte)(tag >> (8 * i));



                if (thisByte == 0 && firstByte && i > 0)
                {
                    continue; // don't write leading 00 bytes unless it's the only/last byte
                }

                if (firstByte)

                {

                    if (i == 0) // last byte to write

                    {

                        if ((thisByte & 0x1f) == 0x1f)
                        {
                            Console.WriteLine("Invalid tag value: first octet indicates subsequent octets, but no subsequent octets found");
                        }
                    }

                    else

                    {

                        // more bytes to write

                        if ((thisByte & 0x1f) != 0x1f)
                        {
                            Console.WriteLine("Invalid tag value: first octet indicates no subsequent octets, but subsequent octets found");
                        }
                    }

                }

                else

                {

                    if (i == 0) // last byte to write

                    {

                        if ((thisByte & 0x80) == 0x80)
                        {
                            Console.WriteLine("Invalid tag value: last octet indicates subsequent octets");
                        }
                    }

                    else

                    {

                        if ((thisByte & 0x80) != 0x80)
                        {
                            Console.WriteLine("Invalid tag value: non-last octet indicates no subsequent octets");
                        }
                    }

                }



                stream.WriteByte(thisByte);

                firstByte = false;

            }

        }

        private static void WriteLength(Stream stream, int? length)

        {

            if (length == null)

            {

                stream.WriteByte(0x80); // indefinite form

                return;

            }



            if (length < 0 || length > 0xffffffff)
            {
                Console.WriteLine(string.Format("Invalid length value: {0}", length));
            }

            if (length <= 0x7f) // use short form if possible

            {

                stream.WriteByte(checked((byte)length));

                return;

            }



            byte lengthBytes = new byte();



            // use minimum number of octets

            if (length <= 0xff)
            {
                lengthBytes = 1;
            }
            else if (length <= 0xffff)
            {
                lengthBytes = 2;
            }
            else if (length <= 0xffffff)
            {
                lengthBytes = 3;
            }
            else if (length <= 0xffffffff)
            {
                lengthBytes = 4;
            }
            else
            {
                Console.WriteLine(string.Format("Length value too big: {0}", length));
            }

            stream.WriteByte((byte)(lengthBytes | 0x80));



            // shift out the bytes

            for (var i = lengthBytes - 1; i >= 0; i--)

            {

                var data = (byte)(length >> (8 * i));

                stream.WriteByte(data);

            }

        }

    }
}
