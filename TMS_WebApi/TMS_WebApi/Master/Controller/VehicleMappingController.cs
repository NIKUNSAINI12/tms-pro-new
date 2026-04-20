using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class VehicleMappingController : ControllerBase
    {
        private readonly IVehicleMappingRepository vehicleMappingRepository;

        public VehicleMappingController(IVehicleMappingRepository _vehicleMappingRepository)
        {
            this.vehicleMappingRepository = _vehicleMappingRepository;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? searchText, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await vehicleMappingRepository.GetAll(searchText, pageNumber, pageSize);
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
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetById([FromRoute] int userId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await vehicleMappingRepository.GetById(userId);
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

        //[Authorize]
        //[HttpPut("{userId}/{VehicleId}")]
        //public async Task<IActionResult> Update([FromRoute] int userId, [FromRoute] int vehicleId, [FromBody] MasterUserVehicleMapping masterUserVehicleMapping)
        //{
        //    ModelResponse modelResponse = new ModelResponse();
        //    if (userId == 0 || VehicleId == 0 || masterUserVehicleMapping.UserId == null || masterUserVehicleMapping.VehicleId == null || userId != masterUserVehicleMapping.UserId || VehicleId != masterUserVehicleMapping.VehicleId)
        //    {
        //        modelResponse.IsSuccess = false;
        //        modelResponse.StatusCode = 400;
        //        modelResponse.Message = "UserId or VehicleId mismatched. Update failed.";
        //        return Ok(modelResponse);
        //    }

        //    try
        //    {
        //        var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
        //        var response = await vehicleMappingRepository.Update(masterUserVehicleMapping);
        //        modelResponse.IsSuccess = response.IsSuccessfull;
        //        modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
        //        modelResponse.Message = response.Message;
        //        return Ok(modelResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        modelResponse.IsSuccess = false;
        //        modelResponse.Message = $"An error occurred: {ex.Message}";
        //        modelResponse.StatusCode = 500;
        //        return Ok(modelResponse);
        //    }
        //}

        [Authorize]
        [HttpPut("{userId}")]
        public async Task<IActionResult> Update([FromRoute] int userId, [FromBody] MasterUserVehicleMapping masterUserVehicleMapping)
        {
            ModelResponse modelResponse = new ModelResponse();
            if (masterUserVehicleMapping == null || userId == 0)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "UserId  invalid. Update failed.";
                return Ok(modelResponse);
            }

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                var response = await vehicleMappingRepository.Update(masterUserVehicleMapping);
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
                return Ok(modelResponse);
            }
        }
    }
}