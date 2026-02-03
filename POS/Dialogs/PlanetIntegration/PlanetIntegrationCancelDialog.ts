import * as Dialogs from "PosApi/Create/Dialogs";
import ko from "knockout"


export default class PlanetIntegrationCancelDialog extends Dialogs.ExtensionTemplatedDialogBase {
    
    constructor() {
        super();
        
    }

    onReady(element: HTMLElement): void {
        ko.applyBindings(this, element);
    }

    public open(): any {

        let dialogOptions: Dialogs.ITemplatedDialogOptions = {
            title: "Warnning !!",
            subTitle: "Do you want to cancel",
            button1: {
                id: "loyalty",
                isPrimary: true,
                label: "Yes",
                onClick: (): boolean => {
                    return true;
                }
            },
            button2: {
                id: "loyalty",
                isPrimary: true,
                label: "No",
                onClick: (): boolean => {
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
}