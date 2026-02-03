import {
    CustomerAddEditCustomControlBase,
    ICustomerAddEditCustomControlState,
    ICustomerAddEditCustomControlContext,
    CustomerAddEditCustomerUpdatedData
} from "PosApi/Extend/Views/CustomerAddEditView";
import { ObjectExtensions } from "PosApi/TypeExtensions";
import { ClientEntities, ProxyEntities } from "PosApi/Entities";
import * as Controls from "PosApi/Consume/Controls";
import ko from "knockout";
import { StoreOperations } from "../../DataService/DataServiceRequests.g";
import { Entities } from "../../DataService/DataServiceEntities.g";
import { GetDeviceConfigurationClientRequest, GetDeviceConfigurationClientResponse } from "PosApi/Consume/Device";


export default class CustomerAdditionInformationInput extends CustomerAddEditCustomControlBase {
    public gender: ko.Observable<number>;
    public datePicker: Controls.IDatePicker;
    public date: ko.Observable<Date>;
    public nationality: ko.Observable<string>;
    public city: ko.Observable<string>;
    public info: ko.Observable<string>;
    public sms: ko.Observable<number>;
    public loyaltyPromotion: ko.Observable<number>;
    public internationalPromotion: ko.Observable<number>;
    public trnNumber: ko.Observable<string>;
    public prefix: ko.Observable<number>;
    public isVip: boolean;
    public tscPromoSmsEnabled: boolean;
    public tscLoyaltyPromoUsed: boolean;
    public tscLoyaltyPromoUsedIntlMobile: boolean;
    public phone: ko.Observable<string>;
    countries: ko.ObservableArray<Entities.CountryRegion>;
    cityOption: ko.ObservableArray<ProxyEntities.CityInfo>;
    infoOption: ko.ObservableArray<Entities.MarketingChannel>;
    genderOption: ko.ObservableArray<Entities.GenderOption>;
    countryCode: ko.ObservableArray<Entities.CountryCode>
    public customerIsPerson: ko.Observable<boolean>;
    public toggleSwitch: Controls.IToggle;
    private static readonly TEMPLATE_ID: string = "TSC_Pos_Extensibility_NewCustomFields";
    public hasPhoneNumber: ko.Observable<boolean>;
    CountryRegion: Entities.CountryRegion;
    public selectedCountryRegionId: string;
    public isCountryCodesInitialized: boolean;

    genderValue: number;
    nationalityValue: string;
    cityValue: string;
    marketingValue: string;
    dateValue: Date;
    trnValue: string;
    phoneprefixValue: number;
    citySelectElement: HTMLSelectElement;
    standardPhoneElement: HTMLSelectElement;
    phoneValue: string;

