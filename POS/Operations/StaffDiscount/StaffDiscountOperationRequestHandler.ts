
/*/// <reference path="../../posextensions/dataservice/dataservicerequests.g.ts" />*/
import { ExtensionOperationRequestType, ExtensionOperationRequestHandlerBase } from "PosApi/Create/Operations"
import StaffDiscountOperationRequest from "./StaffDiscountOperationRequest"
import StaffDiscountOperationResponse from "./StaffDiscountOperationResponse"
import { ClientEntities, ProxyEntities } from "PosApi/Entities"
import {
    IMessageDialogOptions,
    ShowAlphanumericInputDialogClientRequest, ShowAlphanumericInputDialogClientResponse,
    ShowMessageDialogClientRequest, ShowMessageDialogClientResponse
} from "PosApi/Consume/Dialogs"
import { StaffDiscount } from "../../DataService/DataServiceRequests.g"
import { Entities as CustomEntity } from "../../DataService/DataServiceEntities.g"
import * as Cart from "PosApi/Consume/Cart"
import EmployeeDetailsDialog from "../../Dialogs/StaffDiscount/EmployeeDetailsDialog"
import StaffDiscountInterface from "../../Models/StaffDiscount/StaffDiscountInterface";

export default class StaffDiscountOperationRequestHandler<TResponse extends StaffDiscountOperationResponse> extends ExtensionOperationRequestHandlerBase<TResponse>
{

    staffDetails: CustomEntity.StaffDiscount;

    public supportedRequestType(): ExtensionOperationRequestType<TResponse> {
        return StaffDiscountOperationRequest;
    }

