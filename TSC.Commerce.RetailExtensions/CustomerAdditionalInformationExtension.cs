using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model;

namespace TSC.CommerceExtensions
{
    public static class CustomerAdditionalInformationExtension
    {
        public static CustomerAdditionalInfomation GetAdditionalInformation(this Customer customer)
        {
            CustomerAdditionalInfomation additionalInfo = new CustomerAdditionalInfomation();
           
            additionalInfo.AccountNumber = customer.AccountNumber;
            additionalInfo.City = customer.GetExtendedCity();
            additionalInfo.DateOfBirth = customer.GetExtendedDateOfBirth();
            additionalInfo.Gender = (int)customer.GetExtendedGender();
            additionalInfo.InternationalLoyaltyPromotion = customer.GetExtendedIntLoyaltyPromotionUsed();
            additionalInfo.LoyaltyPromotion = customer.GetExtendedLoyaltyPromotionUsed();
            additionalInfo.PromotionSms = customer.GetExtendedLoyaltyPromotionUsed();
            additionalInfo.MarketingChannel = customer.GetExtendedMarketingChannel();
            additionalInfo.Nationality = customer.GetExtendedNationality();
            additionalInfo.TrnNumber = customer.GetExtendedTrnNumber();
            additionalInfo.PhonePrefix= customer.GetExtendedPhoneNumberPrefix();
            return additionalInfo;
        }

        /// <summary>
        /// Gets the customized gender information from the customer object
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        public static Gender GetExtendedGender(this Customer customer)
        {
            int gender = 0;
            object genderObj = customer.GetProperty("TSCGENDER");
            if (genderObj != null)
            {
                gender =  int.Parse(genderObj.ToString());
            }
            return (Gender)gender;
        }

        /// <summary>
        /// Gets the customized city information from the customer object
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        public static string GetExtendedCity(this Customer customer)
        {
            string city = "";
            object cityObj = customer.GetProperty("TSCCITY");
            if (cityObj != null)
            {
                city = cityObj.ToString();
            }
            return city;
        }

        /// <summary>
        /// Gets the customized dob information from the customer object
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        public static DateTime GetExtendedDateOfBirth(this Customer customer)
        {
            DateTime dateOfBirth = DateTime.ParseExact("01/01/1900", "dd/MM/yyyy", CultureInfo.InvariantCulture);
            object dobObj = customer.GetProperty("TSCDATEOFBIRTH");
            if (dobObj != null)
            {
                dateOfBirth = DateTime.ParseExact(dobObj.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            return dateOfBirth;
        }

        /// <summary>
        /// Gets the customized International loyalty promotion used value information from the customer object
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        public static int GetExtendedIntLoyaltyPromotionUsed(this Customer customer)
        {
            int intPromotion = 0;
            object intPromotionObj = customer.GetProperty("TSCLOYALTYPROMOMOB");
            if (intPromotionObj != null)
            {
                intPromotion = int.Parse(intPromotionObj.ToString());
            }
            return intPromotion;
        }

        /// <summary>
        /// Gets the customized loyalty promotion used value information from the customer object
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        public static int GetExtendedLoyaltyPromotionUsed(this Customer customer)
        {
            int promotion = 0;
            object promotionObj = customer.GetProperty("TSCLOYALTYPROMO");
            if (promotionObj != null)
            {
                promotion = int.Parse(promotionObj.ToString());
            }
            return promotion;
        }

        /// <summary>
        /// Gets the customized loyalty Sms Send value information from the customer object
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        public static int GetExtendedLoyaltySmsSend(this Customer customer)
        {
            int smsSend = 0;
            object smsSendObj = customer.GetProperty("TSCPROMOSMS");
            if (smsSendObj != null)
            {
                smsSend = int.Parse(smsSendObj.ToString());
            }
            return smsSend;
        }

        /// <summary>
        /// Gets the customized marketing channel information from the customer object
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        public static string GetExtendedMarketingChannel(this Customer customer)
        {
            string marketing = "";
            object marketingObj = customer.GetProperty("TSCMARKETING");
            if (marketingObj != null)
            {
                marketing = marketingObj.ToString();
            }
            return marketing;
        }

        /// <summary>
        /// Gets the customized nationality information from the customer object
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        public static string GetExtendedNationality(this Customer customer)
        {
            string nationality = "";
            object nationalityObj = customer.GetProperty("TSCNATIONALITY");
            if (nationalityObj != null)
            {
                nationality = nationalityObj.ToString();
            }
            return nationality;
        }

        /// <summary>
        /// Gets the customized trn number information from the customer object
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        public static string GetExtendedTrnNumber(this Customer customer)
        {
            string trnNumber = "";
            object trnNumberObj = customer.GetProperty("TSCTRNNUMBER");
            if (trnNumberObj != null)
            {
                trnNumber = trnNumberObj.ToString();
            }
            return trnNumber;
        }
        public static string GetExtendedPhoneNumberPrefix(this Customer customer)
        {

            string Phone = "";
            object prefixObj = customer.GetProperty("TSCCODEPREFIX");
            
            if (prefixObj != null)
            {
                Phone = prefixObj.ToString();
            }
            return Phone;
        }
    }
}
