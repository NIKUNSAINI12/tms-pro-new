// Controllers/VehicleTypeController.cs
using TMSWebAPI.Models;
using TMSWebAPI.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class VehicleTypeController : ControllerBase
    {
        private readonly IVehicleTypeRepository vehicleTypeRepository;

        public VehicleTypeController(IVehicleTypeRepository _vehicleTypeRepository)
        {
            this.vehicleTypeRepository = _vehicleTypeRepository;
        }



        [Authorize]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] int pageNumber = 1, // Default page number
           [FromQuery] int pageSize = 10,   // Default page size
            string searchTerm = null,
           [FromQuery] DateTime? startDate = null,
           [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedCompanyId = Convert.ToInt64(HttpContext.Items["DecryptedCompanyId"]);

                // Fetch result from repository
                var result = await vehicleTypeRepository.GetAllAsync(pageNumber, pageSize, searchTerm, startDate, endDate, decryptedCompanyId);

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
        [HttpGet("{VehicleTypeId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] byte VehicleTypeId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await vehicleTypeRepository.GetByIdAsync(VehicleTypeId);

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
        [HttpPost]
        public async Task<IActionResult> InsertVehicleType([FromBody] MasterVehicleType vehicleType)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                vehicleType.EntryBy = decryptedUserId.ToString();

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                vehicleType.CompanyId = decryptedCompanyId;

                var response = await vehicleTypeRepository.InsertAsync(vehicleType);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;
                // FIXED: Convert byte Id to string for DocumentId property
                // Issue: Cannot implicitly convert type 'byte' to 'string'
                // Solution: Use .ToString() to convert numeric Id to string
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
        [HttpPut]
        public async Task<IActionResult> UpdateVehicleType([FromBody] MasterVehicleType vehicleType)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                vehicleType.UpdateBy = decryptedUserId.ToString();

                var response = await vehicleTypeRepository.UpdateAsync(vehicleType);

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