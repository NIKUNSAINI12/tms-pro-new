using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ZoneController : ControllerBase
    {
        private readonly IZoneRepository zoneRepository;

        public ZoneController(IZoneRepository _zoneRepository)
        {
            this.zoneRepository = _zoneRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MasterZone masterZone)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterZone.EntryBy = decryptedUserId.ToString();

                var decryptedCompanyId = (long)HttpContext.Items["DecryptedCompanyId"]!;
                masterZone.CompanyId = (byte)decryptedCompanyId;
                var response = await zoneRepository.Create(masterZone);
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
        public async Task<IActionResult> GetAll([FromQuery] string? searchTerm,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
           [FromQuery] DateTime? startDate = null,
       [FromQuery] DateTime? endDate = null)
       {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedCompanyId = (long)HttpContext.Items["DecryptedCompanyId"]!;

                var result = await zoneRepository.GetAll(searchTerm, decryptedCompanyId, pageNumber, pageSize, startDate, endDate);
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
        [HttpGet("{zoneId}")]
        public async Task<IActionResult> GetById([FromRoute] byte zoneId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await zoneRepository.GetById(zoneId);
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
        [HttpPut("{zoneId}")]
        public async Task<IActionResult> Update([FromRoute] byte zoneId, [FromBody] MasterZone masterZone)
        {
            ModelResponse modelResponse = new ModelResponse();
            if (zoneId == 0 || masterZone.ZoneId == 0 || zoneId != masterZone.ZoneId)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "ZoneId mismatched. Update failed.";
                return Ok(modelResponse);
            }

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterZone.UpdateBy = decryptedUserId.ToString();
                var response = await zoneRepository.Update(masterZone);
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