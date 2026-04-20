using TMSWebAPI.Models;
using TMSWebAPI.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static TMSWebAPI.Models.MasterAddressMst;

namespace FAMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IAddressRepository addressMasterRepository;
        public AddressController(IAddressRepository _addressMasterRepository)
        {

            this.addressMasterRepository = _addressMasterRepository;

        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateAddressAsync([FromBody] MasterAddressMst addressMaster)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                addressMaster.EntryBy = decryptedUserId.ToString();
                var response = await addressMasterRepository.CreateAsync(addressMaster);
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
                modelResponse.StatusCode = 500; // Internal Server Error

                return Ok(modelResponse);
            }
        }




        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllAsync(string SearchText = null,
              [FromQuery] int pageNumber = 1, // Default page number
              [FromQuery] int pageSize = 10, [FromQuery] DateTime? startDate = null,
              [FromQuery] DateTime? endDate = null
          )




        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                // Fetch result from repository
                var result = await addressMasterRepository.GetAllAsync(SearchText, pageNumber, pageSize, startDate, endDate);

                // Assign response to modelResponse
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
                modelResponse.StatusCode = 500; // Internal Server Error

                return Ok(modelResponse);
            }
        }


        [Authorize]
        [HttpGet("{AddressId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] string AddressId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await addressMasterRepository.GetByIdAsync(AddressId);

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
        [HttpPut("{AddressId}")]
        public async Task<IActionResult> UpdateAddress(short AddressId, [FromBody] MasterAddressMst addressMaster)
        {
            ModelResponse modelResponse = new ModelResponse();

            // Validate AddressId
            if (AddressId <= 0)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "Invalid AddressId";
                return BadRequest(modelResponse);
            }

            // Ensure AddressId in body matches route parameter
            if (addressMaster.AddressId.HasValue && addressMaster.AddressId.Value != AddressId)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "AddressId mismatch between route and body";
                return BadRequest(modelResponse);
            }

            // Set AddressId from route
            addressMaster.AddressId = AddressId;

            try
            {
                // Get current user ID
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Convert userId to short for UpdateBy (since UpdateBy is SMALLINT in DB)
                if (decryptedUserId > short.MaxValue)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.StatusCode = 400;
                    modelResponse.Message = "User ID exceeds maximum allowed value";
                    return BadRequest(modelResponse);
                }

                addressMaster.UpdateBy = ((short)decryptedUserId).ToString();

                // Call repository
                var response = await addressMasterRepository.UpdateAsync(addressMaster);

                // Prepare response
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



    }
}
