using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.Design;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace TMSWebAPI.Master.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class LaneController : ControllerBase
    {
        private readonly ILaneRepository laneRepository;


        public LaneController(ILaneRepository _laneRepository)
        {
            this.laneRepository = _laneRepository;
        }





        [HttpGet("GetList")]
        [Authorize]
        public async Task<IActionResult> GetLaneList(short customerId, bool? isActive, byte companyId = 1)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await laneRepository.GetLaneListAsync( customerId, isActive,companyId);

                if (result.Data == null || result.Data.Count == 0)
                {
                    modelResponse.IsSuccess = result.IsSuccessfull;
                    modelResponse.Message = "No records found.";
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
        public async Task<IActionResult> InsertLane([FromBody] Lane lane, long CompanyId=1)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                lane.LaneDetails.RemoveAll(r => r.LaneId == "0" || r.LaneId == null);
                if (!ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid request data.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Get User Info from Context
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                lane.LaneDetails.ForEach(m => m.EntryBy = decryptedUserId.ToString());
              

                var result = await laneRepository.InsertLaneAsync(CompanyId,lane.CustomerId,lane);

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
