
import { GetDeviceConfigurationClientRequest, GetDeviceConfigurationClientResponse } from "PosApi/Consume/Device";
import { ClientEntities, ProxyEntities } from "PosApi/Entities";
import { IExtensionCommandContext } from "PosApi/Extend/Views/AppBarCommands";
import { IShowJournalToExtensionCommandMessageTypeMap, ShowJournalExtensionCommandBase, ShowJournalJournalSelectedData } from "PosApi/Extend/Views/ShowJournalView";

export default class ShowJournalZatcaDetailsViewAppBar extends ShowJournalExtensionCommandBase {

    constructor(context: IExtensionCommandContext<IShowJournalToExtensionCommandMessageTypeMap>) {
        super(context);
        this.id = "viewShowJournalZatca";
        this.label = "Zatca View";
        this.canExecute = true;
        this.extraClass = "iconPageList";
        this.isVisible = false;
        this.journalSelectionHandler = (data: ShowJournalJournalSelectedData) => {


        }

    }

    protected init(state: Commerce.Extensibility.IShowJournalExtensionCommandState): void {

        let correlationId: string = this.context.logger.getNewCorrelationId();
        let deviceReq: GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse> =
            new GetDeviceConfigurationClientRequest<GetDeviceConfigurationClientResponse>(correlationId);

        this.context.runtime.executeAsync(deviceReq)
            .then((response: ClientEntities.ICancelableDataResult<GetDeviceConfigurationClientResponse>) => {

                let qrInvoice: ProxyEntities.CommerceProperty[] = response.data.result.ExtensionProperties.filter((ext: ProxyEntities.CommerceProperty) => {
                    return ext.Key === "TSC_ZATCA_ENABLED";
                });
                if (qrInvoice[0].Value.StringValue == "1") {
                    this.isVisible = true;
                }
                else {
                    this.isVisible = false;
                }

            });
       
        
    }
    protected execute(): void {
        this.context.navigator.navigate("ZatcaTransactionDetailsView");
    }

}