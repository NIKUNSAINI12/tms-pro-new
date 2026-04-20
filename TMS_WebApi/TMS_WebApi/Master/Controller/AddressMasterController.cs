using TMSWebAPI.Models;
using TMSWebAPI.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static TMSWebAPI.Models.AddressMasterMst;

namespace FAMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AddressMasterController : ControllerBase
    {
        private readonly IAddressMasterRepository addressMasterRepository;
        public AddressMasterController(IAddressMasterRepository _addressMasterRepository)
        {

            this.addressMasterRepository = _addressMasterRepository;

        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateAddressAsync([FromBody] AddressMasterMst addressMaster)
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
        [HttpGet("AddressGetAll")]
        public async Task<IActionResult> GetAllAsync(string SearchText = null,
            [FromQuery] int pageNumber = 1, // Default page number
            [FromQuery] int pageSize = 10
        // Default page size
        )
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                // Fetch result from repository
                var result = await addressMasterRepository.GetAllAsync(SearchText, pageNumber, pageSize);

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
        [HttpPut]
        public async Task<IActionResult> UpdateBranch( [FromBody] AddressMasterMst addressMaster)
        {
            ModelResponse modelResponse = new ModelResponse();

            //check GeoId passed are same
           // if (BranchId == null || branchMaster.BranchId == null || BranchId != branchMaster.BranchId)

            ////if ( branchMaster.BranchId == null)
            //{
            //    modelResponse.IsSuccess = false;
            //    modelResponse.StatusCode = 400;
            //    modelResponse.Message = "BranchId mismatched.Update failed.";
            //    return Ok(modelResponse);
            //}

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Convert to string before assigning
                addressMaster.UpdateBy = decryptedUserId.ToString();

                var response = await addressMasterRepository.UpdateAsync(addressMaster);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;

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




    }
}
