import { SetCustomerOnCartOperationRequest, SetCustomerOnCartOperationResponse } from "PosApi/Consume/Cart";
import * as Dialogs from "PosApi/Create/Dialogs";
import ko from "knockout"
import { ClientEntities } from "PosApi/Entities";
import { StoreOperations } from "../../DataService/DataServiceRequests.g";




export default class DisplayLoyaltyPointsDialog extends Dialogs.ExtensionTemplatedDialogBase {

    loyaltyBalancePoint: ko.Observable<string>;
    Description: ko.Observable<string>;
    availableActivePoint: ko.Observable<number>;
    expiringDatePoint: ko.Observable<number>;
    loyaltyGroupName: ko.Observable<string>;
    loyaltyCardTierTierId: ko.ObservableArray<string>;
    validFromDisplayText: ko.Observable<string>;
    validToDisplayText: ko.Observable<string>;
    currentDateAsOf: ko.Observable<Date>;
    currencyAmount: ko.Observable<number>;

    constructor() {
        super();
        this.loyaltyBalancePoint = ko.observable("");
        this.Description = ko.observable("");
        this.availableActivePoint = ko.observable();
        this.expiringDatePoint = ko.observable();
        this.loyaltyGroupName = ko.observable("");
        this.loyaltyCardTierTierId = ko.observableArray([]);
        this.validFromDisplayText = ko.observable("");
        this.validToDisplayText = ko.observable("");
        this.currentDateAsOf = ko.observable(new Date());
        this.currencyAmount = ko.observable();
    }


    onReady(element: HTMLElement): void {
        ko.applyBindings(this, element);
    }

    public open(loyaltyCardId: string, custId:string): any {

        this.getLoyaltyDetils(loyaltyCardId);

        //let promise: Promise<void> = new Promise((resolve: , reject: (reason: any) => void): void => { });
        let dialogOptions: Dialogs.ITemplatedDialogOptions = {
            title: "Loyalty details",
            subTitle: "Total available balance",
            button1: {
                id: "loyalty",
                isPrimary: true,
                label: "Add to sales",
                onClick: (): boolean => {

                    let addloyalty: SetCustomerOnCartOperationRequest<SetCustomerOnCartOperationResponse> = new
                        SetCustomerOnCartOperationRequest<SetCustomerOnCartOperationResponse>("", custId)
                    this.context.runtime.executeAsync(addloyalty).then(() => {
                        this.context.navigator.navigateToPOSView("CartView");
                    })
                    return true;
                }
            },

            onCloseX: (): boolean => {
                return true;
            }
        };
        this.openDialog(dialogOptions);
    }

    onCloseFunction(): boolean {
        return true;
    }

    getLoyaltyDetils(loyaltyCardId: string) {
       
      
                let loyaltyDetails: StoreOperations.GetLoyaltyCardDetailsRequest<StoreOperations.GetLoyaltyCardDetailsResponse> =
                    new StoreOperations.GetLoyaltyCardDetailsRequest<StoreOperations.GetLoyaltyCardDetailsResponse>(loyaltyCardId)
                this.context.runtime.executeAsync(loyaltyDetails)
                    .then((loyaltyResp: ClientEntities.ICancelableDataResult<StoreOperations.GetLoyaltyCardDetailsResponse>) => {
                       
                        let calculateLoyalty: StoreOperations.CalculateLoyaltyAmountRequest<StoreOperations.CalculateLoyaltyAmountResponse> = new
                            StoreOperations.CalculateLoyaltyAmountRequest<StoreOperations.CalculateLoyaltyAmountResponse>(loyaltyCardId, loyaltyResp.data.result.RewardPoints[0].ActivePoints, loyaltyResp.data.result.RewardPoints[0].RewardPointId)
                        this.context.runtime.executeAsync(calculateLoyalty)
                            .then((calculatedvalue: ClientEntities.ICancelableDataResult<StoreOperations.CalculateLoyaltyAmountResponse>) => {


                        const formattedDate = new Date().toLocaleDateString('en-US');

                        this.loyaltyBalancePoint(loyaltyResp.data.result.RewardPoints[0].ActivePoints.toString());
                        //this.Description(loyaltyResp.data.result.LoyaltyGroups[0].Description);

                        const descriptions = loyaltyResp.data.result.LoyaltyGroups[0].Description;
                        if (descriptions) {
                            const descriptionsArray = descriptions.split(',');
                            descriptionsArray.forEach((description) => {
                                this.Description(description);
                            });
                        }

                        this.currencyAmount(calculatedvalue.data.result.RoundedValue)
                        this.availableActivePoint(loyaltyResp.data.result.RewardPoints[0].ActivePoints);
                        this.expiringDatePoint(loyaltyResp.data.result.RewardPoints[0].ExpiredPoints);
                        this.loyaltyGroupName(loyaltyResp.data.result.LoyaltyGroups[0].Name);
                        const loyaltyTiers = loyaltyResp.data.result.LoyaltyGroups[0].LoyaltyTiers;
                        const tierIds = loyaltyTiers.map(tier => tier.TierId);
                        this.loyaltyCardTierTierId(tierIds);

                        const dateStringFrom = loyaltyResp.data.result.LoyaltyGroups[0].LoyaltyCardTiers[0].ValidFrom.toLocaleDateString('en-US');
                        this.validFromDisplayText(dateStringFrom);

                        //this.validFromDisplayText(loyaltyResp.data.result.LoyaltyGroups[0].LoyaltyCardTiers[0].ValidFrom.toLocaleDateString());

                        const dateStringTo = loyaltyResp.data.result.LoyaltyGroups[0].LoyaltyCardTiers[0].ValidTo.toLocaleDateString('en-US');

                       // this.validToDisplayText(new Date(dateStringTo));
                                this.validToDisplayText(dateStringTo);

                        //this.validToDisplayText(loyaltyResp.data.result.LoyaltyGroups[0].LoyaltyCardTiers[0].ValidTo);
                        this.currentDateAsOf(new Date(formattedDate));
                    });
            });
    }

}