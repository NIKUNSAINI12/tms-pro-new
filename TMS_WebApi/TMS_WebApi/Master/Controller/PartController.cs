//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TMSWebAPI.Master.Controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class PartController : ControllerBase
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
    public class MasterPartController : ControllerBase
    {
        private readonly IPartRepository masterPartRepository;

        public MasterPartController(IPartRepository _masterPartRepository)
        {
            this.masterPartRepository = _masterPartRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateMasterPartAsync([FromBody] MasterPart masterPart)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterPart.EntryBy = decryptedUserId.ToString();
                masterPart.EntryDate = DateTime.Now;

                var response = await masterPartRepository.CreateAsync(masterPart);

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
        [HttpGet("MasterPartGetAll")]
        public async Task<IActionResult> GetAllAsync(
            string SearchText = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await masterPartRepository.GetAllAsync(SearchText, pageNumber, pageSize);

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
        [HttpGet("{PartId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] string PartId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await masterPartRepository.GetByIdAsync(PartId);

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
        [HttpPut]
        public async Task<IActionResult> UpdateMasterPart([FromBody] MasterPart masterPart)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterPart.UpdateBy = decryptedUserId.ToString();
                masterPart.UpdateDate = DateTime.Now;
                masterPart.EntryBy = decryptedUserId.ToString();
                masterPart.EntryDate = DateTime.Now;


                var response = await masterPartRepository.UpdateAsync(masterPart);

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