    public executeAsync(request: StaffDiscountOperationRequest<TResponse>): Promise<ClientEntities.ICancelableDataResult<TResponse>> {
        //Options for the window. Like title etc..
        let staffIdPromptWindowOptions: ClientEntities.Dialogs.IAlphanumericInputDialogOptions =
        {
            title: "Employee Discount",
            subTitle: "Enter Employee Code",
            numPadLabel: "Enter Employee Code"
        }

        //Everything is request and response based. 
        let staffIdPromptWindow: ShowAlphanumericInputDialogClientRequest<ShowAlphanumericInputDialogClientResponse> =
            new ShowAlphanumericInputDialogClientRequest<ShowAlphanumericInputDialogClientResponse>(staffIdPromptWindowOptions);

        this.context.runtime.executeAsync(staffIdPromptWindow)
            .then((result: ClientEntities.ICancelableDataResult<ShowAlphanumericInputDialogClientResponse>) => {
                if (result.canceled) {
                    //window was closed
                    return Promise.resolve({
                        canceled: false,
                        data: null
                    })
                }
                else {
                    //Staff id entered by staff
                    let staffId = result.data.result.value;

                    //Staff discount details 
                    let staffDisountRequest: StaffDiscount.GetStaffDiscountRequest<StaffDiscount.GetStaffDiscountResponse>
                        = new StaffDiscount.GetStaffDiscountRequest<StaffDiscount.GetStaffDiscountResponse>(staffId);
                    return this.context.runtime.executeAsync<StaffDiscount.GetStaffDiscountResponse>(staffDisountRequest)
                }
            })
            .then((resp: any): Promise<StaffDiscountInterface> => {
                //Either when staffid entry screen is closed
                //Or when staff details are fetched
                if (resp.data != null) {
                    //when staff details are fetched
                    let response = resp.data.result as CustomEntity.StaffDiscount;
                    this.staffDetails = response;
                    let discountCode = response.DiscountCode;
                    this.staffDetails.AffiliationName = response.AffiliationName;
                    //discountCode = "CPN0004"
                    this.staffDetails.DiscountCode = discountCode;

                    if (response.Status == "00") {

                        let dialog: EmployeeDetailsDialog = new EmployeeDetailsDialog(this.context, response);
                        return dialog.open();
                    }
                    else {
                        let messageOptions: ClientEntities.Dialogs.IMessageDialogOptions = {
                            title: "Employee Discount",
                            message: response.Message
                        };

                        let messageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>
                            = new ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>(messageOptions);
                        this.context.runtime.executeAsync(messageRequest);
                        return Promise.resolve({
                            confirmed: false,
                            error: ""
                        });
                    }
                }
                else {
                    return Promise.resolve({
                        confirmed: false,
                        error: ""
                    });
                }
            })
            .then((responseConfirm: StaffDiscountInterface) => {

                if (responseConfirm.confirmed) {
                    let currentCart: Cart.GetCurrentCartClientRequest<Cart.GetCurrentCartClientResponse> = new Cart.GetCurrentCartClientRequest<Cart.GetCurrentCartClientResponse>(this.context.logger.getNewCorrelationId())
                    this.context.runtime.executeAsync(currentCart)
                        .then((cartResp: ClientEntities.ICancelableDataResult<Cart.GetCurrentCartClientResponse>) => {

                            if (cartResp.data.result.CustomerId !== undefined && cartResp.data.result.CustomerId !== "") {
                                if (cartResp.data.result.TotalItems > 0) {
                                    if (this.staffDetails.DiscountBalance >= cartResp.data.result.AmountDue) {
                                        let staffAffiliationArray: string[] = [];
                                        staffAffiliationArray.push(this.staffDetails.AffiliationName);
                                        let discountRequest: Cart.AddAffiliationOperationRequest<Cart.AddAffiliationOperationResponse>
                                            = new Cart.AddAffiliationOperationRequest<Cart.AddAffiliationOperationResponse>(staffAffiliationArray, [], this.context.logger.getNewCorrelationId());

                                        this.context.runtime.executeAsync(discountRequest).then((affiliationResponse: ClientEntities.ICancelableDataResult<Cart.AddCouponsOperationResponse>) => {
                                            let messageDialogOptions: IMessageDialogOptions = {
                                                title: "Success",
                                                message: "Staff Discount Added.."
                                            };
                                            let MessageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse> =
                                                new ShowMessageDialogClientRequest(messageDialogOptions);

                                            this.context.runtime.executeAsync(MessageRequest)

                                            //let AffiliationExtension = <ProxyEntities.CommerceProperty>{
                                            //    Key: "TSCDISCOUNTAFFILIATION",
                                            //    Value: <ProxyEntities.CommercePropertyValue>{
                                            //        BooleanValue: true
                                            //    }
                                            //};
                                            //this.context.runtime.executeAsync(new Cart.SaveExtensionPropertiesOnCartClientRequest([AffiliationExtension]));

                                            let attributes: ProxyEntities.AttributeValueBase[] = new Array<ProxyEntities.AttributeValueBase>();

                                            let limitAttribute: ProxyEntities.AttributeTextValueClass = new ProxyEntities.AttributeTextValueClass();
                                            limitAttribute.Name = "STAFFDISCOUNTLIMIT";
                                            limitAttribute.TextValue = this.staffDetails.DiscountBalance.toString();
                                            attributes.push(limitAttribute);

                                            let staffAttribute: ProxyEntities.AttributeTextValueClass = new ProxyEntities.AttributeTextValueClass();
                                            staffAttribute.Name = "STAFFDISCOUNTSTAFF";
                                            staffAttribute.TextValue = this.staffDetails.EmployeeId;
                                            attributes.push(staffAttribute);

                                            let discAttribute: ProxyEntities.AttributeTextValueClass = new ProxyEntities.AttributeTextValueClass();
                                            discAttribute.Name = "STAFFDISCOUNTCODE";
                                            discAttribute.TextValue = this.staffDetails.DiscountCode;
                                            attributes.push(discAttribute);


                                            let addAttributeRequest: Cart.SaveAttributesOnCartClientRequest<Cart.SaveAttributesOnCartClientResponse> = new Cart.SaveAttributesOnCartClientRequest<Cart.SaveAttributesOnCartClientResponse>(attributes);
                                            this.context.runtime.executeAsync(addAttributeRequest);

                                            // let AffiliationExtension = <ProxyEntities.CommerceProperty>{
                                            //   Key: "TSCDISCOUNTAFFILIATION",
                                            //    Value: <ProxyEntities.CommercePropertyValue>{
                                            //        BooleanValue: true
                                            //   }
                                            // };
                                            // AffiliationExtension
                                            //this.context.runtime.executeAsync(new Cart.SaveExtensionPropertiesOnCartClientRequest([AffiliationExtension]));
                                        }).catch((error: any) => {

                                        });
                                    }
                                    else {
                                        this.showMessage("Insufficient Balance....");

                                    }
                                }
                                else {
                                    this.showMessage("Add Product");

                                }
                            }
                            else {
                                this.showMessage("Add Customer");

                            }
                        })
                }
            })
            .catch((reason: any) => {
                //MessageDialog.show(this.context, "Add customer", "Error Adding customer to transaction : " + JSON.stringify(reason));
                this.context.logger.logError("TextInputDialog: " + JSON.stringify(reason));
            });


        return Promise.resolve({
            data: null, canceled: false
        });

    }
    showMessage(message: string) {
        let messageOptions: ClientEntities.Dialogs.IMessageDialogOptions = {
            title: "OOPS..!",
            message: message
        };

        let messageRequest: ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>
            = new ShowMessageDialogClientRequest<ShowMessageDialogClientResponse>(messageOptions);
        this.context.runtime.executeAsync(messageRequest);
    }
}