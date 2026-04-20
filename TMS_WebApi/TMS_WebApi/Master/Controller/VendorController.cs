//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TMSWebAPI.Master.Controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class VendorController : ControllerBase
//    {
//    }
//}


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using static TMSWebAPI.Models.VendorMaster;

namespace TMSWebAPI.Master.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        private readonly IVendorRepository vendorRepository;
        private readonly AppSettings appSettings;
        private readonly FileService fileService;


        public VendorController(

            IVendorRepository _vendorRepository,
                        FileService _fileService,

            IOptions<AppSettings> _appSettings)
        {
            vendorRepository = _vendorRepository;
            fileService = _fileService;

            appSettings = _appSettings.Value;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateVendorAsync([FromForm] VendorMaster vendor)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                vendor.EntryBy = decryptedUserId.ToString();
                //EntryBy

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                vendor.CompanyId = decryptedCompanyId;

                if (vendor.MasterVendorDetail?.TdsCertificatefile != null && vendor.MasterVendorDetail.TdsCertificatefile.Length > 0)
                {
                    if (!fileService.IsImageFile(vendor.MasterVendorDetail.TdsCertificatefile))
                    {
                        return BadRequest(new { message = "Only image files (jpg, jpeg, png) are allowed." });
                    }

                    var savedFilePath = await fileService.SaveFileAsync(vendor.MasterVendorDetail.TdsCertificatefile);
                    // Replace file object with path string so it can be serialized into XML
                    vendor.MasterVendorDetail.TdsCertificatefile = null;
                    vendor.MasterVendorDetail.TdsCertificate = savedFilePath; // or add another property for path
                }




                var response = await vendorRepository.CreateVendorAsync(vendor);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;
                modelResponse.DocumentId = response.IsSuccessfull ? response.Id.ToString() : null;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                return Ok(modelResponse);
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllVendorsAsync(
         string searchTerm = null, [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {

                var decryptedCompanyId = Convert.ToInt64(HttpContext.Items["DecryptedCompanyId"]);

                var result = await vendorRepository.GetAllVendorAsync(searchTerm, pageNumber, pageSize, startDate, endDate, decryptedCompanyId);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.List;
                modelResponse.TotalCount = result.TotalCount;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message = ex.Message;
                return Ok(modelResponse);
            }
        }






        [Authorize]
        [HttpGet("{VendorId}")]
        public async Task<IActionResult> GetVendorByIdAsync([FromRoute] string VendorId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await vendorRepository.GetVendorByIdAsync(VendorId);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.Data;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message = ex.Message;
                return Ok(modelResponse);
            }
        }



        [Authorize]
        [HttpPut("{VendorId}")]
        public async Task<IActionResult> UpdateVendorAsync([FromForm] VendorMaster vendor)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                //if (vendor.VendorId == null)
                //{
                //    modelResponse.IsSuccess = false;
                //    modelResponse.StatusCode = 400;
                //    modelResponse.Message = "VendorId missing. Update failed.";
                //    return Ok(modelResponse);
                //}

                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                vendor.MasterVendorDetail.UpdateBy = decryptedUserId.ToString();

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                vendor.CompanyId = decryptedCompanyId;

                if (vendor.MasterVendorDetail?.TdsCertificatefile != null && vendor.MasterVendorDetail.TdsCertificatefile.Length > 0)
                {
                    if (!fileService.IsImageFile(vendor.MasterVendorDetail.TdsCertificatefile))
                    {
                        return BadRequest(new { message = "Only image files (jpg, jpeg, png) are allowed." });
                    }

                    var savedFilePath = await fileService.SaveFileAsync(vendor.MasterVendorDetail.TdsCertificatefile);
                    // Replace file object with path string so it can be serialized into XML
                    vendor.MasterVendorDetail.TdsCertificatefile = null;
                    vendor.MasterVendorDetail.TdsCertificate = savedFilePath; // or add another property for path
                }



                var response = await vendorRepository.UpdateVendorAsync(vendor);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                return Ok(modelResponse);
            }
        }
    }
}

