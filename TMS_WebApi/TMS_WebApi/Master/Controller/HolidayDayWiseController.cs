using TMSWebAPI.Models;
using TMSWebAPI.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TMSWebAPI.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class HolidayDayWiseController : ControllerBase
    {
        private readonly IHolidayDayWiseRepository _holidayRepo;

        public HolidayDayWiseController(IHolidayDayWiseRepository holidayRepo)
        {
            _holidayRepo = holidayRepo;
        }

        // ✅ GetAll
        [HttpGet("GetAll")]
        [Authorize]
        public async Task<IActionResult> GetAllAsync(string? SearchText = null, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var result = await _holidayRepo.GetAllAsync(SearchText, pageNumber, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result
                {
                    IsSuccessfull = false,
                    Message = $"Error: {ex.Message}"
                });
            }
        }

        // ✅ Insert
        [HttpPost("Insert")]
        [Authorize]
        public async Task<IActionResult> InsertAsync([FromBody] MasterHolidayDayWise obj)
        {
            if (!ModelState.IsValid)
                return BadRequest(new Result { IsSuccessfull = false, Message = "Invalid data" });

            try
            {
                // UpdateBy logic (Receiver style)
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                obj.DayOfHoliday.ToList().ForEach(m => m.UpdateBy = decryptedUserId.ToString());

                var result = await _holidayRepo.InsertAsync(obj);

                return Ok(new
                {
                    result.IsSuccessfull,
                    result.Message,
                    DocumentId = result.Id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { IsSuccessfull = false, Message = ex.Message });
            }
        }
    }
}
