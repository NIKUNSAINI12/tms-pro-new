using TMSWebAPI.Models;
using TMSWebAPI.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class UserWarehouseMappingController : ControllerBase
    {
        private readonly IUserWarehouseMappingRepository userWarehouseMappingRepository;

        public UserWarehouseMappingController(IUserWarehouseMappingRepository _userWarehouseMappingRepository)
        {
            this.userWarehouseMappingRepository = _userWarehouseMappingRepository;
        }

        [Authorize]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync(
            string SearchText = null,
            [FromQuery] int pageNumber = 1, // Default page number
            [FromQuery] int pageSize = 10   // Default page size
        )
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                // Fetch result from repository
                var result = await userWarehouseMappingRepository.GetAllAsync(SearchText, pageNumber, pageSize);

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
        [HttpGet("{UserId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] short UserId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await userWarehouseMappingRepository.GetByIdAsync(UserId);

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
        public async Task<IActionResult> UpdateUserWarehouseMapping([FromBody] MasterUserWarehouseMapping userWarehouseMapping)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Set UpdateBy for all warehouse mappings
                if (userWarehouseMapping.WarehouseList != null)
                {
                    foreach (var warehouse in userWarehouseMapping.WarehouseList)
                    {
                        warehouse.UpdateBy = (short)decryptedUserId;
                    }
                }

                var response = await userWarehouseMappingRepository.UpdateAsync(userWarehouseMapping);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;
                modelResponse.DocumentId = response.IsSuccessfull ? response.UserId.ToString() : null;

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