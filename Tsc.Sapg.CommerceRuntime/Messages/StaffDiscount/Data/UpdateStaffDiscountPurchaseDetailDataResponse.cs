using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.StaffDiscount.Data
{
    public class UpdateStaffDiscountPurchaseDetailDataResponse: Response
    {
        public UpdateStaffDiscountPurchaseDetailDataResponse(string insertMessage)
        {
            this.InsertMessage = insertMessage; 
        }
        public string InsertMessage { get; set; }
    }
}
