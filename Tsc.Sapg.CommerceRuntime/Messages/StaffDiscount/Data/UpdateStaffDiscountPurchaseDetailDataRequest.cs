using Microsoft.Dynamics.Commerce.Runtime.DataModel;
using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tsc.Sapg.CommerceRuntime.Messages.StaffDiscount.Data
{
    public class UpdateStaffDiscountPurchaseDetailDataRequest : Request
    {
        public UpdateStaffDiscountPurchaseDetailDataRequest(SalesTransaction salesTransaction)
        {
            this.SalesTransaction = salesTransaction;  
        }
        public SalesTransaction SalesTransaction { get; set; }
    }
}