    //defaultPrefix: string;
    constructor(id: string, context: ICustomerAddEditCustomControlContext) {
        super(id, context);


        this.prefix = ko.observable();
        this.gender = ko.observable();
        this.date = ko.observable(new Date());
        this.nationality = ko.observable("");
        this.city = ko.observable("");
        this.info = ko.observable("");
        this.sms = ko.observable();
        this.loyaltyPromotion = ko.observable();
        this.internationalPromotion = ko.observable();
        this.trnNumber = ko.observable("");
        this.phone = ko.observable("");
        this.countries = ko.observableArray([]);
        this.cityOption = ko.observableArray([]);
        this.infoOption = ko.observableArray([]);
        this.genderOption = ko.observableArray([]);
        this.countryCode = ko.observableArray([]);

        this.isVip = false;
        this.tscPromoSmsEnabled = false;
        this.tscLoyaltyPromoUsed = false;
        this.tscLoyaltyPromoUsedIntlMobile = false;

        this.genderValue = 0;
        this.nationalityValue = "";
        this.cityValue = "";
        this.marketingValue;
        this.dateValue = new Date();
        this.trnValue = "";
        this.phoneValue = "";
        this.phoneprefixValue = 0;
        this.isCountryCodesInitialized = false;

        this.customerIsPerson = ko.observable(false);
        this.hasPhoneNumber = ko.observable(false);
        this.gender.subscribe((newValue: number): void => {
            this._addOrUpdateExtensionProperty("TSCGENDER", <ProxyEntities.CommercePropertyValue>{ IntegerValue: newValue });
        });

        this.date.subscribe((newValue: Date): void => {
            this._addOrUpdateExtensionProperty("TSCDATEOFBIRTH", <ProxyEntities.CommercePropertyValue>{ StringValue: newValue.toLocaleDateString('en-GB') });
        });

        this.nationality.subscribe((newValue: string): void => {
            if (typeof newValue === 'string') {
                this._addOrUpdateExtensionProperty("TSCNATIONALITY", <ProxyEntities.CommercePropertyValue>{ StringValue: newValue.toString() });
                this.fillAddressCity(newValue);
            }

        });

        this.city.subscribe((newValue: string): void => {
            if (typeof newValue === 'string') {
                this._addOrUpdateExtensionProperty("TSCCITY", <ProxyEntities.CommercePropertyValue>{ StringValue: newValue.toString() });
            }
        });

        this.prefix.subscribe((newValue: number): void => {
            if (typeof newValue === 'number') {
                if (newValue !== 0 && !isNaN(newValue)) {
                    let isUpdateCustomer: boolean = false;
                    if (!ObjectExtensions.isNullOrUndefined(this.customer) && !ObjectExtensions.isNullOrUndefined(this.customer.AccountNumber)) {
                        //Its an update
                        isUpdateCustomer = true;
                    }
                    if (isUpdateCustomer && !this.isCountryCodesInitialized) {
                        //if its an update customer and code are being intialised then do not update the extension values
                        return;
                    }
                    this._addOrUpdateExtensionProperty("TSCCODEPREFIX", <ProxyEntities.CommercePropertyValue>{ IntegerValue: parseInt(newValue.toString()) });
                    this.phoneprefixValue = newValue;
                }
            }
        });

        this.phone.subscribe((newValue: string): void => {
            this._addOrUpdateExtensionProperty("TSCPHONE", <ProxyEntities.CommercePropertyValue>{ StringValue: newValue.toString() });
            if (this.phoneprefixValue !== null && this.phoneprefixValue !== 0 && this.phoneprefixValue.toString() !== "") {

                this._addOrUpdateExtensionProperty("TSCCODEPREFIX", <ProxyEntities.CommercePropertyValue>{ IntegerValue: parseInt(this.phoneprefixValue.toString()) });

            }

        });
        this.info.subscribe((newValue: string): void => {
            if (typeof newValue === 'string') {
                this._addOrUpdateExtensionProperty("TSCMARKETING", <ProxyEntities.CommercePropertyValue>{ StringValue: newValue.toString() });
            }

        });

        this.sms.subscribe((newValue: number): void => {
            this._addOrUpdateExtensionProperty("TSCPROMOSMS", <ProxyEntities.CommercePropertyValue>{ StringValue: newValue.toString() });
        });

        this.loyaltyPromotion.subscribe((newValue: number): void => {
            this._addOrUpdateExtensionProperty("TSCLOYALTYPROMO", <ProxyEntities.CommercePropertyValue>{ StringValue: newValue.toString() });
        });

        this.internationalPromotion.subscribe((newValue: number): void => {
            this._addOrUpdateExtensionProperty("TSCLOYALTYPROMOMOB", <ProxyEntities.CommercePropertyValue>{ StringValue: newValue.toString() });
        });

        this.trnNumber.subscribe((newValue: string): void => {
            this._addOrUpdateExtensionProperty("TSCTRNNUMBER", <ProxyEntities.CommercePropertyValue>{ StringValue: newValue.toString() });
        });
        this.customerUpdatedHandler = (data: CustomerAddEditCustomerUpdatedData) => {
            this.customerIsPerson(data.customer.CustomerTypeValue === ProxyEntities.CustomerType.Person);
        };

    }

    public onReady(element: HTMLElement): void {

        ko.applyBindingsToNode(element, {
            template: {
                name: CustomerAdditionInformationInput.TEMPLATE_ID,
                data: this
            }

        }, this);

        this.citySelectElement = element.querySelector("#customerCityInput") as HTMLSelectElement;
        this.standardPhoneElement = document.querySelector("#customerPhoneNumbers") as HTMLSelectElement;
        if (this.standardPhoneElement) {

            this.standardPhoneElement.style.display = "none";
            this.standardPhoneElement.parentElement.style.display = "none";

        }


        this.fillCountryRegion();
        this.fillReferenceInfo();
        this.fillGenderType();
        this.fillCountryCode();
        this.displayAdditionalInfo();

        this.createDobDatePicker(element);
        this.enablePromotionSms(element);
        this.enableLoyaltyPromo(element);
        this.enableInterLoyaltyPromo(element);

    }

