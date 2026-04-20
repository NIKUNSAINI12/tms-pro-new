// Controller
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
    public class FuelSurchargeRevisionController : ControllerBase
    {
        private readonly IFuelSurchargeRevisionRepository fuelSurchargeRevisionRepository;
        

        public FuelSurchargeRevisionController(IFuelSurchargeRevisionRepository _fuelSurchargeRevisionRepository)
        {
            this.fuelSurchargeRevisionRepository = _fuelSurchargeRevisionRepository;
        }

        [HttpGet("GetAll")]
        [Authorize]
        public async Task<IActionResult> GetAllAsync(string? SearchText="", int pageNumber = 1, int pageSize = 10)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await this.fuelSurchargeRevisionRepository.GetAllAsync(SearchText, pageNumber, pageSize);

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
                var result = await this.fuelSurchargeRevisionRepository.GetByIdAsync(id);

                if (result.Data == null)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Record not found.";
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
        [Authorize]
        public async Task<IActionResult> InsertAsync([FromBody] FuelSurchargeRevision objFuelSurchargeRevision)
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
                objFuelSurchargeRevision.EntryBy = decryptedUserId.ToString();

                var result = await this.fuelSurchargeRevisionRepository.InsertAsync(objFuelSurchargeRevision);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;
                modelResponse.DocumentId = result.Id.ToString();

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
        public async Task<IActionResult> UpdateAsync([FromBody] FuelSurchargeRevision objFuelSurchargeRevision)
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
                objFuelSurchargeRevision.UpdateBy = decryptedUserId.ToString();

                var result = await this.fuelSurchargeRevisionRepository.UpdateAsync(objFuelSurchargeRevision);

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