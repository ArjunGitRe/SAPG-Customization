using Microsoft.Dynamics.Commerce.Runtime.Messages;
using System;
using System.Collections.Generic;
using System.Text;
using Tsc.Sapg.CommerceRuntime.Model.Zatca;

namespace Tsc.Sapg.CommerceRuntime.Messages.Zatca
{
    public class SaveZatcaLogDataRequest:Request
    { 
        public SaveZatcaLogDataRequest(LogModel zatcaLogModel)
        {
            ZatcaLogModel = zatcaLogModel;
        }
        public LogModel ZatcaLogModel { get; set; }
    }
}