    public displayAdditionalInfo() {
        if (this.customer !== undefined && this.customer.ExtensionProperties.length > 0) {

            let gender: ProxyEntities.CommerceProperty = this.getExtensionProperty(this.customer.ExtensionProperties, "TSCGENDER");
            //this.gender(gender !== undefined ? gender.Value.IntegerValue : 0);
            this.genderValue = gender !== undefined ? gender.Value.IntegerValue : 0;

            let dob: ProxyEntities.CommerceProperty = this.getExtensionProperty(this.customer.ExtensionProperties, "TSCDATEOFBIRTH");
            let dobString = dob !== undefined ? dob.Value.StringValue : "01/01/1900";
            let dobParts: string[] = dobString.split('/');
            let month: number = +dobParts[1] - 1;
            let dobDate = new Date(+dobParts[2], month, +dobParts[0]);
            this.date(dobDate);

            let nationality: ProxyEntities.CommerceProperty = this.getExtensionProperty(this.customer.ExtensionProperties, "TSCNATIONALITY");
            this.nationalityValue = nationality !== undefined ? nationality.Value.StringValue : ""

            let city: ProxyEntities.CommerceProperty = this.getExtensionProperty(this.customer.ExtensionProperties, "TSCCITY");
            if (city !== undefined && city.Value.StringValue != "") {
                this.citySelectElement.disabled = false;
            }
            this.cityValue = city !== undefined ? city.Value.StringValue : "";

            let info: ProxyEntities.CommerceProperty = this.getExtensionProperty(this.customer.ExtensionProperties, "TSCMARKETING");
            this.marketingValue = info !== undefined ? info.Value.StringValue : "";

            let promoSms: ProxyEntities.CommerceProperty = this.getExtensionProperty(this.customer.ExtensionProperties, "TSCPROMOSMS");
            this.sms(promoSms !== undefined ? promoSms.Value.IntegerValue : 0);

            let loyaltyPromo: ProxyEntities.CommerceProperty = this.getExtensionProperty(this.customer.ExtensionProperties, "TSCLOYALTYPROMO");
            this.loyaltyPromotion(loyaltyPromo !== undefined ? loyaltyPromo.Value.IntegerValue : 0);

            let interLoyalty: ProxyEntities.CommerceProperty = this.getExtensionProperty(this.customer.ExtensionProperties, "TSCLOYALTYPROMOMOB");
            this.internationalPromotion(interLoyalty !== undefined ? interLoyalty.Value.IntegerValue : 0);

            let trn: ProxyEntities.CommerceProperty = this.getExtensionProperty(this.customer.ExtensionProperties, "TSCTRNNUMBER");
            this.trnNumber(trn !== undefined ? trn.Value.StringValue : "Not Specified");

            let prefix: ProxyEntities.CommerceProperty = this.getExtensionProperty(this.customer.ExtensionProperties, "TSCCODEPREFIX");
            this.phoneprefixValue = prefix !== undefined ? parseInt(prefix.Value.StringValue) : 0;
            /*      this.prefix(this.phoneprefixValue);*/
            if (prefix != "" || prefix != null) {
                this._addOrUpdateExtensionProperty("TSCCODEPREFIX", <ProxyEntities.CommercePropertyValue>{ IntegerValue: parseInt(this.phoneprefixValue.toString()) })
            }
            let number: string = this.customer.Phone;

            number = number.replace(this.phoneprefixValue.toString(), '');
            this.phoneValue = number;
            if (this.phoneValue !== "" || this.phoneValue !== null) {
                this.hasPhoneNumber(true);
                this.phone(this.phoneValue);
            }

        }
    }

    public getDefaultPrefix() {

        let correlationId: string = this.context.logger.getNewCorrelationId();
        let deviceReq: GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse> = new
            GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse>(correlationId)
        return this.context.runtime.executeAsync(deviceReq)

            .then((response: ClientEntities.ICancelableDataResult<GetDeviceConfigurationClientResponse>) => {

                let defaultCountryprefix: ProxyEntities.CommerceProperty[] =
                    response.data.result.ExtensionProperties.filter((extension: ProxyEntities.CommerceProperty) => extension.Key === "TSCDEFAULTCOUNTRYPREFIX");
                let val = defaultCountryprefix.length > 0 ? defaultCountryprefix[0].Value.StringValue : "";

                return val;
            });

    }
    public getExtensionProperty(extnProperties: ProxyEntities.CommerceProperty[], key: string): ProxyEntities.CommerceProperty {

        let extensionProperty: ProxyEntities.CommerceProperty =
            Commerce.ArrayExtensions.firstOrUndefined(extnProperties, (property: ProxyEntities.CommerceProperty) => {
                return property.Key === key;
            });
        return extensionProperty
    }

