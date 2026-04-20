//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TMSWebAPI.Master.Controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class VehicleColdChainRateController : ControllerBase
//    {
//    }
//}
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
    public class VehicleColdChainRateController : ControllerBase
    {
        private readonly IVehicleColdChainRateRepository masterVehicleColdChainRateRepository;

        public VehicleColdChainRateController(IVehicleColdChainRateRepository _masterVehicleColdChainRateRepository)
        {
            this.masterVehicleColdChainRateRepository = _masterVehicleColdChainRateRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> InsertUpdateColdChainRateAsync([FromBody] MasterVehicleColdChainRate masterVehicleColdChainRate)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterVehicleColdChainRate.EntryBy = decryptedUserId.ToString();
                masterVehicleColdChainRate.UpdateBy = decryptedUserId.ToString();

                var response = await masterVehicleColdChainRateRepository.InsertUpdateAsync(masterVehicleColdChainRate);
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

        [Authorize]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync(
            string? SearchText="",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await masterVehicleColdChainRateRepository.GetAllAsync(SearchText, pageNumber, pageSize);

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
        [HttpGet("{VehicleId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] string VehicleId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await masterVehicleColdChainRateRepository.GetByIdAsync(VehicleId);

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
    }
}