
  /* tslint:disable */
  import { ProxyEntities } from "PosApi/Entities";
  // @ts-ignore
  import { DateExtensions } from "PosApi/TypeExtensions";
  export { ProxyEntities };

  export namespace Entities {
  
  /**
   * Cashier entity class.
   */
  export class Cashier {
      public Id: string;
      public Name: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Id = odataObject.Id;
              
            this.Name = odataObject.Name;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * PlanetIntegration entity class.
   */
  export class PlanetIntegration {
      public FirstName: string;
      public LastName: string;
      public BirthDate: Date;
      public Gender: string;
      public Nationality: string;
      public CountryOfResidence: string;
      public PhoneNumber: string;
      public ShopperIdentityDocumentType: string;
      public ShopperIdentityDocumentNumber: string;
      public ShopperIdentityDocumentExpirationDate: Date;
      public ShopperIdentityDocumentIssuedBy: string;
      public TaxRefundCode: string;
      public Channel: number;
      public DataAreaId: string;
      public Recid: number;
      public TransactionId: string;
      public Status: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.FirstName = odataObject.FirstName;
              
            this.LastName = odataObject.LastName;
              
            this.BirthDate = (odataObject.BirthDate instanceof Date) ? odataObject.BirthDate
                : (odataObject.BirthDate != null) ? DateExtensions.convertStringToDateObject(odataObject.BirthDate)  : undefined;
              
            this.Gender = odataObject.Gender;
              
            this.Nationality = odataObject.Nationality;
              
            this.CountryOfResidence = odataObject.CountryOfResidence;
              
            this.PhoneNumber = odataObject.PhoneNumber;
              
            this.ShopperIdentityDocumentType = odataObject.ShopperIdentityDocumentType;
              
            this.ShopperIdentityDocumentNumber = odataObject.ShopperIdentityDocumentNumber;
              
            this.ShopperIdentityDocumentExpirationDate = (odataObject.ShopperIdentityDocumentExpirationDate instanceof Date) ? odataObject.ShopperIdentityDocumentExpirationDate
                : (odataObject.ShopperIdentityDocumentExpirationDate != null) ? DateExtensions.convertStringToDateObject(odataObject.ShopperIdentityDocumentExpirationDate)  : undefined;
              
            this.ShopperIdentityDocumentIssuedBy = odataObject.ShopperIdentityDocumentIssuedBy;
              
            this.TaxRefundCode = odataObject.TaxRefundCode;
              
            this.Channel = (odataObject.Channel != null) ? parseInt(odataObject.Channel, 10) : undefined;
              
            this.DataAreaId = odataObject.DataAreaId;
              
            this.Recid = (odataObject.Recid != null) ? parseInt(odataObject.Recid, 10) : undefined;
              
            this.TransactionId = odataObject.TransactionId;
              
            this.Status = odataObject.Status;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * StaffDiscount entity class.
   */
  export class StaffDiscount {
      public Status: string;
      public DiscountCode: string;
      public DiscountCustomer: string;
      public DiscountBalance: number;
      public EmployeeName: string;
      public EmployeeId: string;
      public BusinessUnit: string;
      public LastPurchaseDate: Date;
      public LastPurchaseAmount: number;
      public Message: string;
      public AffiliationName: string;
      public Id: number;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Status = odataObject.Status;
              
            this.DiscountCode = odataObject.DiscountCode;
              
            this.DiscountCustomer = odataObject.DiscountCustomer;
              
            this.DiscountBalance = (odataObject.DiscountBalance != null) ? parseFloat(odataObject.DiscountBalance) : undefined;
              
            this.EmployeeName = odataObject.EmployeeName;
              
            this.EmployeeId = odataObject.EmployeeId;
              
            this.BusinessUnit = odataObject.BusinessUnit;
              
            this.LastPurchaseDate = (odataObject.LastPurchaseDate instanceof Date) ? odataObject.LastPurchaseDate
                : (odataObject.LastPurchaseDate != null) ? DateExtensions.convertStringToDateObject(odataObject.LastPurchaseDate)  : undefined;
              
            this.LastPurchaseAmount = (odataObject.LastPurchaseAmount != null) ? parseFloat(odataObject.LastPurchaseAmount) : undefined;
              
            this.Message = odataObject.Message;
              
            this.AffiliationName = odataObject.AffiliationName;
              
            this.Id = (odataObject.Id != null) ? parseInt(odataObject.Id, 10) : undefined;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * ValidateLoyaltyCustomerOtpResponse entity class.
   */
  export class ValidateLoyaltyCustomerOtpResponse {
      public Valid: boolean;
      public Message: string;
      public AffiliationName: string;
      public Affiliation: ProxyEntities.Affiliation[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Valid = odataObject.Valid;
              
            this.Message = odataObject.Message;
              
            this.AffiliationName = odataObject.AffiliationName;
              
        this.Affiliation = undefined;
        if (odataObject.Affiliation) {
        this.Affiliation = [];
        for (var i = 0; i < odataObject.Affiliation.length; i++) {
        if (odataObject.Affiliation[i] != null) {
        if (odataObject.Affiliation[i]['@odata.type'] != null) {
        var className: string = odataObject.Affiliation[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.Affiliation[i] = new ProxyEntities[className](odataObject.Affiliation[i])
        } else {
        this.Affiliation[i] = new ProxyEntities.AffiliationClass(odataObject.Affiliation[i]);
        }
                    } else {
        this.Affiliation[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * InternationalCustomerCheckResponse entity class.
   */
  export class InternationalCustomerCheckResponse {
      public IsInternationalCustomer: boolean;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.IsInternationalCustomer = odataObject.IsInternationalCustomer;
              
      }
  }

  /**
   * CashHandOverLines entity class.
   */
  export class CashHandOverLines {
      public CashHandOverID: string;
      public Channel: number;
      public LineNum: number;
      public AmountTendered: number;
      public Denomination: number;
      public DenominationQty: number;
      public DataAreaId: string;
      public Store: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.CashHandOverID = odataObject.CashHandOverID;
              
            this.Channel = odataObject.Channel;
              
            this.LineNum = odataObject.LineNum;
              
            this.AmountTendered = (odataObject.AmountTendered != null) ? parseFloat(odataObject.AmountTendered) : undefined;
              
            this.Denomination = (odataObject.Denomination != null) ? parseFloat(odataObject.Denomination) : undefined;
              
            this.DenominationQty = odataObject.DenominationQty;
              
            this.DataAreaId = odataObject.DataAreaId;
              
            this.Store = odataObject.Store;
              
      }
  }

  /**
   * CashHandOverHeader entity class.
   */
  export class CashHandOverHeader {
      public Terminal: string;
      public BusinessDate: Date;
      public Staff: string;
      public Currency: string;
      public Store: string;
      public TransDate: Date;
      public TransTime: Date;
      public Shift: string;
      public ShiftDate: Date;
      public PosCurrency: string;
      public AmountTendered: number;
      public CashierOut: string;
      public CashierIn: string;
      public Tendertype: string;
      public Remarks: string;
      public Dataareaid: string;
      public DenominationLines: Entities.CashHandOverLines[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Terminal = odataObject.Terminal;
              
            this.BusinessDate = (odataObject.BusinessDate instanceof Date) ? odataObject.BusinessDate
                : (odataObject.BusinessDate != null) ? DateExtensions.convertStringToDateObject(odataObject.BusinessDate)  : undefined;
              
            this.Staff = odataObject.Staff;
              
            this.Currency = odataObject.Currency;
              
            this.Store = odataObject.Store;
              
            this.TransDate = (odataObject.TransDate instanceof Date) ? odataObject.TransDate
                : (odataObject.TransDate != null) ? DateExtensions.convertStringToDateObject(odataObject.TransDate)  : undefined;
              
            this.TransTime = (odataObject.TransTime instanceof Date) ? odataObject.TransTime
                : (odataObject.TransTime != null) ? DateExtensions.convertStringToDateObject(odataObject.TransTime)  : undefined;
              
            this.Shift = odataObject.Shift;
              
            this.ShiftDate = (odataObject.ShiftDate instanceof Date) ? odataObject.ShiftDate
                : (odataObject.ShiftDate != null) ? DateExtensions.convertStringToDateObject(odataObject.ShiftDate)  : undefined;
              
            this.PosCurrency = odataObject.PosCurrency;
              
            this.AmountTendered = (odataObject.AmountTendered != null) ? parseFloat(odataObject.AmountTendered) : undefined;
              
            this.CashierOut = odataObject.CashierOut;
              
            this.CashierIn = odataObject.CashierIn;
              
            this.Tendertype = odataObject.Tendertype;
              
            this.Remarks = odataObject.Remarks;
              
            this.Dataareaid = odataObject.Dataareaid;
              
        this.DenominationLines = undefined;
        if (odataObject.DenominationLines) {
        this.DenominationLines = [];
        for (var i = 0; i < odataObject.DenominationLines.length; i++) {
        if (odataObject.DenominationLines[i] != null) {
        if (odataObject.DenominationLines[i]['@odata.type'] != null) {
        var className: string = odataObject.DenominationLines[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.DenominationLines[i] = new ProxyEntities[className](odataObject.DenominationLines[i])
        } else {
        this.DenominationLines[i] = new Entities.CashHandOverLines(odataObject.DenominationLines[i]);
        }
                    } else {
        this.DenominationLines[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * PaymentMethod entity class.
   */
  export class PaymentMethod {
      public PaymentCode: number;
      public PaymentName: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.PaymentCode = odataObject.PaymentCode;
              
            this.PaymentName = odataObject.PaymentName;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * CashDenominations entity class.
   */
  export class CashDenominations {
      public DenominationValue: number;
      public DenominationName: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.DenominationValue = (odataObject.DenominationValue != null) ? parseFloat(odataObject.DenominationValue) : undefined;
              
            this.DenominationName = odataObject.DenominationName;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * ValidateCashierResponse entity class.
   */
  export class ValidateCashierResponse {
      public Status: boolean;
      public Message: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Status = odataObject.Status;
              
            this.Message = odataObject.Message;
              
      }
  }

  /**
   * InsertCashHandOverDetailsResponse entity class.
   */
  export class InsertCashHandOverDetailsResponse {
      public Message: string;
      public Status: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Message = odataObject.Message;
              
            this.Status = odataObject.Status;
              
      }
  }

  /**
   * GetRecepitPrintDetailsResponse entity class.
   */
  export class GetRecepitPrintDetailsResponse {
      public HeaderDetails: string;
      public LinesDetails: string;
      public FooterDetails: string;
      public PrinterName: string;
      public PrinterType: string;
      public Terminal: string;
      public HardwareProfileId: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.HeaderDetails = odataObject.HeaderDetails;
              
            this.LinesDetails = odataObject.LinesDetails;
              
            this.FooterDetails = odataObject.FooterDetails;
              
            this.PrinterName = odataObject.PrinterName;
              
            this.PrinterType = odataObject.PrinterType;
              
            this.Terminal = odataObject.Terminal;
              
            this.HardwareProfileId = odataObject.HardwareProfileId;
              
      }
  }

  /**
   * CountryRegion entity class.
   */
  export class CountryRegion {
      public CountryRegionId: string;
      public Isocode: string;
      public LongName: string;
      public ShortName: string;
      public LanguageId: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.CountryRegionId = odataObject.CountryRegionId;
              
            this.Isocode = odataObject.Isocode;
              
            this.LongName = odataObject.LongName;
              
            this.ShortName = odataObject.ShortName;
              
            this.LanguageId = odataObject.LanguageId;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * MarketingChannel entity class.
   */
  export class MarketingChannel {
      public Description: string;
      public TypeId: string;
      public DataAreaId: string;
      public RecVersion: string;
      public RecId: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Description = odataObject.Description;
              
            this.TypeId = odataObject.TypeId;
              
            this.DataAreaId = odataObject.DataAreaId;
              
            this.RecVersion = odataObject.RecVersion;
              
            this.RecId = odataObject.RecId;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * GenderOption entity class.
   */
  export class GenderOption {
      public Text: string;
      public Value: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Text = odataObject.Text;
              
            this.Value = odataObject.Value;
              
      }
  }

  /**
   * CustomerAddressModel entity class.
   */
  export class CustomerAddressModel {
      public CITY: string;
      public COUNTY: string;
      public STATE: string;
      public STREET: string;
      public ADDRESS: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.CITY = odataObject.CITY;
              
            this.COUNTY = odataObject.COUNTY;
              
            this.STATE = odataObject.STATE;
              
            this.STREET = odataObject.STREET;
              
            this.ADDRESS = odataObject.ADDRESS;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * ItemNameRequest entity class.
   */
  export class ItemNameRequest {
      public listItems: number[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.listItems = undefined;
        if (odataObject.listItems) {
        this.listItems = [];
        for (var i = 0; i < odataObject.listItems.length; i++) {
        if (odataObject.listItems[i] != null) {
            this.listItems[i] = 
                parseInt(odataObject.listItems[i], 10);
                            } else {
        this.listItems[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * ItemNamesArabic entity class.
   */
  export class ItemNamesArabic {
      public ProductId: number;
      public Name: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.ProductId = (odataObject.ProductId != null) ? parseInt(odataObject.ProductId, 10) : undefined;
              
            this.Name = odataObject.Name;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * CustomerAdditionalInfomation entity class.
   */
  export class CustomerAdditionalInfomation {
      public AccountNumber: string;
      public DateOfBirth: Date;
      public Gender: number;
      public Nationality: string;
      public City: string;
      public MarketingChannel: string;
      public TrnNumber: string;
      public PromotionSms: number;
      public LoyaltyPromotion: number;
      public InternationalLoyaltyPromotion: number;
      public PhonePrefix: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.AccountNumber = odataObject.AccountNumber;
              
            this.DateOfBirth = (odataObject.DateOfBirth instanceof Date) ? odataObject.DateOfBirth
                : (odataObject.DateOfBirth != null) ? DateExtensions.convertStringToDateObject(odataObject.DateOfBirth)  : undefined;
              
            this.Gender = odataObject.Gender;
              
            this.Nationality = odataObject.Nationality;
              
            this.City = odataObject.City;
              
            this.MarketingChannel = odataObject.MarketingChannel;
              
            this.TrnNumber = odataObject.TrnNumber;
              
            this.PromotionSms = odataObject.PromotionSms;
              
            this.LoyaltyPromotion = odataObject.LoyaltyPromotion;
              
            this.InternationalLoyaltyPromotion = odataObject.InternationalLoyaltyPromotion;
              
            this.PhonePrefix = odataObject.PhonePrefix;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * CountryCode entity class.
   */
  export class CountryCode {
      public CountryRegionId: string;
      public MobileCountryCode: number;
      public MobileNumberLength: number;
      public ShortName: string;
      public LongName: string;
      public LanguageId: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.CountryRegionId = odataObject.CountryRegionId;
              
            this.MobileCountryCode = odataObject.MobileCountryCode;
              
            this.MobileNumberLength = odataObject.MobileNumberLength;
              
            this.ShortName = odataObject.ShortName;
              
            this.LongName = odataObject.LongName;
              
            this.LanguageId = odataObject.LanguageId;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * LoyaltyPaymentOtp entity class.
   */
  export class LoyaltyPaymentOtp {
      public Id: number;
      public TransactionId: string;
      public CustomerId: string;
      public LoyaltyCardId: string;
      public AmountPaid: number;
      public Otp: string;
      public TerminalId: string;
      public StoreId: string;
      public DataAreaId: string;
      public CreatedDate: Date;
      public CreatedStaff: string;
      public OtpValidated: boolean;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Id = (odataObject.Id != null) ? parseInt(odataObject.Id, 10) : undefined;
              
            this.TransactionId = odataObject.TransactionId;
              
            this.CustomerId = odataObject.CustomerId;
              
            this.LoyaltyCardId = odataObject.LoyaltyCardId;
              
            this.AmountPaid = (odataObject.AmountPaid != null) ? parseFloat(odataObject.AmountPaid) : undefined;
              
            this.Otp = odataObject.Otp;
              
            this.TerminalId = odataObject.TerminalId;
              
            this.StoreId = odataObject.StoreId;
              
            this.DataAreaId = odataObject.DataAreaId;
              
            this.CreatedDate = (odataObject.CreatedDate instanceof Date) ? odataObject.CreatedDate
                : (odataObject.CreatedDate != null) ? DateExtensions.convertStringToDateObject(odataObject.CreatedDate)  : undefined;
              
            this.CreatedStaff = odataObject.CreatedStaff;
              
            this.OtpValidated = odataObject.OtpValidated;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * ItemName entity class.
   */
  export class ItemName {
      public ProductId: number;
      public Name: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.ProductId = (odataObject.ProductId != null) ? parseInt(odataObject.ProductId, 10) : undefined;
              
            this.Name = odataObject.Name;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * QrCodeModel entity class.
   */
  export class QrCodeModel {
      public ReplicationCounterFromOrgin: string;
      public TransactionId: string;
      public Store: string;
      public Terminal: string;
      public DATAAREAID: string;
      public QRCODE: string;
      public RECEIPTID: string;
      public TRANSDATE: Date;
      public STATUS: number;
      public ERRORMESSAGE: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.ReplicationCounterFromOrgin = odataObject.ReplicationCounterFromOrgin;
              
            this.TransactionId = odataObject.TransactionId;
              
            this.Store = odataObject.Store;
              
            this.Terminal = odataObject.Terminal;
              
            this.DATAAREAID = odataObject.DATAAREAID;
              
            this.QRCODE = odataObject.QRCODE;
              
            this.RECEIPTID = odataObject.RECEIPTID;
              
            this.TRANSDATE = (odataObject.TRANSDATE instanceof Date) ? odataObject.TRANSDATE
                : (odataObject.TRANSDATE != null) ? DateExtensions.convertStringToDateObject(odataObject.TRANSDATE)  : undefined;
              
            this.STATUS = odataObject.STATUS;
              
            this.ERRORMESSAGE = odataObject.ERRORMESSAGE;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * GetCountryRegionsDataResponse entity class.
   */
  export class GetCountryRegionsDataResponse {
      public CountryRegions: Entities.CountryRegion[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.CountryRegions = undefined;
        if (odataObject.CountryRegions) {
        this.CountryRegions = [];
        for (var i = 0; i < odataObject.CountryRegions.length; i++) {
        if (odataObject.CountryRegions[i] != null) {
        if (odataObject.CountryRegions[i]['@odata.type'] != null) {
        var className: string = odataObject.CountryRegions[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.CountryRegions[i] = new ProxyEntities[className](odataObject.CountryRegions[i])
        } else {
        this.CountryRegions[i] = new Entities.CountryRegion(odataObject.CountryRegions[i]);
        }
                    } else {
        this.CountryRegions[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * GetAddressCityDataResponse entity class.
   */
  export class GetAddressCityDataResponse {
      public CityInfos: ProxyEntities.CityInfo[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.CityInfos = undefined;
        if (odataObject.CityInfos) {
        this.CityInfos = [];
        for (var i = 0; i < odataObject.CityInfos.length; i++) {
        if (odataObject.CityInfos[i] != null) {
        if (odataObject.CityInfos[i]['@odata.type'] != null) {
        var className: string = odataObject.CityInfos[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.CityInfos[i] = new ProxyEntities[className](odataObject.CityInfos[i])
        } else {
        this.CityInfos[i] = new ProxyEntities.CityInfoClass(odataObject.CityInfos[i]);
        }
                    } else {
        this.CityInfos[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * GetMarketingChannelInformationResponse entity class.
   */
  export class GetMarketingChannelInformationResponse {
      public MarketingChannels: Entities.MarketingChannel[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.MarketingChannels = undefined;
        if (odataObject.MarketingChannels) {
        this.MarketingChannels = [];
        for (var i = 0; i < odataObject.MarketingChannels.length; i++) {
        if (odataObject.MarketingChannels[i] != null) {
        if (odataObject.MarketingChannels[i]['@odata.type'] != null) {
        var className: string = odataObject.MarketingChannels[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.MarketingChannels[i] = new ProxyEntities[className](odataObject.MarketingChannels[i])
        } else {
        this.MarketingChannels[i] = new Entities.MarketingChannel(odataObject.MarketingChannels[i]);
        }
                    } else {
        this.MarketingChannels[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * GetGenderDetailsResponse entity class.
   */
  export class GetGenderDetailsResponse {
      public GenderOptions: Entities.GenderOption[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.GenderOptions = undefined;
        if (odataObject.GenderOptions) {
        this.GenderOptions = [];
        for (var i = 0; i < odataObject.GenderOptions.length; i++) {
        if (odataObject.GenderOptions[i] != null) {
        if (odataObject.GenderOptions[i]['@odata.type'] != null) {
        var className: string = odataObject.GenderOptions[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.GenderOptions[i] = new ProxyEntities[className](odataObject.GenderOptions[i])
        } else {
        this.GenderOptions[i] = new Entities.GenderOption(odataObject.GenderOptions[i]);
        }
                    } else {
        this.GenderOptions[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * GetCustomerAddressResponse entity class.
   */
  export class GetCustomerAddressResponse {
      public CustomerAddress: Entities.CustomerAddressModel[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.CustomerAddress = undefined;
        if (odataObject.CustomerAddress) {
        this.CustomerAddress = [];
        for (var i = 0; i < odataObject.CustomerAddress.length; i++) {
        if (odataObject.CustomerAddress[i] != null) {
        if (odataObject.CustomerAddress[i]['@odata.type'] != null) {
        var className: string = odataObject.CustomerAddress[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.CustomerAddress[i] = new ProxyEntities[className](odataObject.CustomerAddress[i])
        } else {
        this.CustomerAddress[i] = new Entities.CustomerAddressModel(odataObject.CustomerAddress[i]);
        }
                    } else {
        this.CustomerAddress[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * GetCustomersAdditionalInformationResponse entity class.
   */
  export class GetCustomersAdditionalInformationResponse {
      public CustAddInfos: Entities.CustomerAdditionalInfomation[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.CustAddInfos = undefined;
        if (odataObject.CustAddInfos) {
        this.CustAddInfos = [];
        for (var i = 0; i < odataObject.CustAddInfos.length; i++) {
        if (odataObject.CustAddInfos[i] != null) {
        if (odataObject.CustAddInfos[i]['@odata.type'] != null) {
        var className: string = odataObject.CustAddInfos[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.CustAddInfos[i] = new ProxyEntities[className](odataObject.CustAddInfos[i])
        } else {
        this.CustAddInfos[i] = new Entities.CustomerAdditionalInfomation(odataObject.CustAddInfos[i]);
        }
                    } else {
        this.CustAddInfos[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * GetCustomerAdditionalInformationResponse entity class.
   */
  export class GetCustomerAdditionalInformationResponse {
      public CustAdditionalInfo: Entities.CustomerAdditionalInfomation;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        if (odataObject.CustAdditionalInfo == null) {
        this.CustAdditionalInfo = undefined;
        } else if (odataObject.CustAdditionalInfo['@odata.type'] == null) {
        this.CustAdditionalInfo = new Entities.CustomerAdditionalInfomation(odataObject.CustAdditionalInfo);
        } else {
        var className: string = odataObject.CustAdditionalInfo['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.CustAdditionalInfo = new ProxyEntities[className](odataObject.CustAdditionalInfo)
        }

      
      }
  }

  /**
   * GetMobileNumberCountryCodesResponse entity class.
   */
  export class GetMobileNumberCountryCodesResponse {
      public CountryCode: Entities.CountryCode[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.CountryCode = undefined;
        if (odataObject.CountryCode) {
        this.CountryCode = [];
        for (var i = 0; i < odataObject.CountryCode.length; i++) {
        if (odataObject.CountryCode[i] != null) {
        if (odataObject.CountryCode[i]['@odata.type'] != null) {
        var className: string = odataObject.CountryCode[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.CountryCode[i] = new ProxyEntities[className](odataObject.CountryCode[i])
        } else {
        this.CountryCode[i] = new Entities.CountryCode(odataObject.CountryCode[i]);
        }
                    } else {
        this.CountryCode[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * OutboundInventoryBatchLine entity class.
   */
  export class OutboundInventoryBatchLine {
      public RecId: number;
      public DocumentId: string;
      public LineId: string;
      public ProductId: number;
      public BatchId: string;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.RecId = (odataObject.RecId != null) ? parseInt(odataObject.RecId, 10) : undefined;
              
            this.DocumentId = odataObject.DocumentId;
              
            this.LineId = odataObject.LineId;
              
            this.ProductId = (odataObject.ProductId != null) ? parseInt(odataObject.ProductId, 10) : undefined;
              
            this.BatchId = odataObject.BatchId;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * Batch entity class.
   */
  export class Batch {
      public BatchId: string;
      public ExpDate: Date;
      public ItemId: string;
      public Id: number;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.BatchId = odataObject.BatchId;
              
            this.ExpDate = (odataObject.ExpDate instanceof Date) ? odataObject.ExpDate
                : (odataObject.ExpDate != null) ? DateExtensions.convertStringToDateObject(odataObject.ExpDate)  : undefined;
              
            this.ItemId = odataObject.ItemId;
              
            this.Id = (odataObject.Id != null) ? parseInt(odataObject.Id, 10) : undefined;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * ItemWiseBatch entity class.
   */
  export class ItemWiseBatch {
      public ItemId: string;
      public BatchEnabled: boolean;
      public Batches: Entities.Batch[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.ItemId = odataObject.ItemId;
              
            this.BatchEnabled = odataObject.BatchEnabled;
              
        this.Batches = undefined;
        if (odataObject.Batches) {
        this.Batches = [];
        for (var i = 0; i < odataObject.Batches.length; i++) {
        if (odataObject.Batches[i] != null) {
        if (odataObject.Batches[i]['@odata.type'] != null) {
        var className: string = odataObject.Batches[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.Batches[i] = new ProxyEntities[className](odataObject.Batches[i])
        } else {
        this.Batches[i] = new Entities.Batch(odataObject.Batches[i]);
        }
                    } else {
        this.Batches[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * SaveOutBoundInventoryBatchesServiceResponse entity class.
   */
  export class SaveOutBoundInventoryBatchesServiceResponse {
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
      }
  }

  /**
   * GetCustomerLoyaltyCardResponse entity class.
   */
  export class GetCustomerLoyaltyCardResponse {
      public LoyaltyCard: ProxyEntities.LoyaltyCard[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.LoyaltyCard = undefined;
        if (odataObject.LoyaltyCard) {
        this.LoyaltyCard = [];
        for (var i = 0; i < odataObject.LoyaltyCard.length; i++) {
        if (odataObject.LoyaltyCard[i] != null) {
        if (odataObject.LoyaltyCard[i]['@odata.type'] != null) {
        var className: string = odataObject.LoyaltyCard[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.LoyaltyCard[i] = new ProxyEntities[className](odataObject.LoyaltyCard[i])
        } else {
        this.LoyaltyCard[i] = new ProxyEntities.LoyaltyCardClass(odataObject.LoyaltyCard[i]);
        }
                    } else {
        this.LoyaltyCard[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * UpdateLoyaltyOtpUsedDataResponse entity class.
   */
  export class UpdateLoyaltyOtpUsedDataResponse {
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
      }
  }

  /**
   * NullResponse entity class.
   */
  export class NullResponse {
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
      }
  }

  /**
   * ValidateLoyaltyPaymentOtpResponse entity class.
   */
  export class ValidateLoyaltyPaymentOtpResponse {
      public Validated: boolean;
      public Message: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Validated = odataObject.Validated;
              
            this.Message = odataObject.Message;
              
      }
  }

  /**
   * Search entity class.
   */
  export class Search {
      public Value: string;
      public Regex: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Value = odataObject.Value;
              
            this.Regex = odataObject.Regex;
              
      }
  }

  /**
   * Column entity class.
   */
  export class Column {
      public Data: string;
      public Name: string;
      public Searchable: boolean;
      public Orderable: boolean;
      public Search: Entities.Search;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Data = odataObject.Data;
              
            this.Name = odataObject.Name;
              
            this.Searchable = odataObject.Searchable;
              
            this.Orderable = odataObject.Orderable;
              
        if (odataObject.Search == null) {
        this.Search = undefined;
        } else if (odataObject.Search['@odata.type'] == null) {
        this.Search = new Entities.Search(odataObject.Search);
        } else {
        var className: string = odataObject.Search['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.Search = new ProxyEntities[className](odataObject.Search)
        }

      
      }
  }

  /**
   * Order entity class.
   */
  export class Order {
      public Column: number;
      public Dir: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Column = odataObject.Column;
              
            this.Dir = odataObject.Dir;
              
      }
  }

  /**
   * DataTableModel entity class.
   */
  export class DataTableModel {
      public Draw: number;
      public Start: number;
      public Length: number;
      public Columns: Entities.Column[];
      public Search: Entities.Search;
      public Order: Entities.Order[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Draw = odataObject.Draw;
              
            this.Start = odataObject.Start;
              
            this.Length = odataObject.Length;
              
        this.Columns = undefined;
        if (odataObject.Columns) {
        this.Columns = [];
        for (var i = 0; i < odataObject.Columns.length; i++) {
        if (odataObject.Columns[i] != null) {
        if (odataObject.Columns[i]['@odata.type'] != null) {
        var className: string = odataObject.Columns[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.Columns[i] = new ProxyEntities[className](odataObject.Columns[i])
        } else {
        this.Columns[i] = new Entities.Column(odataObject.Columns[i]);
        }
                    } else {
        this.Columns[i] = undefined;
        }
        }
        }
      
        if (odataObject.Search == null) {
        this.Search = undefined;
        } else if (odataObject.Search['@odata.type'] == null) {
        this.Search = new Entities.Search(odataObject.Search);
        } else {
        var className: string = odataObject.Search['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.Search = new ProxyEntities[className](odataObject.Search)
        }

      
        this.Order = undefined;
        if (odataObject.Order) {
        this.Order = [];
        for (var i = 0; i < odataObject.Order.length; i++) {
        if (odataObject.Order[i] != null) {
        if (odataObject.Order[i]['@odata.type'] != null) {
        var className: string = odataObject.Order[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.Order[i] = new ProxyEntities[className](odataObject.Order[i])
        } else {
        this.Order[i] = new Entities.Order(odataObject.Order[i]);
        }
                    } else {
        this.Order[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * LoyaltyCustomerDiscountOtp entity class.
   */
  export class LoyaltyCustomerDiscountOtp {
      public Id: number;
      public CustomerId: string;
      public Otp: string;
      public OtpUsed: boolean;
      public CreatedStore: string;
      public CreatedTerminal: string;
      public CreatedStaff: string;
      public AffiliationCode: string;
      public Response: string;
      public SmsSend: boolean;
      public UpdatedInBackOffice: boolean;
      public ExtensionProperties: ProxyEntities.CommerceProperty[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Id = (odataObject.Id != null) ? parseInt(odataObject.Id, 10) : undefined;
              
            this.CustomerId = odataObject.CustomerId;
              
            this.Otp = odataObject.Otp;
              
            this.OtpUsed = odataObject.OtpUsed;
              
            this.CreatedStore = odataObject.CreatedStore;
              
            this.CreatedTerminal = odataObject.CreatedTerminal;
              
            this.CreatedStaff = odataObject.CreatedStaff;
              
            this.AffiliationCode = odataObject.AffiliationCode;
              
            this.Response = odataObject.Response;
              
            this.SmsSend = odataObject.SmsSend;
              
            this.UpdatedInBackOffice = odataObject.UpdatedInBackOffice;
              
        this.ExtensionProperties = undefined;
        if (odataObject.ExtensionProperties) {
        this.ExtensionProperties = [];
        for (var i = 0; i < odataObject.ExtensionProperties.length; i++) {
        if (odataObject.ExtensionProperties[i] != null) {
        if (odataObject.ExtensionProperties[i]['@odata.type'] != null) {
        var className: string = odataObject.ExtensionProperties[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ExtensionProperties[i] = new ProxyEntities[className](odataObject.ExtensionProperties[i])
        } else {
        this.ExtensionProperties[i] = new ProxyEntities.CommercePropertyClass(odataObject.ExtensionProperties[i]);
        }
                    } else {
        this.ExtensionProperties[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * SearchLoyaltyCustomerDiscountOtpResponse entity class.
   */
  export class SearchLoyaltyCustomerDiscountOtpResponse {
      public LoyaltyCustomerDiscountOtps: Entities.LoyaltyCustomerDiscountOtp[];
      public TotalCount: number;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.LoyaltyCustomerDiscountOtps = undefined;
        if (odataObject.LoyaltyCustomerDiscountOtps) {
        this.LoyaltyCustomerDiscountOtps = [];
        for (var i = 0; i < odataObject.LoyaltyCustomerDiscountOtps.length; i++) {
        if (odataObject.LoyaltyCustomerDiscountOtps[i] != null) {
        if (odataObject.LoyaltyCustomerDiscountOtps[i]['@odata.type'] != null) {
        var className: string = odataObject.LoyaltyCustomerDiscountOtps[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.LoyaltyCustomerDiscountOtps[i] = new ProxyEntities[className](odataObject.LoyaltyCustomerDiscountOtps[i])
        } else {
        this.LoyaltyCustomerDiscountOtps[i] = new Entities.LoyaltyCustomerDiscountOtp(odataObject.LoyaltyCustomerDiscountOtps[i]);
        }
                    } else {
        this.LoyaltyCustomerDiscountOtps[i] = undefined;
        }
        }
        }
      
            this.TotalCount = (odataObject.TotalCount != null) ? parseInt(odataObject.TotalCount, 10) : undefined;
              
      }
  }

  /**
   * SearchLoyaltyPaymentOtpResponse entity class.
   */
  export class SearchLoyaltyPaymentOtpResponse {
      public LoyaltyPaymentOtps: Entities.LoyaltyPaymentOtp[];
      public TotalRecords: number;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.LoyaltyPaymentOtps = undefined;
        if (odataObject.LoyaltyPaymentOtps) {
        this.LoyaltyPaymentOtps = [];
        for (var i = 0; i < odataObject.LoyaltyPaymentOtps.length; i++) {
        if (odataObject.LoyaltyPaymentOtps[i] != null) {
        if (odataObject.LoyaltyPaymentOtps[i]['@odata.type'] != null) {
        var className: string = odataObject.LoyaltyPaymentOtps[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.LoyaltyPaymentOtps[i] = new ProxyEntities[className](odataObject.LoyaltyPaymentOtps[i])
        } else {
        this.LoyaltyPaymentOtps[i] = new Entities.LoyaltyPaymentOtp(odataObject.LoyaltyPaymentOtps[i]);
        }
                    } else {
        this.LoyaltyPaymentOtps[i] = undefined;
        }
        }
        }
      
            this.TotalRecords = odataObject.TotalRecords;
              
      }
  }

  /**
   * CalculateLoyaltyAmountResponse entity class.
   */
  export class CalculateLoyaltyAmountResponse {
      public RoundedValue: number;
      public Message: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.RoundedValue = (odataObject.RoundedValue != null) ? parseFloat(odataObject.RoundedValue) : undefined;
              
            this.Message = odataObject.Message;
              
      }
  }

  /**
   * SavePlanetIntegrationDataResponse entity class.
   */
  export class SavePlanetIntegrationDataResponse {
      public Status: string;
      public Message: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Status = odataObject.Status;
              
            this.Message = odataObject.Message;
              
      }
  }

  /**
   * GetTaxFreeCodeResponse entity class.
   */
  export class GetTaxFreeCodeResponse {
      public TaxRefundCode: string;
      public HasTaxfreeCode: boolean;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.TaxRefundCode = odataObject.TaxRefundCode;
              
            this.HasTaxfreeCode = odataObject.HasTaxfreeCode;
              
      }
  }

  /**
   * UpdatePlanetIntegrationDataResponse entity class.
   */
  export class UpdatePlanetIntegrationDataResponse {
      public Message: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Message = odataObject.Message;
              
      }
  }

  /**
   * SendDataPlanetIntegrationResponse entity class.
   */
  export class SendDataPlanetIntegrationResponse {
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
      }
  }

  /**
   * CancelDataPlanetIntegrationResponse entity class.
   */
  export class CancelDataPlanetIntegrationResponse {
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
      }
  }

  /**
   * GetItemNameProductsDataResponse entity class.
   */
  export class GetItemNameProductsDataResponse {
      public ProductName: Entities.ItemName[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.ProductName = undefined;
        if (odataObject.ProductName) {
        this.ProductName = [];
        for (var i = 0; i < odataObject.ProductName.length; i++) {
        if (odataObject.ProductName[i] != null) {
        if (odataObject.ProductName[i]['@odata.type'] != null) {
        var className: string = odataObject.ProductName[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.ProductName[i] = new ProxyEntities[className](odataObject.ProductName[i])
        } else {
        this.ProductName[i] = new Entities.ItemName(odataObject.ProductName[i]);
        }
                    } else {
        this.ProductName[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * CustomerCountryResponse entity class.
   */
  export class CustomerCountryResponse {
      public Country: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Country = odataObject.Country;
              
      }
  }

  /**
   * GetCustomerTRNResponse entity class.
   */
  export class GetCustomerTRNResponse {
      public CustTrnNumber: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.CustTrnNumber = odataObject.CustTrnNumber;
              
      }
  }

  /**
   * GetA4HeaderResponse entity class.
   */
  export class GetA4HeaderResponse {
      public Header: string[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
        this.Header = undefined;
        if (odataObject.Header) {
        this.Header = [];
        for (var i = 0; i < odataObject.Header.length; i++) {
        if (odataObject.Header[i] != null) {
            this.Header[i] = 
                odataObject.Header[i];
                            } else {
        this.Header[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * CalculateCartThresholdVoucherResponse entity class.
   */
  export class CalculateCartThresholdVoucherResponse {
      public HasVoucher: boolean;
      public VoucherAmount: number;
      public Receipts: ProxyEntities.Receipt[];
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.HasVoucher = odataObject.HasVoucher;
              
            this.VoucherAmount = (odataObject.VoucherAmount != null) ? parseFloat(odataObject.VoucherAmount) : undefined;
              
        this.Receipts = undefined;
        if (odataObject.Receipts) {
        this.Receipts = [];
        for (var i = 0; i < odataObject.Receipts.length; i++) {
        if (odataObject.Receipts[i] != null) {
        if (odataObject.Receipts[i]['@odata.type'] != null) {
        var className: string = odataObject.Receipts[i]['@odata.type'];
        className = className.substr(className.lastIndexOf('.') + 1).concat("Class");
        // @ts-ignore
        this.Receipts[i] = new ProxyEntities[className](odataObject.Receipts[i])
        } else {
        this.Receipts[i] = new ProxyEntities.ReceiptClass(odataObject.Receipts[i]);
        }
                    } else {
        this.Receipts[i] = undefined;
        }
        }
        }
      
      }
  }

  /**
   * AddThresholdVoucherToCartResponse entity class.
   */
  export class AddThresholdVoucherToCartResponse {
      public Redeemed: boolean;
      public Message: string;
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
            this.Redeemed = odataObject.Redeemed;
              
            this.Message = odataObject.Message;
              
      }
  }

  /**
   * SendZatcaResponse entity class.
   */
  export class SendZatcaResponse {
      
      // Navigation properties names
      
      /**
       * Construct an object from odata response.
       * @param {any} odataObject The odata result object.
       */
      constructor(odataObject?: any) {
      odataObject = odataObject || {};
      }
  }

}
