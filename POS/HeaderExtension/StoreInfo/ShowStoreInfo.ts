import {
    CustomPackingItem, ICustomPackingItemContext, CustomPackingItemPosition, ICustomPackingItemState
} from "PosApi/Extend/Header";
import ko from "knockout";
import { ProxyEntities } from "PosApi/Entities";

export default class ShowStoreInfo extends CustomPackingItem {
    
    public readonly position: CustomPackingItemPosition = CustomPackingItemPosition.Before;
    public storeId: ko.Observable<string>;
    public deviceConfiguration: ProxyEntities.DeviceConfiguration;
    

    /**
     * @param {string} id The item identifier.
     * @param {ICustomPackingItemContext} context The custom packing item context.
     */
    constructor(id: string, context: ICustomPackingItemContext) {
        super(id, context);
       
        this.storeId = ko.observable("");
        this.visible = true;

    }
    /**
     * Called when the control element is ready.
     * @param {HTMLElement} packedElement The DOM element of the packed element.
     * @param {HTMLElement} unpackedElement The DOM element of the unpacked element.
     */

    public onReady(packedElement: HTMLElement, unpackedElement: HTMLElement): void {
        this.context.logger.logInformational("Executing onReady!");
        ko.applyBindingsToNode(unpackedElement, {
            template: {
                name: "Tsc_Pos_Extensibility_StoreInfoitem",
                data: this
                
            }
        },this);
       
    }

    /**
     * Initializes the control.
     * @param {ICustomPackingItemState} state The custom control state.
     */

    public init(state: ICustomPackingItemState): any {
        this.storeId(state.deviceConfiguration.StoreNumber);
        this.deviceConfiguration = state.deviceConfiguration;
       //this.storeName(state.deviceConfiguration.ExtensionProperties)
        /*let storeName: ProxyEntities.CommerceProperty[] = state.deviceConfiguration.ExtensionProperties.filter((extension: ProxyEntities.CommerceProperty) => {
            if (extension.Key == "TSCSTORENAME") {

                return true;
            }
            else {
                return false;
            }

        });*/
       // alert(JSON.stringify(storeName));
       /* this.storeId(storeName[0].Value.StringValue);*/
    }
    /**
     * Disposes the control releasing its resources.
     */
    public dispose(): void {
        //this._amountDueSubscription.dispose();
        super.dispose();
    }

    /**
     * Method used to handle the onClick.
     */
    public onItemClickedHandler(): void {
        let storeName: ProxyEntities.CommerceProperty[] = this.deviceConfiguration.ExtensionProperties.filter((extension: ProxyEntities.CommerceProperty) => {
            if (extension.Key === "TSCSTORENAME") {
                return true;
            }
            else {
                return false;
            }
        });
        this.storeId(storeName[0].Value.StringValue);
       
    }
}