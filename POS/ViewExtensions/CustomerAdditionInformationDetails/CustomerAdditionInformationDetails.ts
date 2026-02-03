import {
    CustomerDetailsCustomControlBase,
    ICustomerDetailsCustomControlState,
    ICustomerDetailsCustomControlContext
} from "PosApi/Extend/Views/CustomerDetailsView";
import * as Controls from "PosApi/Consume/Controls";
import ko from "knockout"
import { ObjectExtensions } from "PosApi/TypeExtensions";
import { ClientEntities, ProxyEntities } from "PosApi/Entities";
import { Entities, StoreOperations } from "../../DataService/DataServiceRequests.g";


export default class CustomerAdditionInformationDetails extends CustomerDetailsCustomControlBase {


    public readonly title: ko.Observable<string>;
    public toggleSwitch: Controls.IToggle;
    private static readonly TEMPLATE_ID: string = "Microsot_Pos_Extensibility_CustomerDetailsPanel";
    private _state: ICustomerDetailsCustomControlState;

    public htmlElement: HTMLElement;

    public gender: ko.Observable<string>;
    public dob: ko.Observable<string>;
    public nationality: ko.Observable<string>;
    public city: ko.Observable<string>;
    public info: ko.Observable<string>;
    public sms: ko.Observable<number>;
    public loyaltyPromotion: ko.Observable<number>;
    public internationalPromotion: ko.Observable<number>;
    public trnNumber: ko.Observable<string>;
    public customerIsPerson: ko.Observable<boolean>;
    public internationalPromotionValue: ko.Observable<boolean>;
    public promotionUsed: ko.Observable<boolean>;
    public loyaltySmsSend: ko.Observable<boolean>;

    constructor(id: string, context: ICustomerDetailsCustomControlContext) {
        super(id, context);
        this.gender = ko.observable("");
        this.dob = ko.observable("");
        this.nationality = ko.observable("");
        this.city = ko.observable("");
        this.info = ko.observable("");
        this.sms = ko.observable();
        this.loyaltyPromotion = ko.observable();
        this.internationalPromotion = ko.observable();
        this.trnNumber = ko.observable("");
        this.title = ko.observable("");
        this.customerIsPerson = ko.observable(false);
        this.internationalPromotionValue = ko.observable(false);
        this.promotionUsed = ko.observable(false);
        this.loyaltySmsSend = ko.observable(false);

    }


    public onReady(element: HTMLElement): void {
        ko.applyBindingsToNode(element, {
            template: {
                name: CustomerAdditionInformationDetails.TEMPLATE_ID,
                data: this,

            }
        }, this);

        this.htmlElement = element;

        //Sometimes the order in which init and onready are executed is wrong
        if (!ObjectExtensions.isNullOrUndefined(this._state) && !this._state.isSelectionMode) {
            this.intialiseControlsAndFillData();
        }
    }

    public init(state: ICustomerDetailsCustomControlState): void {
        this._state = state;

        //Sometimes the order in which init and onready are executed is wrong
        if (!this._state.isSelectionMode) {
            this.intialiseControlsAndFillData();
        }
    }

    intialiseControlsAndFillData() {
        this.isVisible = true;
        this.customerIsPerson(this._state.customer.CustomerTypeValue === ProxyEntities.CustomerType.Person);
        this.title("Additional information");
        if (!ObjectExtensions.isNullOrUndefined(this.htmlElement)) {
            this.getcustAdditionalinfo()
                .then((customerAdditionalDetails: Entities.CustomerAdditionalInfomation) => {
                    this.enablePromotionSms(this.htmlElement, customerAdditionalDetails);
                    this.enableLoyaltyPromo(this.htmlElement, customerAdditionalDetails);
                    this.enableInterLoyaltyPromo(this.htmlElement, customerAdditionalDetails);
                    this.displayAdditionalInfo();
                })
        }
    }