    public createDobDatePicker(element: HTMLElement) {
        let datePickerOptions: Controls.IDatePickerOptions = {
            date: this.date(),
            enabled: true
        };

        let datePickerRootElem: HTMLDivElement = element.querySelector("#datePickerDob") as HTMLDivElement;
        this.datePicker = this.context.controlFactory.create("", "DatePicker", datePickerOptions, datePickerRootElem);
        this.datePicker.addEventListener("DateChanged", (eventData: { date: Date }) => {
            this._addOrUpdateExtensionProperty("TSCDATEOFBIRTH", <ProxyEntities.CommercePropertyValue>{ StringValue: eventData.date.toLocaleDateString('en-GB') });

        });
    }

    public enablePromotionSms(element: HTMLElement) {
        let toggleOptions: Controls.IToggleOptions = {
            labelOn: "Yes",
            labelOff: "No",
            checked: false,
            enabled: true,
            tabIndex: 0
        };
        let toggleRootElem: HTMLDivElement = element.querySelector("#TogglePromoSms") as HTMLDivElement;
        this.toggleSwitch = this.context.controlFactory.create(this.context.logger.getNewCorrelationId(), "Toggle", toggleOptions, toggleRootElem);
        this.toggleSwitch.addEventListener("CheckedChanged", (eventData: { checked: boolean }) => {
            this.toggleVip(eventData.checked);
        });
    }

    public enableLoyaltyPromo(element: HTMLElement) {
        let toggleOptionsLoyalty: Controls.IToggleOptions = {
            labelOn: "Yes",
            labelOff: "No",
            checked: false,
            enabled: true,
            tabIndex: 0
        };
        let toggleLoyalty: HTMLDivElement = element.querySelector("#ToggleLoyaltyPromo") as HTMLDivElement;
        this.toggleSwitch = this.context.controlFactory.create(this.context.logger.getNewCorrelationId(), "Toggle", toggleOptionsLoyalty, toggleLoyalty);
        this.toggleSwitch.addEventListener("CheckedChanged", (eventData: { checked: boolean }) => {
            this.toggleVipLoyality(eventData.checked);
        });
    }

    public enableInterLoyaltyPromo(element: HTMLElement) {

        let toggleOptionsLoyaltyMob: Controls.IToggleOptions = {
            labelOn: "Yes",
            labelOff: "No",
            checked: false,
            enabled: true,
            tabIndex: 0
        };
        let toggleLoyaltyMob: HTMLDivElement = element.querySelector("#ToggleLoyaltyPromoMob") as HTMLDivElement;
        this.toggleSwitch = this.context.controlFactory.create(this.context.logger.getNewCorrelationId(), "Toggle", toggleOptionsLoyaltyMob, toggleLoyaltyMob);
        this.toggleSwitch.addEventListener("CheckedChanged", (eventData: { checked: boolean }) => {
            this.toggleVipMob(eventData.checked);
        });
    }

    public fillCountryRegion() {
        let countryRegion: StoreOperations.GetCountryRegionDetailsRequest<StoreOperations.GetCountryRegionDetailsResponse> =
            new StoreOperations.GetCountryRegionDetailsRequest<StoreOperations.GetCountryRegionDetailsResponse>("");
        this.context.runtime.executeAsync(countryRegion)
            .then((countryResp: ClientEntities.ICancelableDataResult<StoreOperations.GetCountryRegionDetailsResponse>) => {
                this.countries(countryResp.data.result.CountryRegions);
                this.selectedCountryRegionId = countryResp.data.result.CountryRegions[0].CountryRegionId;
                this.fillAddressCity(this.selectedCountryRegionId);
                if (this.customer !== undefined && this.customer.ExtensionProperties.length > 0) {
                    this.nationality(this.nationalityValue);
                }
            });

    }

    public fillAddressCity(countryRegionId: string) {
        let addressCity: StoreOperations.GetCityDetailsRequest<StoreOperations.GetCityDetailsResponse> =
            new StoreOperations.GetCityDetailsRequest<StoreOperations.GetCityDetailsResponse>(countryRegionId);
        this.context.runtime.executeAsync(addressCity)
            .then((cityResp: ClientEntities.ICancelableDataResult<StoreOperations.GetCityDetailsResponse>) => {
                this.cityOption(cityResp.data.result.CityInfos);
                if (cityResp.data.result.CityInfos != undefined && cityResp.data.result.CityInfos.length > 0) {
                    this.citySelectElement.disabled = false;
                }
                else {
                    this.citySelectElement.disabled = true;
                }
                if (this.customer !== undefined && this.customer.ExtensionProperties.length > 0) {
                    //this.citySelectElement.disabled = false;
                    this.city(this.cityValue);
                }
                //else {
                //    this.citySelectElement.disabled = true;
                //}
            });

    }

