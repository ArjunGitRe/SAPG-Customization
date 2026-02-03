import { ExtensionOperationRequestType, ExtensionOperationRequestHandlerBase } from "PosApi/Create/Operations";
import SalesReportOperationResponse from "./SalesReportOperationResponse";
import SalesReportOperationRequest from "./SalesReportOperationRequest";
import { ClientEntities } from "PosApi/Entities";

export default class SalesReportOperationRequestHandler<TResponse extends SalesReportOperationResponse> extends ExtensionOperationRequestHandlerBase<TResponse> {

    public supportedRequestType(): ExtensionOperationRequestType<TResponse> {
        return SalesReportOperationRequest;
    }


    public async executeAsync(printRequest: SalesReportOperationRequest<TResponse>): Promise<ClientEntities.ICancelableDataResult<TResponse>> {

        this.context.navigator.navigate("SalesReportView");
        

        return Promise.resolve({ canceled: false, data: <TResponse>new SalesReportOperationResponse });
    }

}