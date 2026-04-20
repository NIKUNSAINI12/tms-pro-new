using TMSWebAPI.Helper;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TMSWebAPI.Models
{
    public class UserRegistration
    {
        [SwaggerIgnore]
        [DefaultValue("")] //for swagger 
        public string? RegistrationId { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Customer First Name must be minimum 3 and maximum 100 character long", MinimumLength = 3)]

        public string CustomerFirstName { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Customer Last Name must be minimum 3 and maximum 100 character long", MinimumLength = 3)]
        //[ValidStringLength(minLength: 3, maxLength: 100, ErrorMessage = "Customer Last Name must be minimum 2 and maximum 100 character long")]
        public string CustomerLastName { get; set; }



        [EmailAnnotation]
        [Required]
        [StringLength(50, ErrorMessage = "EmailId must be minimum 5 and  maximum 50 character long", MinimumLength = 5)]
        public string EmailId { get; set; }


        [Required]
        [MobileAnnotation]
        //[StringLength(10, MinimumLength = 10)]
        public string MobileNo { get; set; }


        [Required]
        //[StringLength(25, ErrorMessage = "Password must be minimum 8 and  maximum 25 character  long.", MinimumLength = 8)]
        [PasswordAnnotation]
        public string Password { get; set; }

        [DefaultValue(false)] //for swagger 
        [SwaggerIgnore]
        public bool IsMobileNoVerified { get; set; } = false;
    }

    public class RegistrationPartialResult
    {
        public bool IsRegistrationPartialSuccessfull { get; set; }

        public long RegistrationId { get; set; }

        public string Message { get; set; }
    }

    public class RegistrationResult
    {
        public bool IsCompleteRegistrationSuccessfull { get; set; }
        public string Message { get; set; }
    }

    //public class UserLogin
    //{
    //    [Required]
    //    [MobileAnnotation]
    //    public string MobileNo { get; set; }


    //    [Required]
    //    //[StringLength(25, ErrorMessage = "Password must be minimum 8 and  maximum 25 character  long.", MinimumLength = 8)]
    //    [PasswordAnnotation]
    //    public string Password { get; set; }
    //}

    public class UserLogin
    {
        [Required(ErrorMessage = "Login identifier (Either Mobile No or Email) is required.")]
        public string EmailOrMobile { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        //[PasswordAnnotation]  
        public string Password { get; set; }
    }

    public class LoginPartialResult
    {
        public bool IsLoginPartialSuccessfull { get; set; }

        public long LogInId { get; set; }

        public string Message { get; set; }

        public string RetrievedEmailId { get; set; }

        public string RetrievedMobileNo { get; set; }

    }


    public class LoginResult
    {
        public bool IsCompleteLoginSuccessfull { get; set; }
        public string Message { get; set; }

        public string Username { get; set; }

        public long UserId { get; set; }

        public long KYCUserTypeId { get; set; }

    }

    public class VerifyOTPModel
    {
        [Required]
        public string Id { get; set; }

        [Required]
        [OTPAnnotation]
        public string OTP { get; set; }


    }

    public class VerifyEmailModel
    {
        public string Token { get; set; }

        public string RegistrationId { get; set; }
    }

    public class ResendOTP
    {

        [Required]
        public string Id { get; set; }

        [Required]
        [Range(1, 2, ErrorMessage = "RequestPathId must be either 1 (Login) or 2 (Register).")]
        public byte RequestPathId { get; set; } = 1; //1 for Login and 2 for Register //default 1

    }

    public class ResendOTPResult
    {
        public bool IsSuccessfull { get; set; }
        public string Message { get; set; }

        public string RetrievedEmailId { get; set; }

        public string RetrievedMobileNo { get; set; }
    }

    public class OTPVerificationResult
    {
        public bool IsOTPVerifiedSuccess { get; set; }
        public string OTPVerificationMessage { get; set; }
    }

    public class KYCVerifiedModel
    {
        [SwaggerIgnore]
        public string? UserId { get; set; }

    }

    public class KYCVerifiedResult
    {
        public bool IsKYCVerifiedSuccess { get; set; }
        public string Message { get; set; }
    }


    public class AadhaarVerification
    {
        [Required]
        [AadhaarAnnotation]
        //[StringLength(12, ErrorMessage = "AadhaarNo must be 12 character  long.", MinimumLength = 12)]
        public string AadhaarNo { get; set; }
    }

    public class PanVerification
    {


        [Required]
        [PANAnnotation]
        public string PanNo { get; set; }
    }

    public class GstVerification
    {


        [Required]
        [GSTNoAnnotation]
        public string GstNo { get; set; }
    }



    public class CustomerKYC
    {

        [SwaggerIgnore]
        //[DefaultValue("")] // For Swagger
        public string? KYCId { get; set; }


        [SwaggerIgnore]
        public string? UserId { get; set; }

        [Required]
        [Range(1, 2, ErrorMessage = "UserTypeId must be either 1 (Individual) or 2 (Company).")]
        public byte UserTypeId { get; set; }

        [Required]
        [StringLength(300, ErrorMessage = "Address must be minimum 5 and  maximum 300 character  long.", MinimumLength = 5)]
        public string Address { get; set; }

        [PincodeAnnotation]
        public string Pincode { get; set; }

        [Required]
        public string StateId { get; set; }

        [Required]
        public string CityId { get; set; }

        // Aadhaar fields (for Individual UserTypeId == 1)

        [AadhaarAnnotation]
        public string? AadhaarNo { get; set; }
        public string? AadhaarName { get; set; }
        public string? AadhaarAddress { get; set; }
        public DateTime? AadhaarDob { get; set; }

        // PAN fields (for Company UserTypeId == 2)

        [PANAnnotation]
        public string? PANNo { get; set; }
        public string? PANName { get; set; }
        public DateTime? PANDob { get; set; }

        // GST fields (for Company UserTypeId == 2)

        [GSTNoAnnotation]
        public string? GSTNo { get; set; }
        public string? GSTCompanyName { get; set; }
        public DateTime? GSTCompanyRegisteredDate { get; set; }

        public IFormFile? AadhaarFront { get; set; }


        public IFormFile? AadhaarBack { get; set; }


        public IFormFile? PanCard { get; set; }


        public IFormFile? GstDoc { get; set; }

        // Added properties to hold file paths

        [SwaggerIgnore]
        public string? AadhaarFrontPath { get; set; }

        [SwaggerIgnore]
        public string? AadhaarBackPath { get; set; }

        [SwaggerIgnore]
        public string? PanCardPath { get; set; }

        [SwaggerIgnore]
        public string? GstDocPath { get; set; }

        [SwaggerIgnore]
        public DateTime? EntryDate { get; set; }

        [SwaggerIgnore]
        public DateTime? UpdateDate { get; set; }
    }

    //public class CustomerKYCModel
    //{

    //    //[SwaggerIgnore]
    //    //[DefaultValue("")] // For Swagger
    //   // public string? KYCId { get; set; }

    //    [Required]
    //    public string UserId { get; set; }

    //    [Required]
    //    [Range(1, 2, ErrorMessage = "UserTypeId must be either 1 (Individual) or 2 (Company).")]
    //    public byte UserTypeId { get; set; }

    //    // Aadhaar fields (for Individual UserTypeId == 1)

    //    [AadhaarAnnotation]
    //    public string? AadhaarNo { get; set; }
    //    public string? AadhaarName { get; set; }
    //    public string? AadhaarAddress { get; set; }
    //    public DateTime? AadhaarDob { get; set; }

    //    // PAN fields (for Company UserTypeId == 2)

    //    [PANAnnotation]
    //    public string? PANNo { get; set; }
    //    public string? PANName { get; set; }
    //    public DateTime? PANDob { get; set; }

    //    // GST fields (for Company UserTypeId == 2)

    //    [GSTNoAnnotation]
    //    public string? GSTNo { get; set; }
    //    public string? GSTCompanyName { get; set; }
    //    public DateTime? GSTCompanyRegisteredDate { get; set; }

    //    public IFormFile? AadhaarFront { get; set; }


    //    public IFormFile? AadhaarBack { get; set; }


    //    public IFormFile? PanCard { get; set; }


    //    public IFormFile? GstDoc { get; set; }

    //    // Added properties to hold file paths

    //    [SwaggerIgnore]
    //    public string? AadhaarFrontPath { get; set; }

    //    [SwaggerIgnore]
    //    public string? AadhaarBackPath { get; set; }

    //    [SwaggerIgnore]
    //    public string? PanCardPath { get; set; }

    //    [SwaggerIgnore]
    //    public string? GstDocPath { get; set; }

    //}



    public class CustomerKYCDto
    {
        public string UserId { get; set; }
        public byte UserTypeId { get; set; }

        public string Address { get; set; }
        public string Pincode { get; set; }

        public string StateId { get; set; }

        public string CityId { get; set; }
        public string? AadhaarNo { get; set; }
        public string? AadhaarName { get; set; }
        public string? AadhaarAddress { get; set; }
        public DateTime? AadhaarDob { get; set; }
        public string? PANNo { get; set; }
        public string? PANName { get; set; }
        public DateTime? PANDob { get; set; }
        public string? GSTNo { get; set; }
        public string? GSTCompanyName { get; set; }
        public DateTime? GSTCompanyRegisteredDate { get; set; }
        public string? AadhaarFrontPath { get; set; }
        public string? AadhaarBackPath { get; set; }
        public string? PanCardPath { get; set; }
        public string? GstDocPath { get; set; }


    }


    public class CustomerKYCResult
    {
        public bool IsKYCSuccessfull { get; set; }

        public long KYCId { get; set; }

        public string Message { get; set; }
    }


    public class ResetPasswordModel
    {
        [SwaggerIgnore]
        public string? UserId { get; set; }


        [Required]
        //[StringLength(25, ErrorMessage = "Old Password must be minimum 8 and  maximum 25 character  long.", MinimumLength = 8)]
        public string OldPassword { get; set; }

        [Required]
        [PasswordAnnotation]
        //[StringLength(25, ErrorMessage = "New Password must be minimum 8 and  maximum 25 character  long.", MinimumLength = 8)]
        public string NewPassword { get; set; }
    }


    public class AppSettings
    {
        public string UploadsFolderPath { get; set; }
        public string PODUploadsFolderPath { get; set; }

        public string? AdminApiKey { get; internal set; }
    }


    public class Menu
    {
        public string MenuId { get; set; }

        public string Label { get; set; }

        public string RouteName { get; set; }

        public string ActionComponent { get; set; }
    }

    public class MenuListResult
    {
        public bool IsSuccessfull { get; set; }
        public List<Menu> Menus { get; set; }

        public string Message { get; set; }
    }


    public class TokenRefreshRequest
    {
        public string RefreshToken { get; set; }

    }

    public class ForgotPasswordModel
    {
        public string EmailOrMobile { get; set; }
    }

    public class ResetPasswordUsingTokenModel
    {
        [Required]
        public string Token { get; set; }

        [PasswordAnnotation]
        public string NewPassword { get; set; }
    }

    public class CustomerForgotPasswordResult
    {
        public bool IsSuccessfull { get; set; }

        public string Message { get; set; }

        public string? RetrievedEmailId { get; set; }

        public string? RetrievedMobileNo { get; set; }

    }


    public class ResetPasswordUsingTokenResult
    {
        public bool IsSuccessfull { get; set; }

        public string Message { get; set; }

        public string RetrievedEmailId { get; set; }
    }


    public class UserProfileResult
    {
        public bool IsSuccessfull { get; set; }
        public string Message { get; set; }
        public UserProfile Profile { get; set; }  // Add UserProfile property to hold customer profile data
    }
    public class UserProfile
    {
        //public int CustomerId { get; set; }
        public string CustomerCode { get; set; }

        public int UserTypeId { get; set; }

        public string UserType { get; set; }

        public string CustomerName { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string Address1 { get; set; }

        public string PermanentAddress1 { get; set; }
        public string Address2 { get; set; }
        public int CityId { get; set; }

        public string CityName { get; set; }
        public int StateId { get; set; }

        public string StateName { get; set; }
        public int AddressTypeId { get; set; }

        public string AddressType { get; set; }
        public string PickupPointName { get; set; }
        public string ContactName { get; set; }
        public string Pincode { get; set; }
        public string AadhaarNo { get; set; }

        public string AadhaarName { get; set; }

        public string AadhaarAddress { get; set; }
        public string AadhaarDob { get; set; }
        public string PANNo { get; set; }
        public string PANName { get; set; }
        public string PANDob { get; set; }

        public string GSTNo { get; set; }
        public string GSTCompanyName { get; set; }
        public string AadhaarFrontPath { get; set; }
        public string AadhaarBackPath { get; set; }
        public string PanCardPath { get; set; }
        public string GstDocPath { get; set; }
        //public string StateName { get; set; }
        public string AadhaarVerified { get; set; }
        public string PANVerified { get; set; }
        public string GSTVerified { get; set; }
        public DateTime? GSTCompanyRegisteredDate { get; set; }
        public string IsKYCVerified { get; set; }
    }

    public class UserKYCView
    {
        public string KYCId { get; set; }
        public string UserId { get; set; }
        public string UserType { get; set; }
        public string Address { get; set; }

        public string City { get; set; }
        public string State { get; set; }
        public string Pincode { get; set; }
        public string? AadhaarNo { get; set; }
        public string? AadhaarName { get; set; }
        public string? AadhaarAddress { get; set; }
        public DateTime? AadhaarDob { get; set; }
        public string? PANNo { get; set; }
        public string? PANName { get; set; }
        public DateTime? PANDob { get; set; }
        public string? GSTNo { get; set; }
        public string? GSTCompanyName { get; set; }
        public DateTime? GSTCompanyRegisteredDate { get; set; }

        // Transformed fields (Yes/No) based on the verification status
        public string GSTVerified { get; set; }  // "Yes" or "No"
        public string PANVerified { get; set; }  // "Yes" or "No"
        public string AadhaarVerified { get; set; } // "Yes" or "No"

        public DateTime? KYCDate { get; set; }

        public string? AadhaarFrontPath { get; set; }
        public string? AadhaarBackPath { get; set; }
        public string? PanCardPath { get; set; }
        public string? GstDocPath { get; set; }
    }

    public class UserKYCViewResult
    {
        public bool IsSuccessfull { get; set; }
        public string Message { get; set; }
        public UserKYCView UserKYCView { get; set; }
    }


    public class WebhookEvent
    {
        public string EventId { get; set; }
        public string EventType { get; set; }
        public string RazorpayOrderId { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }


    public class PanApiResponse
    {
        public PanApiResponseData Data { get; set; }
        public object Error { get; set; }
        public string Message { get; set; }
        public int StatusCode { get; set; }
        public bool Success { get; set; }
        public string MessageCode { get; set; }
    }

    public class PanApiResponseData
    {
        [JsonPropertyName("client_id")]
        public string ClientId { get; set; }

        [JsonPropertyName("pan_number")]
        public string PanNumber { get; set; }

        [JsonPropertyName("full_name")]
        public string FullName { get; set; }

        [JsonPropertyName("category")]
        public string Category { get; set; }

        [JsonPropertyName("dob")]
        public string Dob { get; set; }


        [JsonPropertyName("status")]
        public string Status { get; set; }
    }

    public class GstApiResponse
    {
        public GstData Data { get; set; }
        public int StatusCode { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public string MessageCode { get; set; }
    }


    public class GstData
    {
        [JsonPropertyName("address_details")]
        public object AddressDetails { get; set; }

        [JsonPropertyName("einvoice_status")]
        public bool EinvoiceStatus { get; set; }

        [JsonPropertyName("client_id")]
        public string ClientId { get; set; }

        [JsonPropertyName("gstin")]
        public string Gstin { get; set; }

        [JsonPropertyName("pan_number")]
        public string PanNumber { get; set; }

        [JsonPropertyName("business_name")]
        public string BusinessName { get; set; }

        [JsonPropertyName("legal_name")]
        public string LegalName { get; set; }

        [JsonPropertyName("center_jurisdiction")]
        public string CenterJurisdiction { get; set; }

        [JsonPropertyName("state_jurisdiction")]
        public string StateJurisdiction { get; set; }

        [JsonPropertyName("date_of_registration")]
        public string DateOfRegistration { get; set; }

        [JsonPropertyName("constitution_of_business")]
        public string ConstitutionOfBusiness { get; set; }

        [JsonPropertyName("taxpayer_type")]
        public string TaxpayerType { get; set; }

        [JsonPropertyName("gstin_status")]
        public string GstinStatus { get; set; }

        [JsonPropertyName("date_of_cancellation")]
        public string DateOfCancellation { get; set; }

        [JsonPropertyName("field_visit_conducted")]
        public string FieldVisitConducted { get; set; }

        [JsonPropertyName("nature_bus_activities")]
        public List<string> NatureBusActivities { get; set; }

        [JsonPropertyName("nature_of_core_business_activity_code")]
        public string NatureOfCoreBusinessActivityCode { get; set; }

        [JsonPropertyName("nature_of_core_business_activity_description")]
        public string NatureOfCoreBusinessActivityDescription { get; set; }

        [JsonPropertyName("aadhaar_validation")]
        public string AadhaarValidation { get; set; }

        [JsonPropertyName("aadhaar_validation_date")]
        public string AadhaarValidationDate { get; set; }

        [JsonPropertyName("filing_status")]
        public List<object> FilingStatus { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("hsn_info")]
        public object HsnInfo { get; set; }

        [JsonPropertyName("filing_frequency")]
        public List<object> FilingFrequency { get; set; }
    }




    public class SurePassApiSettings
    {
        public string Domain { get; set; }
        public string Token { get; set; }
    }


    public class WeightReconcilationCalculateChargeResult
    {
        public bool IsSuccessfull { get; set; }
        public string Message { get; set; }

        public CalculateChargeDetails CalculateChargeDetails { get; set; }
    }

    public class CalculateChargeDetails
    {
        public decimal PreviousActualWeight { get; set; }
        public decimal PreviousChargedWeight { get; set; }
        public decimal PreviousTotalCharge { get; set; }
        public decimal PreviousDiscountAmount { get; set; }
        public decimal PreviousTotalChargeAfterDiscount { get; set; }
        public decimal NewActualWeight { get; set; }
        public decimal NewChargedWeight { get; set; }
        public decimal NewTotalCharge { get; set; }
        public decimal NewDiscountAmount { get; set; }
        public decimal NewTotalChargeAfterDiscount { get; set; }
        public decimal BalanceAmountToPay { get; set; }
    }


    public class GenerateOtpRequest
    {

        public string id_number { get; set; } // Aadhaar number to verify
    }

    public class GenerateOtpResponse
    {
        public GenerateOtpData Data { get; set; } // Contains the detailed response data
        public bool Success { get; set; } // Indicates whether the operation was successful
        public string Message { get; set; } // Any message from the API
        public int StatusCode { get; set; } // Status code from the API
    }

    public class GenerateOtpData
    {
        public string client_id { get; set; } // Client ID generated for this request
        public bool otp_sent { get; set; } // Whether OTP was successfully sent
        public bool if_number { get; set; } // Indicates if the Aadhaar number is valid
        public bool valid_aadhaar { get; set; } // Whether the Aadhaar number is valid
        public string status { get; set; } // Status of the OTP generation (e.g., "generate_otp_success")
    }
    public class SubmitOtpRequest
    {
        public string client_id { get; set; } // Client ID from the Generate OTP process
        public string Otp { get; set; } // OTP entered by the user
    }

    public class Address
    {
        public string country { get; set; }
        public string dist { get; set; }
        public string state { get; set; }
        public string loc { get; set; }
        public string street { get; set; }
        public string house { get; set; }
        public string landmark { get; set; }
        public string zip { get; set; }
    }

    public class SubmitData
    {
        public string client_id { get; set; }
        public string full_name { get; set; }
        public string aadhaar_number { get; set; }
        public string dob { get; set; }
        public string gender { get; set; }
        public Address address { get; set; }
        public string zip { get; set; }
        public bool mobile_verified { get; set; }
        public string status { get; set; }
    }

    public class SubmitOtpResponse
    {
        public SubmitData data { get; set; }
        public int status_code { get; set; }
        public bool success { get; set; }
        public object message { get; set; }
        public string message_code { get; set; }
    }


    //added code for dashboard

    public class OrderSummaryDashboardResult
    {
        public bool IsSuccessfull { get; set; }
        public string Message { get; set; }
        public List<TopOrders> TopOrders { get; set; }
        public OrdersSummary OrdersSummary { get; set; }
        public CancelRequests CancelRequests { get; set; }
        public List<DestinationCityCount> TopDestinationCities { get; set; }
        public List<PickupCityCount> TopPickupCities { get; set; }
        public AvgShipping AvgShipping { get; set; }
        public List<MonthlyOrders> MonthlyOrders { get; set; }
        public TransportModes MostFrequentTransportMode { get; set; }
        public TransportModes LeastFrequentTransportMode { get; set; }
    }

    public class AvgShipping
    {
        public decimal AvgShippingCost { get; set; }
        public decimal AvgSavings { get; set; }
    }
    public class TopOrders
    {
        public string OrderNo { get; set; }
        public string TransportMode { get; set; }
        public string FromCity { get; set; }
        public string ToCity { get; set; }
        public DateTime OrderDate { get; set; }
    }

    public class OrdersSummary
    {
        public int OrdersThisWeek { get; set; }
        public decimal SpendingThisWeek { get; set; }
        public decimal SavingsThisWeek { get; set; }
        public int OrdersThisMonth { get; set; }
        public decimal SpendingThisMonth { get; set; }
        public decimal SavingsThisMonth { get; set; }
        public int OrdersLast3Months { get; set; }
        public decimal SpendingLast3Months { get; set; }
        public decimal SavingsLast3Months { get; set; }
    }

    public class CancelRequests
    {
        public int TotalCancelRequestsApproved { get; set; }
        public int TotalCancelRequestArised { get; set; }
    }

    public class PickupCityCount
    {
        public string PickupCity { get; set; }
        public int PickupCityOrderCount { get; set; }
    }

    public class DestinationCityCount
    {
        public string DestinationCity{ get; set; }
        public int DestinationCityOrderCount { get; set; }
    }

    public class MonthlyOrders
    {
        public int Month { get; set; }
        public string MonthName { get; set; }
        public int NumberOfOrders { get; set; }
    }

    public class TransportModes
    {
        public int TransportModeId { get; set; }
        public string TransportMode { get; set; }
        public int Frequency { get; set; }
    }





}

