using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly IStateRepository stateRepository;
        public StateController(IStateRepository _stateRepository)
        {
            this.stateRepository = _stateRepository;

        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MasterState masterState)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterState.EntryBy = decryptedUserId.ToString();
                var response = await stateRepository.Create(masterState);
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
                modelResponse.StatusCode = 500;

                return Ok(modelResponse);
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll(string searchTerm = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] DateTime? startDate = null,
     [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await stateRepository.GetAll(searchTerm, pageNumber, pageSize, startDate, endDate);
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
        [HttpGet("{stateId}")]
        public async Task<IActionResult> GetById([FromRoute] string stateId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await stateRepository.GetById(stateId);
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
        [HttpPut("{stateId}")]
        public async Task<IActionResult> Update([FromRoute] string stateId, [FromBody] MasterState masterState)
        {
            ModelResponse modelResponse = new ModelResponse();
            if (stateId == null || masterState.StateId == null || stateId != masterState.StateId)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "StateId mismatched. Update failed.";
                return Ok(modelResponse);
            }

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterState.UpdateBy = decryptedUserId.ToString();
                var response = await stateRepository.Update(masterState);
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


        [HttpGet("CheckIsStateOrUnionTerritory")]
        public IActionResult CheckIsStateOrUnionTerritory([FromQuery] short stateId)
        {
            var result = stateRepository.CheckIsStateOrUnionTerritory(stateId);

            return Ok(new
            {
                IsSuccess = true,
                Message = "Data fetched successfully",
                Data = result
            });
        }





    }
}
