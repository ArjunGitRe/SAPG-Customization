
import { ShowMessageDialogClientRequest, ShowMessageDialogClientResponse, IMessageDialogOptions } from "PosApi/Consume/Dialogs";
import { IExtensionContext } from "PosApi/Framework/ExtensionContext";
import { ProxyEntities, ClientEntities } from "PosApi/Entities"

export class HelperFuntions {
    public static GetDiscountAmountByDiscountCode(saleLines: ProxyEntities.CartLine[], discountCode: string): number {
        let discAmount = 0;
        if (saleLines != null)
        {
            saleLines.forEach((itemLine: ProxyEntities.CartLine, index: number, array: ProxyEntities.CartLine[]) => {
                if (!itemLine.IsVoided) {
                    let specificDiscountLines = itemLine.DiscountLines.filter(x => x.DiscountCode == discountCode);
                    specificDiscountLines.forEach((discountLine: ProxyEntities.DiscountLine, discIndex: number, discArray: ProxyEntities.DiscountLine[]) => {
                        discAmount += discountLine.EffectiveAmount;
                    });
                }
            });
        }
        return discAmount;
    }

    public static ShowDialog(context: IExtensionContext, title: string, message: string): Promise<string> {
        let promise: Promise<string> = new Promise<string>((resolve: (value: string) => void, reject: (reason?: any) => void) => {
            let messageDialogOptions: IMessageDialogOptions = {
                title: title,
                message: message,
                showCloseX: true, // Result for dialog will be return as canceled when "X" is clicked to close dialog.
                button1: {
                    id: "button1OK",
                    label: "OK",
                    result: "OKResult"
                }
            };

            let dialogRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> =
                new ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>(messageDialogOptions);

            context.runtime.executeAsync(dialogRequest).then((result: ClientEntities.ICancelableDataResult<ShowMessageDialogClientResponse>) => {
                if (!result.canceled) {
                    context.logger.logInformational("MessageDialog result: " + result.data.result.dialogResult);
                    resolve(result.data.result.dialogResult);
                } else {
                    context.logger.logInformational("Request for MessageDialog is canceled.");
                    resolve(null);
                }

            }).catch((reason: any) => {
                context.logger.logError(JSON.stringify(reason));
                reject(reason);
            });
        });

        return promise;
    }
  



}