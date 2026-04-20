using TMSWebAPI.Repository;
using TMSWebAPI.Models;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Helper;
using Microsoft.AspNetCore.Authorization;

namespace TMSWebAPI.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class WarehouseController : ControllerBase
    {
        private readonly IWarehouseRepository warehouseRepository;
        private readonly IUserRepository userRepository;

        public WarehouseController(IWarehouseRepository _warehouseRepository, IUserRepository _userRepository)
        {
            this.warehouseRepository = _warehouseRepository;
            this.userRepository = _userRepository;
        }

        [HttpGet("GetAll")]
        [Authorize]
        public async Task<IActionResult> GetAllAsync(string? SearchText = null, int pageNumber = 1, int pageSize = 10)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await this.warehouseRepository.GetAllAsync(SearchText,pageNumber,pageSize);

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
                var result = await this.warehouseRepository.GetByIdAsync(id);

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

        [HttpPost("Insert")]
        [ValidateModel]
        [Authorize]
        public async Task<IActionResult> InsertAsync([FromBody] MasterWarehouse objMasterWarehouse)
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

                // Get user information from context
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Set EntryBy
                objMasterWarehouse.EntryBy = decryptedUserId.ToString();

                var result = await this.warehouseRepository.InsertAsync(objMasterWarehouse);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;
                modelResponse.DocumentId = result.IsSuccessfull ? result.Id.ToString() : null;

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

        [HttpPut("Update")]
        [ValidateModel]
        [Authorize]
        public async Task<IActionResult> UpdateAsync([FromBody] MasterWarehouse objMasterWarehouse)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                if (!this.ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Updated data is not valid.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Get user information from context
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Set UpdateBy
                objMasterWarehouse.UpdateBy = decryptedUserId.ToString();

                var result = await this.warehouseRepository.UpdateAsync(objMasterWarehouse);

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