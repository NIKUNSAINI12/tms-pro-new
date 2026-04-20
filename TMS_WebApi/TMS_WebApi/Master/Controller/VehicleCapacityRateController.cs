using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace TMSWebAPI.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class VehicleCapacityRateController : ControllerBase
    {
        private readonly IVehicleCapacityRateRepository vehicleCapacityRateRepository;
        private readonly IUserRepository userRepository;

        public VehicleCapacityRateController(IVehicleCapacityRateRepository _vehicleCapacityRateRepository, IUserRepository _userRepository)
        {
            this.vehicleCapacityRateRepository = _vehicleCapacityRateRepository;
            this.userRepository = _userRepository;
        }

        [HttpGet("GetAll")]
        [Authorize]
        public async Task<IActionResult> GetAllAsync(string? SearchText = null, int pageNumber = 1, int pageSize = 10)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await this.vehicleCapacityRateRepository.GetAllAsync(SearchText, pageNumber, pageSize);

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

        [HttpGet("GetById/{id}")]
        [Authorize]
        public async Task<IActionResult> GetByIdAsync(short id)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await this.vehicleCapacityRateRepository.GetByIdAsync(id);

                if (result.Data == null)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Record is not found.";
                    modelResponse.StatusCode = 404;
                    return Ok(modelResponse);
                }

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.Data;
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

        //[HttpPost("Insert")]
        //[ValidateModel]
        //[Authorize]
        //public async Task<IActionResult> InsertAsync([FromBody] MasterVehicleCapacityRate objMasterVehicleCapacityRate)
        //{
        //    ModelResponse modelResponse = new ModelResponse();
        //    try
        //    {
        //        if (!this.ModelState.IsValid)
        //        {
        //            modelResponse.IsSuccess = false;
        //            modelResponse.Message = "Inserted data is not valid.";
        //            modelResponse.StatusCode = 400;
        //            return Ok(modelResponse);
        //        }
        //        // Get user information from context
        //        var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

        //        // Set EntryBy
        //        objMasterVehicleCapacityRate.EntryBy = decryptedUserId.ToString();

        //        var result = await this.vehicleCapacityRateRepository.InsertAsync(objMasterVehicleCapacityRate);

        //        modelResponse.IsSuccess = result.IsSuccessfull;
        //        modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
        //        modelResponse.Message = result.Message;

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

        [HttpPost("Insert")]
        [ValidateModel]
        [Authorize]
        public async Task<IActionResult> InsertAsync([FromBody] MasterVehicleCapacityRate objMasterVehicleCapacityRate)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                if (!this.ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Inserted data is not valid.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Get user from context
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                objMasterVehicleCapacityRate.EntryBy = decryptedUserId.ToString();
                objMasterVehicleCapacityRate.UpdateBy = decryptedUserId.ToString();
                var result = await this.vehicleCapacityRateRepository.InsertAsync(objMasterVehicleCapacityRate);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;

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
