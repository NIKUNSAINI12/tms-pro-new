using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using static TMSWebAPI.Models.MasterUser;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyRepository companyMasterRepository;
        private readonly AppSettings appSettings;
        private readonly FileService fileService;


        public CompanyController(

            ICompanyRepository _companyMasterRepository,
                        FileService _fileService,

            IOptions<AppSettings> _appSettings)
        {
            companyMasterRepository = _companyMasterRepository;
            fileService = _fileService;

            appSettings = _appSettings.Value;
        }


        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateCompanyAsync([FromForm] CompanyMasterMst company)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                company.EntryBy = decryptedUserId.ToString();

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                company.CompanyId = decryptedCompanyId;


                if (company.CompanyLogoFile != null && company.CompanyLogoFile.Length > 0)
                {
                    if (!fileService.IsImageFile(company.CompanyLogoFile))
                    {
                        return BadRequest(new { message = "Only image files (jpg, jpeg, png) are allowed." });
                    }

                    var savedFilePath = await fileService.SaveFileAsync(company.CompanyLogoFile);
                    // Replace file object with path string so it can be serialized into XML
                    company.CompanyLogoFile = null;
                    company.CompanyLogo = savedFilePath;
                }


                var response = await companyMasterRepository.CreateCompanyAsync(company);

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
        public async Task<IActionResult> GetAllCompanyAsync(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string searchTerm = null,
                   [FromQuery] DateTime? startDate = null,
       [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {

                var decryptedCompanyId = (long)HttpContext.Items["DecryptedCompanyId"]!;
               

                var result = await companyMasterRepository.GetAllCompanyAsync(pageNumber, pageSize, searchTerm, startDate, endDate, decryptedCompanyId);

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
        [HttpGet("{CompanyId}")]
        public async Task<IActionResult> GetVendorByIdAsync([FromRoute] string CompanyId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await companyMasterRepository.GetCompanyByIdAsync(CompanyId);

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
        [HttpPut("{CompanyId}")]
        public async Task<IActionResult> UpdateVendorAsync([FromForm] CompanyMasterMst company)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                company.CompanyId = decryptedCompanyId;

                //if (company.Comp == null)
                //{
                //    modelResponse.IsSuccess = false;
                //    modelResponse.StatusCode = 400;
                //    modelResponse.Message = "VendorId missing. Update failed.";
                //    return Ok(modelResponse);
                //}

                if (company.CompanyLogoFile != null && company.CompanyLogoFile.Length > 0)
                {
                    if (!fileService.IsImageFile(company.CompanyLogoFile))
                    {
                        return BadRequest(new { message = "Only image files (jpg, jpeg, png) are allowed." });
                    }

                    var savedFilePath = await fileService.SaveFileAsync(company.CompanyLogoFile);
                    // Replace file object with path string so it can be serialized into XML
                    company.CompanyLogoFile = null;
                    company.CompanyLogo = savedFilePath;
                }


                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                company.UpdateBy = decryptedUserId.ToString();

                var response = await companyMasterRepository.UpdateCompanyAsync(company);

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

