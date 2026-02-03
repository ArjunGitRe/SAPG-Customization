import * as Dialogs from "PosApi/Create/Dialogs";
import ko from "knockout"
import * as Controls from "PosApi/Consume/Controls";
import { PlanetIntegration } from "../../DataService/DataServiceRequests.g";
import { ClientEntities, ProxyEntities} from "PosApi/Entities";
import { Entities } from "../../DataService/DataServiceEntities.g";
import { ObjectExtensions } from "PosApi/TypeExtensions";
import { StoreOperations } from "../../DataService/DataServiceRequests.g";


type PlanetIntegrationDetails = (value: Entities.PlanetIntegration) => void;
export default class TouristCustomerDetailsDialog extends Dialogs.ExtensionTemplatedDialogBase {

    private _resolve: PlanetIntegrationDetails;
    viewElement: HTMLElement;
  
    selectedGender: ko.Observable<string>;
    selectedNationality: ko.Observable<string>;
    selectedResident: ko.Observable<string>;
    selectedDocument: ko.Observable<string>;
    selectedIssueBy: ko.Observable<string>;
    firstName: ko.Observable<string>;
    lastName: ko.Observable<string>;
    phoneNumber: ko.Observable<string>;
    public datePicker: Controls.IDatePicker;
    public dateOfBirth: ko.Observable<Date>;
    public dateExp: ko.Observable<Date>;
    countries: ko.ObservableArray<Entities.CountryRegion>; 
    genderType: ko.ObservableArray<string>; 
    countriesRes: ko.ObservableArray<Entities.CountryRegion>; 
    doctype: ko.ObservableArray<string>; 
    docNumber: ko.Observable<string>;
    issueby: ko.ObservableArray<Entities.CountryRegion>; 
    isEdit: ko.Observable<boolean>;

    planetIntegration: Entities.PlanetIntegration


    constructor() {
        super();
        this.dateOfBirth = ko.observable(new Date());
        this.dateExp = ko.observable(new Date());
        this.firstName = ko.observable("");
        this.lastName = ko.observable("");
        this.phoneNumber = ko.observable("");
        this.countries = ko.observableArray([]);
        this.genderType = ko.observableArray([]);
        this.countriesRes = ko.observableArray([]);
        this.doctype = ko.observableArray([]);
        this.docNumber = ko.observable("");
        this.issueby = ko.observableArray([]);
        this.selectedGender = ko.observable("");
        this.selectedNationality = ko.observable("");
        this.selectedResident = ko.observable("");
        this.selectedDocument = ko.observable("");
        this.selectedIssueBy = ko.observable("");
        //this.planetIntegration.ExtensionProperties = { ExtensionProperties: [] };
        this.planetIntegration = null;  
    }

    onReady(element: HTMLElement): void {
        ko.applyBindings(this, element);
        this.viewElement = element;

        this.createDobDatePicker(element);
        this.createExpireDatePicker(element);

        this.fillCountyName();
        this.fillGenderType();
        this.fillDocType();
        this.fillIssueBy();
        this.fillResidentCountry();  
    }

    private _addDatePicker(newDate: Date): void {

        this.dateOfBirth(newDate);
    }

    private _addExpDatePicker(expDate: Date): void {

        this.dateExp(expDate);
    }

    createDobDatePicker(element: HTMLElement) {
        
        let datePickerOptions: Controls.IDatePickerOptions = {
            date: this.dateOfBirth(),
            enabled: true
        };
        let datePickerDob: HTMLDivElement = element.querySelector("#datePickerSample") as HTMLDivElement;
        this.datePicker = this.context.controlFactory.create("", "DatePicker", datePickerOptions, datePickerDob);
        this.datePicker.addEventListener("DateChanged", (eventData: { date: Date }) => {
            this._addDatePicker(eventData.date);
        });
    }

    createExpireDatePicker(element:HTMLElement) {

        let datePickerOptionsExp: Controls.IDatePickerOptions = {
            date: this.dateExp(),
            enabled: true
        };
        let datePickerExp: HTMLDivElement = element.querySelector("#datePickerSamples") as HTMLDivElement;
        this.datePicker = this.context.controlFactory.create("", "DatePicker", datePickerOptionsExp, datePickerExp);
        this.datePicker.addEventListener("DateChanged", (eventData: { date: Date }) => {
            this._addExpDatePicker(eventData.date);
        });
    }

    public open(planetIntegration: Entities.PlanetIntegration, transId: string): Promise<Entities.PlanetIntegration>{

        if (planetIntegration != null)
        {
            this.planetIntegration = planetIntegration;
            this.dateOfBirth(planetIntegration.BirthDate);
            this.firstName(planetIntegration.FirstName);
            this.lastName(planetIntegration.LastName);
            this.selectedGender(planetIntegration.Gender);
            this.selectedNationality(planetIntegration.Nationality);
            this.selectedResident(planetIntegration.CountryOfResidence);
            this.phoneNumber(planetIntegration.PhoneNumber);
            this.selectedDocument(planetIntegration.ShopperIdentityDocumentType);
            this.docNumber(planetIntegration.ShopperIdentityDocumentNumber);
            this.dateExp(planetIntegration.ShopperIdentityDocumentExpirationDate);
            this.selectedIssueBy(planetIntegration.ShopperIdentityDocumentIssuedBy); 
        }
        let promise: Promise<Entities.PlanetIntegration> = new Promise((resolve: PlanetIntegrationDetails, reject: (reason: any) => void):void => {
            this._resolve = resolve; 

            let dialogOptions: Dialogs.ITemplatedDialogOptions = {
                title: "",
                subTitle: "PLANET CUSTOMER INFORMATION",
                button1: {
                    id: "SaveButton",
                    isPrimary: true,
                    label: "Save",
                    onClick: (): boolean => { 
                        this.onSave(transId); 
                        return true;
                    }
                },
                button2: {
                    id: "CancelButton",
                    isPrimary: false,
                    label: "Cancel",
                    onClick: (): boolean => {
                        return true;
                    }
                },
                onCloseX: (): boolean => {
                    return true;
                }
            };
            this.openDialog(dialogOptions);
        });
        return promise; 
    }