    public fillReferenceInfo() {

        let refInfos: StoreOperations.GetInfoDetailsRequest<StoreOperations.GetInfoDetailsResponse> =
            new StoreOperations.GetInfoDetailsRequest<StoreOperations.GetInfoDetailsResponse>("");
        this.context.runtime.executeAsync(refInfos)
            .then((infoResp: ClientEntities.ICancelableDataResult<StoreOperations.GetInfoDetailsResponse>) => {
                this.infoOption(infoResp.data.result.MarketingChannels);
                if (this.customer !== undefined && this.customer.ExtensionProperties.length > 0) {
                    this.info(this.marketingValue);
                }

            });
    }

    public fillGenderType() {
        let genderType: StoreOperations.GetGenderDetailsRequest<StoreOperations.GetGenderDetailsResponse> =
            new StoreOperations.GetGenderDetailsRequest<StoreOperations.GetGenderDetailsResponse>();
        this.context.runtime.executeAsync(genderType)
            .then((genderResp: ClientEntities.ICancelableDataResult<StoreOperations.GetGenderDetailsResponse>) => {
                this.genderOption(genderResp.data.result.GenderOptions);
                if (this.customer !== undefined && this.customer.ExtensionProperties.length > 0) {
                    this.gender(this.genderValue);
                }
            });
    }


    public fillCountryCode() {
        let code: StoreOperations.GetMobileNumberCountryCodeRequest<StoreOperations.GetMobileNumberCountryCodeResponse> =
            new StoreOperations.GetMobileNumberCountryCodeRequest<StoreOperations.GetMobileNumberCountryCodeResponse>("");
        this.context.runtime.executeAsync(code)
            .then((codeResp: ClientEntities.ICancelableDataResult<StoreOperations.GetMobileNumberCountryCodeResponse>) => {
                this.countryCode(codeResp.data.result.CountryCode);
                this.isCountryCodesInitialized = true;
                if (this.customer !== undefined && !ObjectExtensions.isNullOrUndefined(this.customer.AccountNumber)
                    && this.customer.ExtensionProperties.length > 0) {
                    this.prefix(this.phoneprefixValue);
                    return Promise.resolve(true);
                }
                else {
                    return Promise.resolve(false);
                }
            })
            .then((isUpdate: boolean) => {
                if (!isUpdate) {
                    this.setDefaultPrefix();
                }
            });
    }

    setDefaultPrefix() {
        this.getDefaultPrefix()
            .then((prefix: string) => {
                this.phoneprefixValue = parseInt(prefix);
                this.prefix(this.phoneprefixValue);
            });
    }


    public init(state: ICustomerAddEditCustomControlState): void {
        if (!state.isSelectionMode) {
            this.isVisible = true;
            this.customerIsPerson(state.customer.CustomerTypeValue === ProxyEntities.CustomerType.Person);
        }
    }

    public toggleVip(checked: boolean): void {
        this._addOrUpdateExtensionProperty("TSCPROMOSMS", <ProxyEntities.CommercePropertyValue>{ BooleanValue: checked });
    }
    public toggleVipLoyality(checked: boolean): void {
        this._addOrUpdateExtensionProperty("TSCLOYALTYPROMO", <ProxyEntities.CommercePropertyValue>{ BooleanValue: checked });
    }
    public toggleVipMob(checked: boolean): void {
        this._addOrUpdateExtensionProperty("TSCLOYALTYPROMOMOB", <ProxyEntities.CommercePropertyValue>{ BooleanValue: checked });
    }

    /**
     * Gets the property value from the property bag, by its key. Optionally creates the property value on the bag, if it does not exist.
     */

    private _addOrUpdateExtensionProperty(key: string, newValue: ProxyEntities.CommercePropertyValue): void {
        let customer: ProxyEntities.Customer = this.customer;
        if (customer != undefined && customer != null) {
            let extensionProperty: ProxyEntities.CommerceProperty =
                Commerce.ArrayExtensions.firstOrUndefined(customer.ExtensionProperties, (property: ProxyEntities.CommerceProperty) => {
                    return property.Key === key;
                });

            if (ObjectExtensions.isNullOrUndefined(extensionProperty)) {
                let newProperty: ProxyEntities.CommerceProperty = {
                    Key: key,
                    Value: newValue
                };

                if (ObjectExtensions.isNullOrUndefined(customer.ExtensionProperties)) {
                    customer.ExtensionProperties = [];
                }

                customer.ExtensionProperties.push(newProperty);
            } else {
                extensionProperty.Value = newValue;
            }
        }

        this.customer = customer;

    }

}