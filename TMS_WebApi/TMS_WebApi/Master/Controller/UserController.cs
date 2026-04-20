using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http; // Required for IFormFile
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Crypto.Macs;
using System;
using System.Collections.Generic; // Required for List<T>
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;
using UAParser;
using static System.Net.WebRequestMethods;
using static TMSWebAPI.Models.MasterUser;


namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly FileService fileService;
        private readonly IUserRepository userRepository;
        private readonly TokenService tokenService;
        private readonly IConfiguration configuration;
        private readonly AppSettings appSettings;


        public UserController(IUserRepository _userRepository, FileService _fileService, TokenService _tokenService, IConfiguration _configuration, IOptions<AppSettings> _appSettings)
        {
            userRepository = _userRepository;
            fileService = _fileService;
            tokenService = _tokenService;
            configuration = _configuration;
            appSettings = _appSettings.Value;
        }


        [HttpPost]
        [AllowAnonymous]
        [Route("Login")]
        public async Task<IActionResult> Login(Login loginModel)
        {
            ModelResponseForLogin modelResponse = new ModelResponseForLogin();

            try
            {
                if (string.IsNullOrWhiteSpace(loginModel.CompanyCode) ||string.IsNullOrWhiteSpace(loginModel.UserName) || string.IsNullOrWhiteSpace(loginModel.Password))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Companycode and Username and password are required.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // --- NEW: Dynamic Tenant Resolution for Login ---
                Console.WriteLine($"[LoginAPI] Received Login request for Code: {loginModel.CompanyCode}, User: {loginModel.UserName}");
                var tenantService = HttpContext.RequestServices.GetRequiredService<TenantResolutionService>();
                var tenantInfo = await tenantService.GetTenantInfoAsync(loginModel.CompanyCode);

                if (tenantInfo == null)
                {
                    Console.WriteLine($"[LoginAPI] ERROR: Could not resolve connection for Code: {loginModel.CompanyCode}");
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid Company Code or database not mapped.";
                    modelResponse.StatusCode = 401;
                    return Ok(modelResponse);
                }

                // Inject the connection string into the current request scope
                // This ensures DataBaseFactory.ConnString() uses the right DB for this login attempt
                HttpContext.Items["Request_TenantConnStr"] = tenantInfo.ConnectionString;
                Console.WriteLine($"[LoginAPI] Tenant Resolved. Internal Code: {tenantInfo.InternalCode}. Authenticating...");
                // -------------------------------------------------

                var user = userRepository.GetByUserName(tenantInfo.InternalCode, loginModel.UserName, loginModel.Password);
                if (user == null)
                {
                    Console.WriteLine($"[LoginAPI] AUTH FAILED: User {loginModel.UserName} not found in Tenant DB.");
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid credentials or user does not belong to this company.";
                    modelResponse.StatusCode = 404;
                    return Ok(modelResponse);
                }
                
                Console.WriteLine($"[LoginAPI] AUTH SUCCESS: User {loginModel.UserName} found. Generating OTP...");

                // Check if user is active
                if (!user.IsActive)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "User account is inactive or not belong to this company";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Generate OTP
                var otpService = new OtpService();
                string otp = otpService.GenerateOtp();

                // Save OTP in DB
                DynamicParameters param = new DynamicParameters();
                param.Add("@UserId", user.UserId);
                param.Add("@OTP", otp);
                DataBaseFactory.QuerySP("Usp_GenerateOTP", param, "Generate OTP");
                Console.WriteLine($"[LoginAPI] SUCCESS: OTP {otp} saved to Tenant DB. Login Flow Complete.");

                // 🔑 Log OTP to console for development/testing
                Console.WriteLine($"[OTP] UserId={user.UserId} | OTP={otp}");

                // TODO: Send OTP via Email/SMS
                // Example: emailService.Send(user.EmailId, "Your OTP", $"Your OTP is {otp}");

                modelResponse.IsSuccess = true;
                modelResponse.Message = "OTP sent successfully.";
                modelResponse.StatusCode = 200;

                // ✅ Temporarily include OTP & UserId for testing
                modelResponse.Data = new
                {
                    UserId = user.UserId,
                    OTP = otp // Remove this in production
                };

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LoginAPI] EXCEPTION during Login flow: {ex.Message}");
                if (ex.InnerException != null) Console.WriteLine($"[LoginAPI] INNER: {ex.InnerException.Message}");

                modelResponse.IsSuccess = false;
                modelResponse.Message = ex.Message;
                modelResponse.StatusCode = 500;
                return Ok(modelResponse);
            }
        }
       
        
        [HttpPost]
        [Route("VerifyOtp")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyOtp(VerifyOtpRequest request)
        {
            Console.WriteLine("VerifyOtp method called");
            ModelResponseForLogin modelResponse = new ModelResponseForLogin();

            try
            {
                if (request.UserId <= 0 || string.IsNullOrWhiteSpace(request.Otp))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "UserId and OTP are required.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // --- Resolve Tenant for VerifyOtp ---
                var tenantService = HttpContext.RequestServices.GetRequiredService<TenantResolutionService>();
                var tenantInfo = await tenantService.GetTenantInfoAsync(request.CompanyCode);
                if (tenantInfo == null)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid Company Code or database not mapped.";
                    modelResponse.StatusCode = 401;
                    return Ok(modelResponse);
                }
                HttpContext.Items["Request_TenantConnStr"] = tenantInfo.ConnectionString;
                // ------------------------------------

                short userId = Convert.ToInt16(request.UserId);
                string otp = Convert.ToString(request.Otp);
                // First verify the OTP
                DynamicParameters param = new DynamicParameters();
                // Use internal SQL code if needed, but usually OTP is just by UserId
                param.Add("@UserId", userId);
                param.Add("@OTP", otp);

                var result = DataBaseFactory.QuerySP<dynamic>("Usp_VerifyOTP", param, "Verify OTP").FirstOrDefault();

                if (result == null || result.IsValid == 0)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid or expired OTP.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Get user details
                var userDetails = userRepository.GetUserDetailsByUserId(userId);

                if (userDetails == null)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "User not found.";
                    modelResponse.StatusCode = 404;
                    return Ok(modelResponse);
                }

                // Check if user is still active
                if (!userDetails.IsActive)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "User account is inactive.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Generate JWT token
                var encryptedUserId = EncryptionStaticHelper.EncryptToUrlSafeBase64(userDetails.UserId.ToString());
                var encryptedRoleId = EncryptionStaticHelper.EncryptToUrlSafeBase64(userDetails.RoleId.ToString());
                var encryptedDefaultCompanyId = EncryptionStaticHelper.EncryptToUrlSafeBase64(userDetails.DefaultCompanyId.ToString());
                var encryptedLocationId = EncryptionStaticHelper.EncryptToUrlSafeBase64(userDetails.LocationId.ToString());

                // IMPORTANT: Use request.CompanyCode (the Tenant Alias like MKFOODS) for the token claim
                var accessToken = tokenService.GenerateAccessToken(encryptedUserId, encryptedRoleId, encryptedDefaultCompanyId, encryptedLocationId, request.CompanyCode);
                var refreshToken = tokenService.GenerateRefreshToken();
                var refreshTokenModel = new RefreshTokenModel
                {
                    UserId = userDetails.UserId,
                    Token = refreshToken,
                    Expiration = DateTime.UtcNow.AddDays(7), 
                    IsRevoked = false,
                    CreatedAt = DateTime.UtcNow
                };
                await userRepository.InsertRefreshTokenAsync(refreshTokenModel);
// ... existing success response code ...

                modelResponse.IsSuccess = true;
                modelResponse.Message = "OTP verified. Login successful.";
                modelResponse.StatusCode = 200;

                // ✅ Return consistent login payload using GetByUserName structure
                modelResponse.Data = new
                {
                    userDetails.UserId,
                    userDetails.UserName,
                    userDetails.Photo,
                    userDetails.LocationId,
                    userDetails.LocationCode,
                    userDetails.LocationHierarchyId,
                    userDetails.DefaultCompanyId,
                    userDetails.DefaultCompanyCode,
                    userDetails.DefaultCompanyName,
                    userDetails.DefaultWarehouseId,
                    userDetails.CompanyId,
                    userDetails.ParentCompanyId,

                    userDetails.DefaultWarehouseName,
                    RoleName = userDetails.RoleName,
                    IsActive = userDetails.IsActive,
                  
                    FinancialYearValue = userDetails.FinancialYearValue,
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,

                  
                };

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VerifyOtpAPI] EXCEPTION: {ex.Message}");
                modelResponse.IsSuccess = false;
                modelResponse.Message = ex.Message;
                modelResponse.StatusCode = 500;
                return Ok(modelResponse);
            }
        }



        [HttpPost]
        [AllowAnonymous]
        [Route("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] TokenRequest request)
        {
            var modelResponse = new ModelResponseForLogin();
            try
            {
                // --- Resolve Tenant for RefreshToken ---
                var tenantService = HttpContext.RequestServices.GetRequiredService<TenantResolutionService>();
                var tenantInfo = await tenantService.GetTenantInfoAsync(request.CompanyCode);
                if (tenantInfo == null)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid Company Code or database not mapped.";
                    modelResponse.StatusCode = 401;
                    return Unauthorized(modelResponse);
                }
                HttpContext.Items["Request_TenantConnStr"] = tenantInfo.ConnectionString;
                // ------------------------------------

                var storedToken = await userRepository.GetRefreshTokenAsync(request.UserId, request.RefreshToken);
                if (storedToken == null || storedToken.IsRevoked || storedToken.Expiration < DateTime.UtcNow)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid or expired refresh token.";
                    modelResponse.StatusCode = 401;
                    return Unauthorized(modelResponse);
                }

                var userDetails = userRepository.GetUserDetailsByUserId(request.UserId);
                if (userDetails == null || !userDetails.IsActive)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "User not found or inactive.";
                    modelResponse.StatusCode = 404;
                    return NotFound(modelResponse);
                }

                var encryptedUserId = EncryptionStaticHelper.EncryptToUrlSafeBase64(userDetails.UserId.ToString());
                var encryptedRoleId = EncryptionStaticHelper.EncryptToUrlSafeBase64(userDetails.RoleId.ToString());
                var encryptedDefaultCompanyId = EncryptionStaticHelper.EncryptToUrlSafeBase64(userDetails.DefaultCompanyId.ToString());
                var encryptedLocationId = EncryptionStaticHelper.EncryptToUrlSafeBase64(userDetails.LocationId.ToString());

                var newAccessToken = tokenService.GenerateAccessToken(encryptedUserId, encryptedRoleId, encryptedDefaultCompanyId, encryptedLocationId, userDetails.DefaultCompanyCode);
                var newRefreshToken = tokenService.GenerateRefreshToken();

                // Revoke old refresh token and save new in DB
                await userRepository.RevokeRefreshTokenAsync(request.RefreshToken);

                var newRefreshTokenModel = new RefreshTokenModel()
                {
                    UserId = request.UserId,
                    Token = newRefreshToken,
                    Expiration = DateTime.UtcNow.AddDays(7), // e.g. 7 days expiry
                    IsRevoked = false,
                    CreatedAt = DateTime.UtcNow
                };
                await userRepository.InsertRefreshTokenAsync(newRefreshTokenModel);

                modelResponse.IsSuccess = true;
                modelResponse.Message = "Token refreshed successfully.";
                modelResponse.StatusCode = 200;
                modelResponse.Data = new
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken
                };
                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = ex.Message;
                modelResponse.StatusCode = 500;
                return StatusCode(500, modelResponse);
            }
        }



        //Validate User
        [HttpGet]
        [AllowAnonymous]
        [Route("validate-company/{companyCode}")]
       
        public async Task<IActionResult> ValidateCompanyCodeAsync([FromRoute] string companyCode)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await userRepository.ValidateCompanyCodeAsync(companyCode);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.Data;   // CompanyId
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = ex.Message;
                modelResponse.StatusCode = 500;

                return Ok(modelResponse);
            }
        }


        [Authorize]
        [HttpPost]
        [Route("Logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequestDTO request)
        {
            var modelResponse = new ModelResponse();
            try
            {
                await userRepository.RevokeRefreshTokenAsync(request.RefreshToken);
                modelResponse.IsSuccess = true;
                modelResponse.Message = "Logged out successfully.";
                modelResponse.StatusCode = 200;
                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = ex.Message;
                modelResponse.StatusCode = 500;
                return StatusCode(500, modelResponse);
            }
        }

        [HttpPost]
        [Authorize]
        [Route("Resetpassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordModel model)
            {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
              
                var decryptedUpdateByUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                var response = await userRepository.ChangePasswordAsync(decryptedUpdateByUserId, model.NewPassword, model.OldPassword, decryptedUpdateByUserId);
                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                modelResponse.StatusCode = 500;
                return StatusCode(500, modelResponse);
            }
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllUsersAsync(
       [FromQuery] int pageNumber = 1,
       [FromQuery] int pageSize = 10,
       [FromQuery] string? searchTerm = null,
       [FromQuery] DateTime? startDate = null,
       [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                var decryptedCompanyId = (long)HttpContext.Items["DecryptedCompanyId"]!;

                var result = await userRepository.GetAllUsersAsync(
                    pageNumber, pageSize, decryptedUserId, searchTerm, startDate, endDate,decryptedCompanyId);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.List;
                modelResponse.TotalCount = result.TotalCount;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                modelResponse.StatusCode = 500;
                return StatusCode(500, modelResponse);
            }
        }





        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateUserAsync([FromForm] UserMaster userMaster)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {

                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                userMaster.EntryBy = decryptedUserId.ToString();

                //var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                //userMaster.DefaultCompanyId = decryptedCompanyId;



                if (userMaster.PhotoPath != null && userMaster.PhotoPath.Length > 0)
                {
                    if (!fileService.IsImageFile(userMaster.PhotoPath))
                    {
                        return BadRequest(new { message = "Only image files (jpg, jpeg, png) are allowed." });
                    }

                    var savedFilePath = await fileService.SaveFileAsync(userMaster.PhotoPath);
                    // Replace file object with path string so it can be serialized into XML
                   
                    userMaster.Photo = savedFilePath;
                }
                userMaster.PhotoPath = null;

                var response = await userRepository.CreateUserAsync(userMaster);
                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;
                modelResponse.DocumentId = response.IsSuccessfull ? response.Id.ToString() : null;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                modelResponse.StatusCode = 500;
                return StatusCode(500, modelResponse);
            }
        }

      

      

        [Authorize]
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserByIdAsync([FromRoute] short userId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await userRepository.GetUserByIdAsync(userId);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.Data;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = ex.Message;
                modelResponse.StatusCode = 500;

                return Ok(modelResponse);
            }
        }



        [Authorize]
        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUserAsync([FromForm] UserMaster userMaster)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {


                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                userMaster.UpdateBy = decryptedUserId.ToString();


                //var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                //userMaster.DefaultCompanyId = decryptedCompanyId;

                if (userMaster.PhotoPath != null && userMaster.PhotoPath.Length > 0)
                {
                    if (!fileService.IsImageFile(userMaster.PhotoPath))
                    {
                        return BadRequest(new { message = "Only image files (jpg, jpeg, png) are allowed." });
                    }

                    var savedFilePath = await fileService.SaveFileAsync(userMaster.PhotoPath);
               
                    userMaster.Photo = savedFilePath;
                }
                else
                {
                    userMaster.Photo = null;
                }

                userMaster.PhotoPath = null;


             
              

                var response = await userRepository.UpdateUserAsync(userMaster);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                modelResponse.StatusCode = 500;
                return StatusCode(500, modelResponse);
            }
        }








        [HttpGet("images/{imageName}")]
        [Authorize]
        public async Task<IActionResult> GetImageByImageNameAsync(string imageName)
        {
            var modelResponse = new ModelResponse();


            try
            {



                // Define the path to the folder where images are stored (based on decrypted user ID)
                //string imageFolderPath = Path.Combine(@"C:\Users\admin\Documents\Empower Logics\Uploads\" + encryptedUserId);
                string imageFolderPath = Path.Combine(appSettings.UploadsFolderPath);


                // Check if the image file exists
                string imagePath = Path.Combine(imageFolderPath, imageName);
                if (!System.IO.File.Exists(imagePath))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Image not found.";
                    modelResponse.StatusCode = 404; // Not Found
                    return Ok(modelResponse);
                }

                // Read the image file into a stream asynchronously
                var imageStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
                var mimeType = GetMimeType(imagePath);

                // Return the image as a file response with MIME type based on the image extension
                return File(imageStream, mimeType);
            }
            catch (Exception ex)
            {
                // Log exception details for further analysis
                Console.WriteLine($"Error occurred: {ex.Message}");

                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An unexpected error occurred: {ex.Message}";
                modelResponse.StatusCode = 500; // Internal Server Error
                return Ok(modelResponse);
            }
        }


        private string GetMimeType(string filePath)
        {
            var fileExtension = Path.GetExtension(filePath).ToLower();

            return fileExtension switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".tiff" => "image/tiff",
                ".pdf" => "application/pdf",
                _ => "application/octet-stream",
            };

        }





        


    }



}