    public displayAdditionalInfo() {
        if (this._state.customer !== undefined && this._state.customer.ExtensionProperties.length > 0) {

            let gender: ProxyEntities.CommerceProperty = this.getExtensionProperty(this._state.customer.ExtensionProperties, "TSCGENDERSTRING");
            this.gender(gender !== undefined ? gender.Value.StringValue : "");

            let dob: ProxyEntities.CommerceProperty = this.getExtensionProperty(this._state.customer.ExtensionProperties, "TSCDATEOFBIRTHSTRING");
            this.dob(dob !== undefined ? dob.Value.StringValue : "1900-01-01");

            let nationality: ProxyEntities.CommerceProperty = this.getExtensionProperty(this._state.customer.ExtensionProperties, "TSCNATIONALITYSTRING");
            this.nationality(nationality !== undefined ? nationality.Value.StringValue : "");

            let city: ProxyEntities.CommerceProperty = this.getExtensionProperty(this._state.customer.ExtensionProperties, "TSCCITY");
            this.city(city !== undefined ? city.Value.StringValue : "");

            let info: ProxyEntities.CommerceProperty = this.getExtensionProperty(this._state.customer.ExtensionProperties, "TSCMARKETINGSTRING");
            this.info(info !== undefined ? info.Value.StringValue : "");

            let promoSms: ProxyEntities.CommerceProperty = this.getExtensionProperty(this._state.customer.ExtensionProperties, "TSCPROMOSMS");
            this.sms(promoSms !== undefined ? promoSms.Value.IntegerValue : 0);

            let loyaltyPromo: ProxyEntities.CommerceProperty = this.getExtensionProperty(this._state.customer.ExtensionProperties, "TSCLOYALTYPROMO");
            this.loyaltyPromotion(loyaltyPromo !== undefined ? loyaltyPromo.Value.IntegerValue : 0);

            let interLoyalty: ProxyEntities.CommerceProperty = this.getExtensionProperty(this._state.customer.ExtensionProperties, "TSCLOYALTYPROMOMOB");
            this.internationalPromotion(interLoyalty !== undefined ? interLoyalty.Value.IntegerValue : 0);

            let trn: ProxyEntities.CommerceProperty = this.getExtensionProperty(this._state.customer.ExtensionProperties, "TSCTRNNUMBER");
            this.trnNumber(trn !== undefined ? trn.Value.StringValue : "");

        }
    }

    public async enablePromotionSms(element: HTMLElement, customerAdditionalInfo: Entities.CustomerAdditionalInfomation) {
        if (customerAdditionalInfo != undefined || customerAdditionalInfo != null) {
            this.loyaltySmsSend(customerAdditionalInfo.PromotionSms === 1);
            this.smssend(element)

        }
        else {
            this.smssend(element)
        }
    }

    public async enableLoyaltyPromo(element: HTMLElement, customerAdditionalInfo: Entities.CustomerAdditionalInfomation) {
        if (customerAdditionalInfo != undefined || customerAdditionalInfo != null) {
            this.promotionUsed(customerAdditionalInfo.LoyaltyPromotion === 1);
            this.loyaltyUsedToggle(element)

        }
        else {
            this.loyaltyUsedToggle(element)
        }

    }

    public async enableInterLoyaltyPromo(element: HTMLElement, customerAdditionalInfo: Entities.CustomerAdditionalInfomation) {
        if (customerAdditionalInfo != undefined || customerAdditionalInfo != null) {
            this.internationalPromotionValue(customerAdditionalInfo.InternationalLoyaltyPromotion === 1);
            this.intToggle(element);

        }
        else {
            this.intToggle(element);
        }
    }

