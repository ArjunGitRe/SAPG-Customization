import { GetDeviceConfigurationClientRequest, GetDeviceConfigurationClientResponse } from "PosApi/Consume/Device";
import { IMessageDialogOptions, ShowMessageDialogClientRequest, ShowMessageDialogClientResponse } from "PosApi/Consume/Dialogs";
import { HardwareStationDeviceActionRequest, HardwareStationDeviceActionResponse } from "PosApi/Consume/Peripherals";
import { ClientEntities, ProxyEntities } from "PosApi/Entities";
import { IExtensionCommandContext } from "PosApi/Extend/Views/AppBarCommands";
import * as ShowJournalView from "PosApi/Extend/Views/ShowJournalView";
import { Entities, StoreOperations } from "../../DataService/DataServiceRequests.g";


export default class ShowJournalCommand extends ShowJournalView.ShowJournalExtensionCommandBase {

    public _salesOrder: ProxyEntities.SalesOrder;
    public _taxNumber: string = "";
    public _countryname: string = "";
    public _productName: Entities.ItemName[] = [];
    public _custTrn: string = "";
    public _addressArabicOne: string = "";
    public _addressArabicTwo: string = "";
    public _addressArabicThree: string = "";
    public _addressEnglishOne: string = "";
    public _addressEnglishTwo: string = "";
    public _addressEnglishThree: string = "";
    public _zatcaText: string = "";
    public custAddress: ProxyEntities.Address[];
    public _itemNamesArabic: Entities.ItemNamesArabic[] = [];
    public _tradeLiscence: string;
    public _unitAddress: string;



    constructor(context: IExtensionCommandContext<ShowJournalView.IShowJournalToExtensionCommandMessageTypeMap>) {
        super(context);
        this.id = "viewShowJournalReport";
        this.label = "Sales Report";
        this.canExecute = true;      //makes the button active 
        this.extraClass = "iconPrint";
        this.isVisible = true;

        this.journalSelectionHandler = (data: ShowJournalView.ShowJournalJournalSelectedData) => {
            this._salesOrder = data.salesOrder;
            this.custAddress = data.customer?.Addresses || [];
            this._countryname = data.customer?.Addresses[0]?.County || "";
            

            //taxNumber
        }
    }

    protected init(state: ShowJournalView.IShowJournalExtensionCommandState): void {
        this.isVisible = true;
    }
    /**
    * Executes the command
    */
    protected execute(): void {

        this.onCustomButtonClick();


    }


