//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TMSWebAPI.Master.Controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class PackagingMeasurementController : ControllerBase
//    {
//    }
//}


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;
using static TMSWebAPI.Models.MasterPackagingMeasurement;

namespace FAMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class PackagingMeasurementController : ControllerBase
    {
        private readonly IPackagingMeasurementRepository packagingMeasurementRepository;
        public PackagingMeasurementController(IPackagingMeasurementRepository _packagingMeasurementRepository)
        {
            this.packagingMeasurementRepository = _packagingMeasurementRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreatePackagingMeasurementAsync([FromBody] MasterPackagingMeasurement packagingMeasurement)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                packagingMeasurement.EntryBy = decryptedUserId.ToString();
                var response = await packagingMeasurementRepository.CreateAsync(packagingMeasurement);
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
        [HttpGet("PackagingMeasurementGetAll")]
        public async Task<IActionResult> GetAllAsync(string SearchText = null,
            [FromQuery] int pageNumber = 1, // Default page number
            [FromQuery] int pageSize = 10 // Default page size
        )
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                // Fetch result from repository
                var result = await packagingMeasurementRepository.GetAllAsync(SearchText, pageNumber, pageSize);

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
        [HttpGet("{PackagingMeasurementId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] string PackagingMeasurementId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await packagingMeasurementRepository.GetByIdAsync(PackagingMeasurementId);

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
        public async Task<IActionResult> UpdatePackagingMeasurement([FromBody] MasterPackagingMeasurement packagingMeasurement)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Convert to string before assigning
                packagingMeasurement.UpdateBy = decryptedUserId.ToString();

                var response = await packagingMeasurementRepository.UpdateAsync(packagingMeasurement);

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