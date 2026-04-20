using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class HolidayDateWiseController : ControllerBase
    {
        private readonly IHolidayDateWiseRepository holidayDateWiseRepository;

        public HolidayDateWiseController(IHolidayDateWiseRepository _holidayDateWiseRepository)
        {
            this.holidayDateWiseRepository = _holidayDateWiseRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MasterHolidayDateWise masterHoliday)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterHoliday.UpdateBy = decryptedUserId.ToString(); ;  // Table has UpdateBy, not EntryBy
                var response = await holidayDateWiseRepository.Create(masterHoliday);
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
        public async Task<IActionResult> GetAll([FromQuery] string? searchText, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await holidayDateWiseRepository.GetAll(searchText,pageNumber, pageSize);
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
        [HttpGet("{holidayId}")]
        public async Task<IActionResult> GetById([FromRoute] short holidayId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await holidayDateWiseRepository.GetById(holidayId);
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
        [HttpPut("{holidayId}")]
        public async Task<IActionResult> Update([FromRoute] short holidayId, [FromBody] MasterHolidayDateWise masterHoliday)
        {
            ModelResponse modelResponse = new ModelResponse();
            if (holidayId == 0 || masterHoliday.HolidayId == 0 || holidayId != masterHoliday.HolidayId)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "HolidayId mismatched. Update failed.";
                return Ok(modelResponse);
            }

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterHoliday.UpdateBy = decryptedUserId.ToString(); ;
                var response = await holidayDateWiseRepository.Update(masterHoliday);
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