    private showMessage() {
        let messageDialogOptions: IMessageDialogOptions = {
            title: "Printed!",
            message: ""
        };
        let errorMessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> =
            new ShowMessageDialogClientRequest(messageDialogOptions);

        this.context.runtime.executeAsync(errorMessageRequest)
    }
    addExtension(Key: string, salesOrder: ProxyEntities.SalesOrder) {
        let ext: ProxyEntities.CommerceProperty = {
            Key: Key,
            Value: { StringValue: salesOrder.TransactionDate?.toLocaleDateString('en-US') }
        };
        salesOrder.ExtensionProperties.push(ext);
    }
    private onCustomButtonClick() {
        this.addExtension("TSCTRANSDATEEXTENSION", this._salesOrder);
        let productIds = this._salesOrder.SalesLines.map((line) => line.ProductId);
        let listProductIds: Entities.ItemNameRequest = new Entities.ItemNameRequest();
        listProductIds.listItems = productIds;

        let taxReq: StoreOperations.GetStoreTaxNumberRequest<StoreOperations.GetStoreTaxNumberResponse> =
            new StoreOperations.GetStoreTaxNumberRequest<StoreOperations.GetStoreTaxNumberResponse>(this._salesOrder.StoreId);

        this.context.runtime.executeAsync(taxReq)
            .then((taxResp: ClientEntities.ICancelableDataResult<StoreOperations.GetStoreTaxNumberResponse>) => {
                if (taxResp.data.result != null) {
                    this._taxNumber = taxResp.data.result;
                }

                // Step 2: Get Store Item Names

                let prodName: StoreOperations.GetStoreItemNameRequest<StoreOperations.GetStoreItemNameResponse> =
                    new StoreOperations.GetStoreItemNameRequest<StoreOperations.GetStoreItemNameResponse>(listProductIds);

                return this.context.runtime.executeAsync(prodName);
            })
            .then((prodResp: ClientEntities.ICancelableDataResult<StoreOperations.GetStoreItemNameResponse>) => {
                if (prodResp.data.result != null && prodResp.data.result.ProductName != null) {
                    this._productName = prodResp.data.result.ProductName;
                }

                //    // Step 3: Get Arabic Names of Products
                let getProductArabicName: StoreOperations.GetArabicNamesOfproductsRequest<StoreOperations.GetArabicNamesOfproductsResponse> =
                    new StoreOperations.GetArabicNamesOfproductsRequest<StoreOperations.GetArabicNamesOfproductsResponse>(listProductIds);

                return this.context.runtime.executeAsync(getProductArabicName);
            })
            .then((respo: ClientEntities.ICancelableDataResult<StoreOperations.GetArabicNamesOfproductsResponse>) => {
                if (respo.data.result != null) {
                    this._itemNamesArabic = respo.data.result;
                }




                // Step 4: Get Customer TRN
                let custTrn: StoreOperations.GetCustomerTRNRequest<StoreOperations.GetCustomerTRNResponse> =
                    new StoreOperations.GetCustomerTRNRequest<StoreOperations.GetCustomerTRNResponse>(this._salesOrder.CustomerId);

                return this.context.runtime.executeAsync(custTrn);
            })
            .then((countryResp: ClientEntities.ICancelableDataResult<StoreOperations.GetCustomerTRNResponse>) => {
                if (countryResp.data.result.CustTrnNumber != null) {
                    this._custTrn = countryResp.data.result.CustTrnNumber;
                }


                // Step 7: Get Zatca Text

                let getQrtext: StoreOperations.GetZatcaQrTextRequest<StoreOperations.GetZatcaQrTextResponse> =
                    new StoreOperations.GetZatcaQrTextRequest<StoreOperations.GetZatcaQrTextResponse>(this._salesOrder.Id);

                return this.context.runtime.executeAsync(getQrtext);
            })

            .then((resp: ClientEntities.ICancelableDataResult<StoreOperations.GetZatcaQrTextResponse>) => {
                if (resp.data.result != null && resp.data.result != "") {
                    this._zatcaText = resp.data.result;
                }
                /*else {
                    console.warn("Zatca QR text is empty or null");
                    this._zatcaText = "";
                }*/

                /*let getQrtext: StoreOperations.GetZatcaTextRequest<StoreOperations.GetZatcaTextResponse> =
                    new StoreOperations.GetZatcaTextRequest<StoreOperations.GetZatcaTextResponse>(this._salesOrder);

                return this.context.runtime.executeAsync(getQrtext);
            })

            .then((resp: ClientEntities.ICancelableDataResult<StoreOperations.GetZatcaTextResponse>) => {
                if (resp.data.result != null && resp.data.result != "") {
                    this._zatcaText = resp.data.result;
                }*/

                //get A4 Header
                let a4hearderreq = new StoreOperations.GetA4HeaderRequest(this._salesOrder.StoreId)
                return this.context.runtime.executeAsync(a4hearderreq);
            })
            .then((rep: ClientEntities.ICancelableDataResult<StoreOperations.GetA4HeaderResponse>) => {
                if (rep != null) {
                    this._tradeLiscence = rep.data.result.Header[0];
                    this._unitAddress = rep.data.result.Header[1]
                   }
               
                // Step 8: Get Device Configuration
                let correlationId: string = this.context.logger.getNewCorrelationId();
                let deviceReq: GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse> =
                    new GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse>(correlationId);

                return this.context.runtime.executeAsync(deviceReq);
            })
            .then((response: ClientEntities.ICancelableDataResult<GetDeviceConfigurationClientResponse>) => {


                let qrInvoice: ProxyEntities.CommerceProperty[] = response.data.result.ExtensionProperties.filter((ext: ProxyEntities.CommerceProperty) => {
                    if (ext.Key == "TSC_ZATCA_ENABLED") {
                        return ext.Value.StringValue;
                    }
                    else {
                        return "";
                    }
                });
                let arabicaddressone: ProxyEntities.CommerceProperty[] = response.data.result.ExtensionProperties.filter((ext: ProxyEntities.CommerceProperty) => {
                    if (ext.Key == "TSC_STORE_ADDRESS_ARABICTEXT_LINE1") {
                        return ext.Value.StringValue;
                    }
                    else {
                        return "";
                    }

                });
                //this._addressArabicOne = arabicaddressone[0].Value.StringValue;
                this._addressArabicOne = (arabicaddressone != null && arabicaddressone.length > 0 && arabicaddressone[0].Value != null) ? arabicaddressone[0].Value.StringValue : "";
                let arabicaddresstwo: ProxyEntities.CommerceProperty[] = response.data.result.ExtensionProperties.filter((ext: ProxyEntities.CommerceProperty) => {
                    if (ext.Key == "TSC_STORE_ADDRESS_ARABICTEXT_LINE2") {
                        return ext.Value.StringValue;
                    }
                    else {
                        return "";
                    }

                });
                //this._addressArabicTwo = arabicaddresstwo[0].Value.StringValue;
                this._addressArabicTwo = (arabicaddresstwo != null && arabicaddresstwo.length > 0 && arabicaddresstwo[0].Value != null) ? arabicaddresstwo[0].Value.StringValue : "";
                let arabicaddressthree: ProxyEntities.CommerceProperty[] = response.data.result.ExtensionProperties.filter((ext: ProxyEntities.CommerceProperty) => {
                    if (ext.Key == "TSC_STORE_ADDRESS_ARABICTEXT_LINE3") {
                        return ext.Value.StringValue;
                    }
                    else {
                        return "";
                    }

                });
                //this._addressArabicThree = arabicaddressthree[0].Value.StringValue;
                this._addressArabicThree = (arabicaddressthree != null && arabicaddressthree.length > 0 && arabicaddressthree[0].Value != null) ? arabicaddressthree[0].Value.StringValue : "";

                let englishaddreslineone: ProxyEntities.CommerceProperty[] = response.data.result.ExtensionProperties.filter((ext: ProxyEntities.CommerceProperty) => {
                    if (ext.Key == "TSC_STORE_ADDRESS_ENGLISHTEXT_LINE1") {
                        return ext.Value.StringValue;
                    }
                    else {
                        return "";
                    }

                });
                //this._addressEnglishOne = englishaddreslineone[0].Value.StringValue;
                this._addressEnglishOne = (englishaddreslineone != null && englishaddreslineone.length > 0 && englishaddreslineone[0].Value != null) ? englishaddreslineone[0].Value.StringValue : "";
                let englishaddreslineotwo: ProxyEntities.CommerceProperty[] = response.data.result.ExtensionProperties.filter((ext: ProxyEntities.CommerceProperty) => {
                    if (ext.Key == "TSC_STORE_ADDRESS_ENGLISHTEXT_LINE2") {
                        return ext.Value.StringValue;
                    }
                    else {
                        return "";
                    }

                });
                //this._addressEnglishTwo = englishaddreslineotwo[0].Value.StringValue;
                this._addressEnglishTwo = (englishaddreslineotwo != null && englishaddreslineotwo.length > 0 && englishaddreslineotwo[0].Value != null) ? englishaddreslineotwo[0].Value.StringValue : "";
                let englishaddreslineothree: ProxyEntities.CommerceProperty[] = response.data.result.ExtensionProperties.filter((ext: ProxyEntities.CommerceProperty) => {
                    if (ext.Key == "TSC_STORE_ADDRESS_ENGLISHTEXT_LINE3") {
                        return ext.Value.StringValue;
                    }
                    else {
                        return "";
                    }

                });
                //this._addressEnglishThree = englishaddreslineothree[0].Value.StringValue;
                this._addressEnglishThree = (englishaddreslineothree != null && englishaddreslineothree.length > 0 && englishaddreslineothree[0].Value != null) ? englishaddreslineothree[0].Value.StringValue : "";
                let customerFulladdress = "";
                if (this.custAddress && this.custAddress.length > 0) {
                    customerFulladdress = this.custAddress[0].FullAddress;
                }
                if (qrInvoice[0].Value.StringValue == "1") {

                    let Ksadata = {
                        ProductNameList: this._productName,
                        CountryName: this._countryname,
                        taxNumber: this._taxNumber,
                        salesOrder: this._salesOrder,
                        customerTrn: this._custTrn,
                        addressArabicOne: this._addressArabicOne,
                        addressArabicTwo: this._addressArabicTwo,
                        addressArabicThree: this._addressArabicThree,
                        addressEnglishOne: this._addressEnglishOne,
                        addressEnglishTwo: this._addressEnglishTwo,
                        addressEnglishThree: this._addressEnglishThree,
                        zatcaText: this._zatcaText,
                        customerAddress: customerFulladdress,
                        itemNamesArabic: this._itemNamesArabic
                    }

                    let printRequest: HardwareStationDeviceActionRequest<HardwareStationDeviceActionResponse> = new HardwareStationDeviceActionRequest("PrintReport", "SaveKSAReport", Ksadata);
                    return this.context.runtime.executeAsync(printRequest).then(() => {
                        this.showMessage();
                    });


                }
                else {
                    let data = {
                        ProductNameList: this._productName,
                        CountryName: this._countryname,
                        taxNumber: this._taxNumber,
                        salesOrder: this._salesOrder,
                        customerTrn: this._custTrn,
                        customerAddress: customerFulladdress,
                        storeTradeLiscence: this._tradeLiscence,
                        unitAddress: this._unitAddress

                    }

                    let printRequest: HardwareStationDeviceActionRequest<HardwareStationDeviceActionResponse> = new HardwareStationDeviceActionRequest("PrintReport", "SavePdf", data);
                    return this.context.runtime.executeAsync(printRequest).then(() => {
                        this.showMessage();
                    });
                }
            })
            .catch((error) => {
                console.error("Error:", error);
                // Continue to the next step or handle the error accordingly
            });
    }


}
