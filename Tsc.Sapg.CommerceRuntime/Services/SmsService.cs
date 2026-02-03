using Microsoft.Dynamics.Commerce.Runtime;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Tsc.Sapg.CommerceRuntime.Messages.SendSmsMessage;
using Tsc.Sapg.CommerceRuntime.Model;

namespace Tsc.Sapg.CommerceRuntime.Services
{
    public class SMSService : IRequestHandlerAsync
    {
        public IEnumerable<Type> SupportedRequestTypes
        {
            get
            {
                return new[]
                {
                    typeof(SendSmsRequest)
                };
            }
        }

        public Task<Response> Execute(Request request)
        {
            Type reqType = request.GetType();
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }
            else if (request is SendSmsRequest)
            {
                return SendSms(request);
            }
            else
            {
                string message = string.Format("Request '{0}' is not supported.", "");
                //Console.WriteLine(message);
                throw new NotSupportedException(message);
            }
        }

        public static string GetSmsTemplateAsync(LoyaltyDiscountMapping loyatySmsTemplate, string otp)
        {
            string smsTemplate = loyatySmsTemplate.SmsTemplate;
            string message = smsTemplate.Replace("{{OTP}}", otp);
            return message;
        }

        private async Task<Response> SendSms(Request request)
        {
            string content = "";
            bool success = false;
            DateTime currentDateTime = DateTime.Now;
            string formattedDateTime = currentDateTime.ToString("yyyy-MM-dd HH:mm:ss");
            SendSmsRequest req = request as SendSmsRequest;
            if (req.SmsSettings.DataAreaId == "OTP1")
            {
                string url = req.SmsSettings.Url;
                url = url.Replace("{{USERID}}", req.SmsSettings.UserId);
                url=url.Replace("{{PASSWORD}}",req.SmsSettings.Password);
                url = url.Replace("{{DESTINATION}}", req.Mobile);
                url = url.Replace("{{CONTENT}}", req.Content);
                url = url.Replace("{{DATETIME}}", formattedDateTime);
                url = url.Replace("{{LANGUAGE}}", req.SmsSettings.Language);
                url = url.Replace("{{FLASH}}", req.SmsSettings.Flash);
                using (var httpClient = new HttpClient())
                {
                    try
                    {
                        // Send the GET request
                        HttpResponseMessage response = await httpClient.GetAsync(url).ConfigureAwait(false);

                        // Check if the request was successful (status code 200)
                        if (response.IsSuccessStatusCode)
                        {
                            // Read and display the response content
                            content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                            success = true;
                        }
                        else
                        {

                            if (response.Content != null)
                            {
                                content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                            }
                            success = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        success = false;
                        content = ex.Message;
                    }
                }
                return new SendSmsResponse(content, success);

            }
            else
            {
                string url = req.SmsSettings.Url;
                url = url.Replace("{{VERSION}}", req.SmsSettings.Version);
                url = url.Replace("{{KEY}}", req.SmsSettings.Key);
                url = url.Replace("{{ENCRYPT}}", req.SmsSettings.Encrypt);
                url = url.Replace("{{DESTINATION}}", req.Mobile);
                url = url.Replace("{{SEND}}", req.SmsSettings.Send);
                url = url.Replace("{{CONTENT}}", req.Content);
                using (var httpClient = new HttpClient())
                {
                    try
                    {
                        // Send the GET request
                        HttpResponseMessage response = await httpClient.GetAsync(url).ConfigureAwait(false);

                        // Check if the request was successful (status code 200)
                        if (response.IsSuccessStatusCode)
                        {
                            // Read and display the response content
                            content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                            success = true;
                        }
                        else
                        {

                            if (response.Content != null)
                            {
                                content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                            }
                            success = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        success = false;
                        content = ex.Message;
                    }
                }
                return new SendSmsResponse(content, success);

            }
        }
    }
}
