using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
namespace API_WCF_Mobile
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IMobileApp" in both code and config file together.
    [ServiceContract]
    public interface IMobileApp
    {
        [OperationContract]
        [WebGet(
          UriTemplate = "Login?email={Email}&password={Password}",
          ResponseFormat = WebMessageFormat.Json
      )]
        Buyer Login(string Email, string Password);







        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "Profile/{BuyerId}/{Identity}")]
        Buyer Profile(string BuyerId, string Identity);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOneCar/{CarId}")]
        OneCar ViewOneCar(string CarId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewExternalSearch/{SearchTerm}")]
        OneCar ViewExternalSearch(string SearchTerm);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOneCarPictures/{CarId}")]
        List<CarPictures> ViewOneCarPictures(string CarId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOneCarFiles/{CarId}")]
        List<CarDocuments> ViewOneCarFiles(string CarId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllCars/{BuyerId}")]
        List<AllCars> ViewAllCars(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewAllCars/{BuyerId}")]
        List<AllCars> CustomerViewAllCars(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllCarsByLoadingPort/{BuyerId}/{LoadingPortId}")]
        List<AllCars> ViewAllCarsByLoadingPort(string BuyerId, string LoadingPortId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewAllCarsByLoadingPort/{BuyerId}/{LoadingPortId}")]
        List<AllCars> CustomerViewAllCarsByLoadingPort(string BuyerId, string LoadingPortId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllCarsByStatus/{BuyerId}/{CarStatusId}")]
        List<AllCars> ViewAllCarsByStatus(string BuyerId, string CarStatusId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewAllCarsByStatus/{BuyerId}/{CarStatusId}")]
        List<AllCars> CustomerViewAllCarsByStatus(string BuyerId, string CarStatusId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewLoadingPort")]
        List<LoadingPort> ViewLoadingPort();

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewCarStatus")]
        List<CarStatus> ViewCarStatus();

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewContainerStatus")]
        List<ContainerStatus> ViewContainerStatus();

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllContainers/{BuyerId}")]
        List<AllContainers> ViewAllContainers(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllContainersByLoadingPort/{BuyerId}/{LoadingPortId}")]
        List<AllContainers> ViewAllContainersByLoadingPort(string BuyerId, string LoadingPortId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllContainersByStatus/{BuyerId}/{ContainerStatusId}")]
        List<AllContainers> ViewAllContainersByStatus(string BuyerId, string ContainerStatusId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOneContainerPictures/{ConNum}")]
        List<ContainerPictures> ViewOneContainerPictures(string ConNum);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOneContainerFiles/{ConNum}")]
        List<ContainerDocuments> ViewOneContainerFiles(string ConNum);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOneContainerCars/{ConNum}/{BuyerId}")]
        List<ContainerCars> ViewOneContainerCars(string ConNum, string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOneContainer/{ConNumber}")]
        OneContainer ViewOneContainer(string ConNumber);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllInvoices/{BuyerId}")]
        List<AllInvoices> ViewAllInvoices(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewAllInvoices/{BuyerId}")]
        List<AllInvoices> CustomerViewAllInvoices(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllInvoiceType")]
        List<AllInvoiceType> ViewAllInvoiceType();

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllInvoicesByStatus/{BuyerId}/{StatusId}")]
        List<AllInvoices> ViewAllInvoicesByStatus(string BuyerId, string StatusId);
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllInvoicesById/{BuyerId}/{InvoiceNum}")]
        List<AllInvoices> ViewAllInvoicesById(string BuyerId, string InvoiceNum);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewAllInvoicesByStatus/{BuyerId}/{StatusId}")]
        List<AllInvoices> CustomerViewAllInvoicesByStatus(string BuyerId, string StatusId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewAllInvoicesById/{BuyerId}/{InvoiceNum}")]
        List<AllInvoices> CustomerViewAllInvoicesById(string BuyerId, string InvoiceNum);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewBillToInformation/{BuyerId}")]
        BillToInformation ViewBillToInformation(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewBillToInformation/{BuyerId}")]
        BillToInformation CustomerViewBillToInformation(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewBankInformation/{BuyerId}/{Identity}")]
        BankInformation ViewBankInformation(string BuyerId, string Identity);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOneInvoice/{RandomNumber}")]
        OneInvoice ViewOneInvoice(string RandomNumber);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewOneInvoice/{RandomNumber}")]
        OneInvoice CustomerViewOneInvoice(string RandomNumber);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOneInvoiceContainer/{RandomNumber}")]
        OneContainer ViewOneInvoiceContainer(string RandomNumber);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewOneInvoiceContainer/{RandomNumber}")]
        OneContainer CustomerViewOneInvoiceContainer(string RandomNumber);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOneInvoiceCar/{RandomNumber}")]
        List<OneInvoiceCar> ViewOneInvoiceCar(string RandomNumber);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewOneInvoiceCar/{RandomNumber}")]
        List<CustomerOneInvoiceCar> CustomerViewOneInvoiceCar(string RandomNumber);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewCustomerDashboard/{BuyerId}/{Identity}")]
        CustomerDashboard ViewCustomerDashboard(string BuyerId, string Identity);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOneAlert/{AlertId}")]
        Alert ViewOneAlert(string AlertId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllPayments/{BuyerId}")]
        List<AllPayments> ViewAllPayments(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllPaymentsTotal/{BuyerId}")]
        AllPaymentsTotal ViewAllPaymentsTotal(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewAllPaymentsTotal/{BuyerId}")]
        AllPaymentsTotal CustomerViewAllPaymentsTotal(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOnePayment/{PaymentNumber}")]
        AllPayments ViewOnePayment(string PaymentNumber);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewOnePayment/{PaymentId}")]
        AllPayments CustomerViewOnePayment(string PaymentId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOnePaymentInvoices/{PaymentId}")]
        List<OnePaymentInvoices> ViewOnePaymentInvoices(string PaymentId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewOnePaymentInvoices/{PaymentId}")]
        List<OnePaymentInvoices> CustomerViewOnePaymentInvoices(string PaymentId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "CustomerViewAllPayments/{BuyerId}")]
        List<AllPayments> CustomerViewAllPayments(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewRates/{BuyerId}")]
        List<Rates> ViewRates(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewCanadaRates/{BuyerId}")]
        List<Rates> ViewCanadaRates(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewChicagoRates/{BuyerId}")]
        List<Rates> ViewChicagoRates(string BuyerId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewTowingCharges")]
        List<TowingCharges> ViewTowingCharges();

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewCanadaTowingCharges")]
        List<TowingCharges> ViewCanadaTowingCharges();

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewChicagoTowingCharges")]
        List<TowingCharges> ViewChicagoTowingCharges();

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllAlert")]
        List<Alert> ViewAllAlert();

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "InsertAlert/{Name}")]
        void InsertAlert(string Name);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAllNews/")]
        List<News> ViewAllNews();

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewOneNews/{NewsId}")]
        News ViewOneNews(string NewsId);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "Encryptstring/{Name}")]
        string EncryptString(string Name);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "Decryptstring/{cipherText}")]
        string DecryptString(string cipherText);

        [OperationContract]
[WebGet(
    UriTemplate = "test/encrypt?text={text}",
    ResponseFormat = WebMessageFormat.Json
)]
string TestEncrypt(string text);

[OperationContract]
[WebGet(
    UriTemplate = "test/decrypt?text={text}",
    ResponseFormat = WebMessageFormat.Json
)]
string TestDecrypt(string text);





        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "ViewAppVersion")]
        AppVersion ViewAppVersion();
    }
    [DataContract]
    public class Buyer
    {
        [DataMember]
        public string BuyerId { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string Password { get; set; }
        [DataMember]
        public string Credit { get; set; }
        [DataMember]
        public string Phone { get; set; }
        [DataMember]
        public string Address { get; set; }
        [DataMember]
        public string Country { get; set; }
        [DataMember]
        public string Passport { get; set; }
        [DataMember]
        public string Contract { get; set; }
        [DataMember]
        public string Identity { get; set; }
        [DataMember]


        public string FinancialPass { get; set; }



        [DataMember]
        public bool MobileActive { get; set; }



        public Buyer(string BuyerId, string Name, string Email, string Password, string Credit, string Phone, string Address, string Country, string Passport, string Contract, string Identity, string FinancialPass, bool mobileActive)
        {
            this.BuyerId = BuyerId;
            this.Name = Name;
            this.Email = Email;
            this.Password = Password;
            this.Credit = Credit;
            this.Phone = Phone;
            this.Address = Address;
            this.Country = Country;
            this.Passport = Passport;
            this.Contract = Contract;
            this.Identity = Identity;
            this.FinancialPass = FinancialPass;
            this.MobileActive = mobileActive;
        }
    }
    [DataContract]
    public class AllCars
    {
        [DataMember]
        public string CarId { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Vin { get; set; }
        [DataMember]
        public string Lot { get; set; }
        [DataMember]
        public string Dispatch { get; set; }
        [DataMember]
        public string City { get; set; }
        [DataMember]
        public string Loading { get; set; }
        [DataMember]
        public string Title { get; set; }
        [DataMember]
        public string StatusName { get; set; }
        [DataMember]
        public string ImagePath { get; set; }
        public AllCars(string CarId, string Type, string Vin, string Lot, string Dispatch, string City, string Loading, string Title, string StatusName, string ImagePath)
        {
            this.CarId = CarId;
            this.Type = Type;
            this.Vin = Vin;
            this.Lot = Lot;
            this.Dispatch = Dispatch;
            this.City = City;
            this.Loading = Loading;
            this.Title = Title;
            this.StatusName = StatusName;
            this.ImagePath = ImagePath;
        }
    }
    [DataContract]
    public class OneCar
    {
        [DataMember]
        public string CarId { get; set; }
        [DataMember]
        public string CarName { get; set; }
        [DataMember]
        public string Auction { get; set; }
        [DataMember]
        public string TitleStatus { get; set; }
        [DataMember]
        public string AuctionLocation { get; set; }
        [DataMember]
        public string CarStatus { get; set; }
        [DataMember]
        public string VehicleType { get; set; }
        [DataMember]
        public string Year { get; set; }
        [DataMember]
        public string LOTNumber { get; set; }
        [DataMember]
        public string VIN { get; set; }
        [DataMember]
        public string Keys { get; set; }
        [DataMember]
        public string LateTitleFees { get; set; }
        [DataMember]
        public string TerminalStorageFees { get; set; }
        [DataMember]
        public string ExtraFees { get; set; }
        [DataMember]
        public string DispatchedDate { get; set; }
        [DataMember]
        public string PromisedPickupDate { get; set; }
        [DataMember]
        public string PromisedDelDate { get; set; }
        [DataMember]
        public string PlaceOfDelivery { get; set; }
        [DataMember]
        public string PortOfDischarge { get; set; }
        [DataMember]
        string ContainerNumber;
        [DataMember]
        string BookingNumber;
        [DataMember]
        string DepartureDate;
        [DataMember]
        string ArrivalDate;
        [DataMember]
        string ShippingLine;
        public OneCar(string CarId, string CarName, string Auction, string TitleStatus, string AuctionLocation, string CarStatus, string VehicleType, string Year, string LOTNumber, string VIN, string Keys,
            string LateTitleFees, string TerminalStorageFees, string ExtraFees, string DispatchedDate, string PromisedPickupDate, string PromisedDelDate, string PlaceOfDelivery, string PortOfDischarge, string ContainerNumber,
            string BookingNumber, string DepartureDate, string ArrivalDate, string ShippingLine)
        {
            this.CarId = CarId;
            this.CarName = CarName;
            this.Auction = Auction;
            this.TitleStatus = TitleStatus;
            this.AuctionLocation = AuctionLocation;
            this.CarStatus = CarStatus;
            this.VehicleType = VehicleType;
            this.Year = Year;
            this.LOTNumber = LOTNumber;
            this.Keys = Keys;
            this.VIN = VIN;
            this.LateTitleFees = LateTitleFees;
            this.ExtraFees = ExtraFees;
            this.TerminalStorageFees = TerminalStorageFees;
            this.DispatchedDate = DispatchedDate;
            this.PromisedDelDate = PromisedDelDate;
            this.PlaceOfDelivery = PlaceOfDelivery;
            this.PromisedPickupDate = PromisedPickupDate;
            this.PortOfDischarge = PortOfDischarge;
            this.ContainerNumber = ContainerNumber;
            this.BookingNumber = BookingNumber;
            this.ArrivalDate = ArrivalDate;
            this.DepartureDate = DepartureDate;
            this.ShippingLine = ShippingLine;
        }
    }
    [DataContract]
    public class LoadingPort
    {
        [DataMember]
        public string LoadingPortId { get; set; }
        [DataMember]
        public string LoadingPortName { get; set; }
        [DataMember]
        public string LoadingPortCost { get; set; }
        public LoadingPort(string LoadingPortId, string LoadingPortName, string LoadingPortCost)
        {
            this.LoadingPortId = LoadingPortId;
            this.LoadingPortName = LoadingPortName;
            this.LoadingPortCost = LoadingPortCost;
        }
    }
    [DataContract]
    public class CarStatus
    {
        [DataMember]
        public string CarStatusId { get; set; }
        [DataMember]
        public string CarStatusName { get; set; }
        public CarStatus(string CarStatusId, string CarStatusName)
        {
            this.CarStatusId = CarStatusId;
            this.CarStatusName = CarStatusName;
        }
    }
    [DataContract]
    public class AllInvoiceType
    {
        [DataMember]
        public string InvoiceTypeId { get; set; }
        [DataMember]
        public string InvoiceType { get; set; }
        public AllInvoiceType(string InvoiceTypeId, string InvoiceType)
        {
            this.InvoiceTypeId = InvoiceTypeId;
            this.InvoiceType = InvoiceType;
        }
    }
    [DataContract]
    public class ContainerStatus
    {
        [DataMember]
        public string ContainerStatusId { get; set; }
        [DataMember]
        public string ContainerStatusName { get; set; }
        public ContainerStatus(string ContainerStatusId, string ContainerStatusName)
        {
            this.ContainerStatusId = ContainerStatusId;
            this.ContainerStatusName = ContainerStatusName;
        }
    }
    [DataContract]
    public class AllContainers
    {
        [DataMember]
        public string BookingNumber { get; set; }
        [DataMember]
        public string ContainerNumber { get; set; }
        [DataMember]
        public string LoadingPort { get; set; }
        [DataMember]
        public string Destination { get; set; }
        [DataMember]
        public string DepartureDate { get; set; }
        [DataMember]
        public string ArrivalDate { get; set; }
        [DataMember]
        public string ContainerStatus { get; set; }
        public AllContainers(string BookingNumber, string ContainerNumber, string LoadingPort, string Destination, string DepartureDate, string ArrivalDate, string ContainerStatus)
        {
            this.ContainerNumber = ContainerNumber;
            this.Destination = Destination;
            this.LoadingPort = LoadingPort;
            this.ArrivalDate = ArrivalDate;
            this.ContainerStatus = ContainerStatus;
            this.BookingNumber = BookingNumber;
            this.DepartureDate = DepartureDate;
        }
    }
    [DataContract]
    public class OneContainer
    {
        [DataMember]
        public string ContainerNo { get; set; }
        [DataMember]
        public string Booking { get; set; }
        [DataMember]
        public string LoadingPort { get; set; }
        [DataMember]
        public string DestinationPort { get; set; }
        [DataMember]
        public string Departure { get; set; }
        [DataMember]
        public string Arrival { get; set; }
        [DataMember]
        public string CutOff { get; set; }
        [DataMember]
        public string ShippingLine { get; set; }
        [DataMember]
        public string ContainerStatus { get; set; }
        [DataMember]
        public string TelexRelease { get; set; }
        [DataMember]
        public string BLCopy { get; set; }
        [DataMember]
        public string Dock { get; set; }
        public OneContainer(string ContainerNo, string Booking, string LoadingPort, string DestinationPort, string Departure, string Arrival, string CutOff, string ShippingLine, string ContainerStatus,
            string TelexRelease, string BLCopy, string Dock)
        {
            this.ContainerNo = ContainerNo;
            this.Booking = Booking;
            this.ContainerStatus = ContainerStatus;
            this.TelexRelease = TelexRelease;
            this.BLCopy = BLCopy;
            this.Dock = Dock;
            this.LoadingPort = LoadingPort;
            this.DestinationPort = DestinationPort;
            this.Departure = Departure;
            this.Arrival = Arrival;
            this.CutOff = CutOff;
            this.ShippingLine = ShippingLine;
        }
    }
    [DataContract]
    public class CarPictures
    {
        [DataMember]
        public string PicId { get; set; }
        [DataMember]
        public string Pic { get; set; }
        public CarPictures(string PicId, string Pic)
        {
            this.PicId = PicId;
            this.Pic = Pic;
        }
    }
    [DataContract]
    public class CarDocuments
    {
        [DataMember]
        public string FileId { get; set; }
        [DataMember]
        public string FileName { get; set; }
        [DataMember]
        public string File { get; set; }
        public CarDocuments(string FileId, string FileName, string File)
        {
            this.FileId = FileId;
            this.FileName = FileName;
            this.File = File;
        }
    }
    [DataContract]
    public class ContainerPictures
    {
        [DataMember]
        public string PicId { get; set; }
        [DataMember]
        public string Pic { get; set; }
        public ContainerPictures(string PicId, string Pic)
        {
            this.PicId = PicId;
            this.Pic = Pic;
        }
    }
    [DataContract]
    public class ContainerDocuments
    {
        [DataMember]
        public string FileId { get; set; }
        [DataMember]
        public string FileName { get; set; }
        [DataMember]
        public string File { get; set; }
        public ContainerDocuments(string FileId, string FileName, string File)
        {
            this.FileId = FileId;
            this.FileName = FileName;
            this.File = File;
        }
    }
    [DataContract]
    public class ContainerCars
    {
        [DataMember]
        public string CarId { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Vin { get; set; }
        [DataMember]
        public string Lot { get; set; }
        [DataMember]
        public string ImagePath { get; set; }
        public ContainerCars(string CarId, string Type, string Vin, string Lot, string ImagePath)
        {
            this.CarId = CarId;
            this.Type = Type;
            this.Vin = Vin;
            this.Lot = Lot;
            this.ImagePath = ImagePath;
        }
    }
    [DataContract]
    public class AllInvoices
    {
        [DataMember]
        public string Date { get; set; }
        [DataMember]
        public string InvoiceNo { get; set; }
        [DataMember]
        public string InvoiceType { get; set; }
        [DataMember]
        public string Amount { get; set; }
        [DataMember]
        public string PaidAmount { get; set; }
        [DataMember]
        public string CurrentBalance { get; set; }
        [DataMember]
        public string RandomNumber { get; set; }
        [DataMember]
        public string ContainerNumber { get; set; }
        public AllInvoices(string Date, string InvoiceNo, string InvoiceType, string Amount, string PaidAmount, string CurrentBalance, string RandomNumber, string ContainerNumber)
        {
            this.Date = Date;
            this.InvoiceNo = InvoiceNo;
            this.InvoiceType = InvoiceType;
            this.Amount = Amount;
            this.PaidAmount = PaidAmount;
            this.CurrentBalance = CurrentBalance;
            this.RandomNumber = RandomNumber;
            this.ContainerNumber = ContainerNumber;
        }
    }
    [DataContract]
    public class OneInvoice
    {
        [DataMember]
        public string Date { get; set; }
        [DataMember]
        public string InvoiceNo { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public string Amount { get; set; }
        [DataMember]
        public string PaidAmount { get; set; }
        [DataMember]
        public string CurrentBalance { get; set; }
        public OneInvoice(string Date, string InvoiceNo, string Description, string Amount, string PaidAmount, string CurrentBalance)
        {
            this.Date = Date;
            this.InvoiceNo = InvoiceNo;
            this.Description = Description;
            this.Amount = Amount;
            this.PaidAmount = PaidAmount;
            this.CurrentBalance = CurrentBalance;
        }
    }
    [DataContract]
    public class OneInvoiceCar
    {
        [DataMember]
        public string CarDescription { get; set; }
        [DataMember]
        public string Auction { get; set; }
        [DataMember]
        public string Price { get; set; }
        [DataMember]
        public string Delivery { get; set; }
        [DataMember]
        public string Shipping { get; set; }
        [DataMember]
        public string Dealer { get; set; }
        [DataMember]
        public string Storage { get; set; }
        [DataMember]
        public string InvTitle { get; set; }
        [DataMember]
        public string Other { get; set; }
        [DataMember]
        public string OffSite { get; set; }
        [DataMember]
        public string Total { get; set; }
        public OneInvoiceCar(string CarDescription, string Auction, string Price, string Delivery, string Shipping, string Dealer, string Storage, string InvTitle, string Other, string OffSite, string Total)
        {
            this.CarDescription = CarDescription;
            this.Auction = Auction;
            this.Price = Price;
            this.Delivery = Delivery;
            this.Shipping = Shipping;
            this.Other = Other;
            this.OffSite = OffSite;
            this.Dealer = Dealer;
            this.Storage = Storage;
            this.Total = Total;
            this.InvTitle = InvTitle;
        }
    }
    [DataContract]
    public class CustomerOneInvoiceCar
    {
        [DataMember]
        public string CarDescription { get; set; }
        [DataMember]
        public string Auction { get; set; }
        [DataMember]
        public string Price { get; set; }
        [DataMember]
        public string Delivery { get; set; }
        [DataMember]
        public string Shipping { get; set; }
        [DataMember]
        public string Dealer { get; set; }
        [DataMember]
        public string Storage { get; set; }
        [DataMember]
        public string InvTitle { get; set; }
        [DataMember]
        public string Export { get; set; }
        [DataMember]
        public string CustomsAndTax { get; set; }
        [DataMember]
        public string Clearance { get; set; }
        [DataMember]
        public string OffSite { get; set; }
        [DataMember]
        public string StorageWarehouse { get; set; }
        [DataMember]
        public string Total { get; set; }
        public CustomerOneInvoiceCar(string CarDescription, string Auction, string Price, string Delivery, string Shipping, string Dealer, string Storage, string InvTitle, string Export,
            string CustomsAndTax, string Clearance, string OffSite, string StorageWarehouse, string Total)
        {
            this.CarDescription = CarDescription;
            this.Auction = Auction;
            this.Price = Price;
            this.Delivery = Delivery;
            this.Shipping = Shipping;
            this.Export = Export;
            this.OffSite = OffSite;
            this.Dealer = Dealer;
            this.Storage = Storage;
            this.Total = Total;
            this.Clearance = Clearance;
            this.CustomsAndTax = CustomsAndTax;
            this.StorageWarehouse = StorageWarehouse;
            this.InvTitle = InvTitle;
        }
    }
    [DataContract]
    public class CustomerDashboard
    {
        [DataMember]
        public string CarsTotal { get; set; }
        [DataMember]
        public string InvoicesTotal { get; set; }
        [DataMember]
        public string PaymentsTotal { get; set; }
        [DataMember]
        public string ContainersTotal { get; set; }
        public CustomerDashboard(string CarsTotal, string InvoicesTotal, string PaymentsTotal, string ContainersTotal)
        {
            this.CarsTotal = CarsTotal;
            this.PaymentsTotal = PaymentsTotal;
            this.InvoicesTotal = InvoicesTotal;
            this.ContainersTotal = ContainersTotal;
        }
    }
    [DataContract]
    public class BankInformation
    {
        [DataMember]
        public string BankInfo { get; set; }
        public BankInformation(string BankInfo)
        {
            this.BankInfo = BankInfo;
        }
    }
    [DataContract]
    public class BillToInformation
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string Address { get; set; }
        [DataMember]
        public string Country { get; set; }
        [DataMember]
        public string Phone { get; set; }
        public BillToInformation(string Name, string Email, string Address, string Country, string Phone)
        {
            this.Name = Name;
            this.Email = Email;
            this.Phone = Phone;
            this.Address = Address;
            this.Country = Country;
        }
    }
    [DataContract]
    public class AllPayments
    {
        [DataMember]
        public string Date { get; set; }
        [DataMember]
        public string PaymentNo { get; set; }
        [DataMember]
        public string PaymentMethod { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public string Amount { get; set; }
        [DataMember]
        public string PaymentId { get; set; }
        public AllPayments(string Date, string PaymentNo, string PaymentMethod, string Description, string Amount, string PaymentId)
        {
            this.Date = Date;
            this.PaymentNo = PaymentNo;
            this.PaymentMethod = PaymentMethod;
            this.Amount = Amount;
            this.Description = Description;
            this.PaymentId = PaymentId;
        }
    }
    [DataContract]
    public class AllPaymentsTotal
    {
        [DataMember]
        public string Credit { get; set; }
        [DataMember]
        public string PaymentAmount { get; set; }
        [DataMember]
        public string Applied { get; set; }
        [DataMember]
        public string Balance { get; set; }
        public AllPaymentsTotal(string Credit, string PaymentAmount, string Applied, string Balance)
        {
            this.Credit = Credit;
            this.PaymentAmount = PaymentAmount;
            this.Applied = Applied;
            this.Balance = Balance;
        }
    }
    [DataContract]
    public class OnePaymentInvoices
    {
        [DataMember]
        public string Date { get; set; }
        [DataMember]
        public string InvoiceNo { get; set; }
        [DataMember]
        public string ContainerNumber { get; set; }
        [DataMember]
        public string TotalAmount { get; set; }
        [DataMember]
        public string Amount { get; set; }
        [DataMember]
        public string Remain { get; set; }
        [DataMember]
        public string RandomNumber { get; set; }
        public OnePaymentInvoices(string Date, string InvoiceNo, string ContainerNumber, string Amount, string TotalAmount, string Remain, string RandomNumber)
        {
            this.Date = Date;
            this.InvoiceNo = InvoiceNo;
            this.ContainerNumber = ContainerNumber;
            this.Amount = Amount;
            this.TotalAmount = TotalAmount;
            this.Remain = Remain;
            this.RandomNumber = RandomNumber;
        }
    }
    [DataContract]
    public class Rates
    {
        [DataMember]
        public string FilePath { get; set; }
        public Rates(string FilePath)
        {
            this.FilePath = FilePath;
        }
    }
    [DataContract]
    public class TowingCharges
    {
        [DataMember]
        public string AuctionId { get; set; }
        [DataMember]
        public string AuctionName { get; set; }
        [DataMember]
        public string File { get; set; }
        [DataMember]
        public string Des { get; set; }
        public TowingCharges(string AuctionId, string AuctionName, string File, string Des)
        {
            this.AuctionId = AuctionId;
            this.AuctionName = AuctionName;
            this.File = File;
            this.Des = Des;
        }
    }
    [DataContract]
    public class News
    {
        [DataMember]
        public string NewsId { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Date { get; set; }
        [DataMember]
        public string Details { get; set; }
        [DataMember]
        public string Picture { get; set; }
        public News(string NewsId, string Name, string Date, string Details, string Picture)
        {
            this.NewsId = NewsId;
            this.Name = Name;
            this.Details = Details;
            this.Date = Date;
            this.Picture = Picture;
        }
    }
    [DataContract]
    public class Alert
    {
        [DataMember]
        public string AlertId { get; set; }
        [DataMember]
        public string Name { get; set; }
        public Alert(string AlertId, string Name)
        {
            this.AlertId = AlertId;
            this.Name = Name;
        }
    }

    [DataContract]
    public class AppVersion
    {
        [DataMember]
        public string Id { get; set; }
        [DataMember]
        public string AndroidVersion { get; set; }
        [DataMember]
        public string AppleVersion { get; set; }
        public AppVersion(string id, string androidVersion, string appleVersion)
        {
            this.Id = id;
            this.AndroidVersion = androidVersion;
            this.AppleVersion = appleVersion;
        }
    }
}
