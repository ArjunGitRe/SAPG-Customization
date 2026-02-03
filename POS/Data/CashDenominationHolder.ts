import * as   CustomEntities  from "../DataService/DataServiceEntities.g";
export default class CashDenominationHolder {
    public static denoData: CustomEntities.Entities.CashHandOverLines[];
    public static paymentData: CustomEntities.Entities.CashHandOverHeader;
    public static cashierIncoming: string;
    public static cashierOutgoing:string;
    public static remarks: string;
    public static cashTotal: number;
    

}
