
import { IExtensionCommandContext } from "PosApi/Extend/Views/AppBarCommands";
import { IShowJournalToExtensionCommandMessageTypeMap, ShowJournalExtensionCommandBase, ShowJournalJournalSelectedData } from "PosApi/Extend/Views/ShowJournalView";
export default class ShowJournalPlanewViewAppBar extends ShowJournalExtensionCommandBase {

    constructor(context: IExtensionCommandContext<IShowJournalToExtensionCommandMessageTypeMap>) {
        super(context);
        this.id = "viewShowJournalTax";
        this.label = "Planet View";
        this.canExecute = true;
        this.extraClass = "iconPageList";
        this.isVisible = true;
        this.journalSelectionHandler = (data: ShowJournalJournalSelectedData) => {
            

        }

    }

    protected init(state: Commerce.Extensibility.IShowJournalExtensionCommandState): void {
        this.isVisible = true;
    }
    protected execute(): void {
        this.context.navigator.navigate("PlanetCustomersDetailsView");
    }

}