    onCloseFunction(): boolean {
        return true;
    }

    onSave( trans: string) {

        let planetIntegration: Entities.PlanetIntegration = new Entities.PlanetIntegration();
        planetIntegration.ExtensionProperties = [];
        planetIntegration.FirstName = this.firstName();
        planetIntegration.LastName = this.lastName();
        planetIntegration.BirthDate = this.dateOfBirth();
        planetIntegration.Nationality = this.selectedNationality();
        planetIntegration.CountryOfResidence = this.selectedResident();
        planetIntegration.ShopperIdentityDocumentType = this.selectedDocument();
        planetIntegration.ShopperIdentityDocumentNumber = this.docNumber().toString();
        planetIntegration.ShopperIdentityDocumentExpirationDate = this.dateExp();


        planetIntegration.ShopperIdentityDocumentIssuedBy = this.selectedIssueBy();
        planetIntegration.Gender = this.selectedGender();
        planetIntegration.PhoneNumber = this.phoneNumber();
        planetIntegration.TransactionId = trans;
        this.addExtension("TSCPLANETCUSTDOBEXTENSION", planetIntegration.BirthDate, planetIntegration);
        this.addExtension("TSCPLANETCUSTDOCEXPDATEEXTENSION", planetIntegration.ShopperIdentityDocumentExpirationDate, planetIntegration);
        if (ObjectExtensions.isFunction(this._resolve)) {
            this._resolve(planetIntegration);
            this._resolve = null;
        } 
    } 
    addExtension(Key: string, Value: Date, planet: Entities.PlanetIntegration) {
        let ext: ProxyEntities.CommerceProperty = {
            Key: Key,
            Value: { StringValue: Value.toLocaleDateString('en-GB') }
        };
        planet.ExtensionProperties.push(ext);
    }
    fillCountyName() {
        
        let countryName: StoreOperations.GetCountryRegionDetailsRequest<StoreOperations.GetCountryRegionDetailsResponse> =
            new StoreOperations.GetCountryRegionDetailsRequest<StoreOperations.GetCountryRegionDetailsResponse>("");
        this.context.runtime.executeAsync(countryName)
            .then((countryNameRep: ClientEntities.ICancelableDataResult<StoreOperations.GetCountryRegionDetailsResponse>) => {
                this.countries(countryNameRep.data.result.CountryRegions);
                if (this.planetIntegration != null) {
                    this.selectedNationality(this.planetIntegration.Nationality);
                }
            });
    }

    fillDocType() {
        let docTypes: PlanetIntegration.GetDocumentTypeRequest<PlanetIntegration.GetDocumentTypeResponse> =
            new PlanetIntegration.GetDocumentTypeRequest<PlanetIntegration.GetDocumentTypeResponse>();
        this.context.runtime.executeAsync(docTypes)
            .then((docTypeRes: ClientEntities.ICancelableDataResult<PlanetIntegration.GetDocumentTypeResponse>) => {
                this.doctype(docTypeRes.data.result);
                if (this.planetIntegration != null) {
                    this.selectedDocument(this.planetIntegration.ShopperIdentityDocumentType);
                }
            });
    }

    fillGenderType() {
        let genderType: PlanetIntegration.GetGenderTypeRequest<PlanetIntegration.GetGenderTypeResponse> =
            new PlanetIntegration.GetGenderTypeRequest<PlanetIntegration.GetGenderTypeResponse>();
        this.context.runtime.executeAsync(genderType)
            .then((genTypeRes: ClientEntities.ICancelableDataResult<PlanetIntegration.GetGenderTypeResponse>) => {
                this.genderType(genTypeRes.data.result);
                if (this.planetIntegration != null) {
                    this.selectedGender(this.planetIntegration.Gender);
                }
            });
    }

    fillIssueBy() {
        let issueBy: StoreOperations.GetCountryRegionDetailsRequest<StoreOperations.GetCountryRegionDetailsResponse> =
            new StoreOperations.GetCountryRegionDetailsRequest<StoreOperations.GetCountryRegionDetailsResponse>("");
        this.context.runtime.executeAsync(issueBy)
            .then((iByRes: ClientEntities.ICancelableDataResult<StoreOperations.GetCountryRegionDetailsResponse>) => {
                this.issueby(iByRes.data.result.CountryRegions);
                if (this.planetIntegration != null) {
                    this.selectedIssueBy(this.planetIntegration.ShopperIdentityDocumentIssuedBy);
                }
            });
    }

    fillResidentCountry() {
        let ctryRes: StoreOperations.GetCountryRegionDetailsRequest<StoreOperations.GetCountryRegionDetailsResponse> =
            new StoreOperations.GetCountryRegionDetailsRequest<StoreOperations.GetCountryRegionDetailsResponse>("");
        this.context.runtime.executeAsync(ctryRes)
            .then((ctyResp: ClientEntities.ICancelableDataResult<StoreOperations.GetCountryRegionDetailsResponse>) => {
                this.countriesRes(ctyResp.data.result.CountryRegions);
                if (this.planetIntegration != null) {
                    this.selectedResident(this.planetIntegration.CountryOfResidence);
                }
            });
    }
}