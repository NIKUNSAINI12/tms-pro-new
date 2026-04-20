


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class GstRegistrationController : ControllerBase
    {
        private readonly IGstRepository gstRepository;
        private readonly IStateRepository stateRepository;
        private readonly ICompanyRepository companyRepository;
      //  private readonly ICustomerRepository customerRepository;
        private readonly IVendorRepository vendorRepository;
        private readonly IGeneralRepository generalRepository;

        public GstRegistrationController(IGstRepository _gstRepository,
               IStateRepository _stateRepository,
              ICompanyRepository _companyRepository,
            //  ICustomerRepository _customerRepository,
              IVendorRepository _vendorRepository,
              IGeneralRepository generalRepository)
        {
            this.gstRepository = _gstRepository;
            this.stateRepository = _stateRepository;
            this.companyRepository = _companyRepository;
           // this.customerRepository = _customerRepository;
            this.vendorRepository = _vendorRepository;
            this.generalRepository = generalRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateGstRegistrationAsync([FromBody] GstRegistration objGstRegistration)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                // Validate model state
                if (!ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.StatusCode = 400;
                    modelResponse.Message = "Model validation failed";
                    modelResponse.Data = ModelState.Where(x => x.Value.Errors.Count > 0)
                        .Select(x => new { Field = x.Key, Errors = x.Value.Errors.Select(e => e.ErrorMessage) })
                        .ToList();
                    return Ok(modelResponse);
                }

                // Get user ID from context (equivalent to SessionUtility.LoginUserId)
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                objGstRegistration.EntryBy = decryptedUserId.ToString();

                // Call repository method
                var response = await gstRepository.CreateAsync(objGstRegistration);

                if (response.IsSuccessfull)
                {
                    // Determine status based on OwnerType (similar to your existing logic)
                    string status = objGstRegistration.OwnerType switch
                    {
                        1 => "CompanyGstRegistrationDone",
                        3 => "CustomerGstRegistrationDone",
                        5 => "VendorGstRegistrationDone",
                        _ => "GstRegistrationDone"
                    };

                    modelResponse.IsSuccess = true;
                    modelResponse.StatusCode = 200;
                    modelResponse.Message = response.Message;
                    modelResponse.DocumentId = response.Id.ToString();
                    modelResponse.Data = new
                    {
                        status = status,
                        ownerType = objGstRegistration.OwnerType,
                        ownerCode = objGstRegistration.OwnerCode,
                        gstId = response.Id
                    };
                }
                else
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.StatusCode = 400;
                    modelResponse.Message = response.Message;
                }

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                modelResponse.StatusCode = 500;
                return Ok(modelResponse);
            }
        }


        [Authorize]
        [HttpGet("GetByOwnerId")]
        public async Task<IActionResult> GetByOwnerIdAsync(
            [FromQuery] byte ownerType,
            [FromQuery] long ownerId,
            [FromQuery] string searchText = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await gstRepository.GetAllByOwnerIdAsync(ownerType, ownerId, searchText, pageNumber, pageSize);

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
                return Ok(modelResponse);
            }
        }

        [Authorize]
        [HttpGet("{gstId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] long gstId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await gstRepository.GetByIdAsync(gstId);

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
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateGstRegistrationAsync([FromBody] GstRegistration objGstRegistration)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                // Validate model state
                if (!ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.StatusCode = 400;
                    modelResponse.Message = "Model validation failed";
                    modelResponse.Data = ModelState.Where(x => x.Value.Errors.Count > 0)
                        .Select(x => new { Field = x.Key, Errors = x.Value.Errors.Select(e => e.ErrorMessage) })
                        .ToList();
                    return Ok(modelResponse);
                }

                // Get user ID from context
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                objGstRegistration.UpdateBy = decryptedUserId.ToString();

                var response = await gstRepository.UpdateAsync(objGstRegistration);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;

                if (response.IsSuccessfull)
                {
                    modelResponse.DocumentId = response.Id.ToString();
                }

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                modelResponse.StatusCode = 500;
                return Ok(modelResponse);
            }
        }



        [Authorize]
        [HttpGet("GetAutoCompleteCompany")]
        public async Task<IActionResult> GetAutoCompleteLocationList(
        [FromQuery] string CompanyCode)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await gstRepository.GetAutoCompleteCompanyList(CompanyCode);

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
        [HttpGet("ValidateGSTState")]
        public async Task<IActionResult> ValidateGSTStateAsync(
    [FromQuery] long gstId,
    [FromQuery] long ownerId,
    [FromQuery] long stateId,
    [FromQuery] byte ownerType)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await gstRepository.ValidateGSTStateAsync(
                    gstId, ownerId, stateId, ownerType);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
                modelResponse.Data = null;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                modelResponse.StatusCode = 500;
                return Ok(modelResponse);
            }
        }


        [Authorize]
        [HttpGet("GetAutoCompleteCityNameListByStateId")]
        public async Task<IActionResult> GetAutoCompleteVendorList(
    [FromQuery] short StateId,
    [FromQuery] string CityName)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await gstRepository.GetAutoCompleteCityNameListByStateId(StateId, CityName);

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

        [HttpPost("IsCityNameExist")]
        public IActionResult IsCityNameExist([FromBody] CityNameRequest request)
        {
            var result = gstRepository.IsCityNameExist(request.CityName);

            return Ok(new
            {
                isSuccess = true,
                data = result
            });
        }


    }
}