    public smssend(element: HTMLElement) {
        let isChecked: boolean = this.loyaltySmsSend();
        let toggleOptions: Controls.IToggleOptions = {
            labelOn: "Yes",
            labelOff: "No",
            checked: isChecked,
            enabled: false,
            tabIndex: 0
        };
        let toggleRootElem: HTMLDivElement = element.querySelector("#TogglePromoSms") as HTMLDivElement;
        this.toggleSwitch = this.context.controlFactory.create(this.context.logger.getNewCorrelationId(), "Toggle", toggleOptions, toggleRootElem);
        //this.toggleSwitch.addEventListener("CheckedChanged", (eventData: { checked: boolean }) => {
        //    this.toggleVip(eventData.checked);
        //});
    }
    public loyaltyUsedToggle(element: HTMLElement) {
        let isChecked: boolean = this.promotionUsed();
        let toggleOptionsLoyalty: Controls.IToggleOptions = {
            labelOn: "Yes",
            labelOff: "No",
            checked: isChecked,
            enabled: false,
            tabIndex: 0
        };
        let toggleLoyalty: HTMLDivElement = element.querySelector("#ToggleLoyaltyPromo") as HTMLDivElement;
        this.toggleSwitch = this.context.controlFactory.create(this.context.logger.getNewCorrelationId(), "Toggle", toggleOptionsLoyalty, toggleLoyalty);
        //this.toggleSwitch.addEventListener("CheckedChanged", (eventData: { checked: boolean }) => {
        //    this.toggleVipLoyality(eventData.checked);
        //});
    }


    public intToggle(element: HTMLElement) {
        let isChecked: boolean = this.internationalPromotionValue();
        let toggleOptionsLoyaltyMob: Controls.IToggleOptions = {
            labelOn: "Yes",
            labelOff: "No",
            checked: isChecked,
            enabled: false,
            tabIndex: 0
        };
        let toggleLoyaltyMob: HTMLDivElement = element.querySelector("#ToggleLoyaltyPromoMob") as HTMLDivElement;
        this.toggleSwitch = this.context.controlFactory.create(this.context.logger.getNewCorrelationId(), "Toggle", toggleOptionsLoyaltyMob, toggleLoyaltyMob);
        //this.toggleSwitch.addEventListener("CheckedChanged", (eventData: { checked: boolean }) => {
        //    this.toggleVipMob(eventData.checked);
        //});
    }

    //public toggleVip(checked: boolean): void {
    //    this._addOrUpdateExtensionProperty("TSCPROMOSMS", <ProxyEntities.CommercePropertyValue>{ BooleanValue: checked });
    //}
    //public toggleVipLoyality(checked: boolean): void {
    //    this._addOrUpdateExtensionProperty("TSCLOYALTYPROMO", <ProxyEntities.CommercePropertyValue>{ BooleanValue: checked });
    //}
    //public toggleVipMob(checked: boolean): void {
    //    this._addOrUpdateExtensionProperty("TSCLOYALTYPROMOMOB", <ProxyEntities.CommercePropertyValue>{ BooleanValue: checked });
    //}

    public getExtensionProperty(extnProperties: ProxyEntities.CommerceProperty[], key: string): ProxyEntities.CommerceProperty {

        let extensionProperty: ProxyEntities.CommerceProperty =
            Commerce.ArrayExtensions.firstOrUndefined(extnProperties, (property: ProxyEntities.CommerceProperty) => {
                return property.Key === key;
            });
        return extensionProperty
    }


    getcustAdditionalinfo(): Promise<Entities.CustomerAdditionalInfomation> {
        let instCustPromoReq: StoreOperations.GetCustomerDetailsRequest<StoreOperations.GetCustomerDetailsResponse> =
            new StoreOperations.GetCustomerDetailsRequest<StoreOperations.GetCustomerDetailsResponse>(this._state.customer.AccountNumber);
        return this.context.runtime.executeAsync(instCustPromoReq)
            .then((discResp: ClientEntities.ICancelableDataResult<StoreOperations.GetCustomerDetailsResponse>) => {
                return discResp.data.result.CustAdditionalInfo;
            });
    }


}