//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TMSWebAPI.Master.Controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class JobOrderWorkGroupController : ControllerBase
//    {
//    }
//}



// JobOrderWorkGroupController.cs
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
    public class JobOrderWorkGroupController : ControllerBase
    {
        private readonly IJobOrderWorkGroupRepository jobOrderWorkGroupRepository;
        public JobOrderWorkGroupController(IJobOrderWorkGroupRepository _jobOrderWorkGroupRepository)
        {
            this.jobOrderWorkGroupRepository = _jobOrderWorkGroupRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateWorkGroupAsync([FromBody] MasterJobOrderWorkGroup workGroupMaster)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                workGroupMaster.EntryBy = decryptedUserId.ToString();
                var response = await jobOrderWorkGroupRepository.CreateAsync(workGroupMaster);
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
                modelResponse.StatusCode = 500; // Internal Server Error

                return Ok(modelResponse);
            }
        }




        [Authorize]
        [HttpGet("WorkGroupGetAll")]
        public async Task<IActionResult> GetAllAsync(string searchTerm = null,
            [FromQuery] int pageNumber = 1, // Default page number
            [FromQuery] int pageSize = 10, [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null
        // Default page size
        )
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                // Fetch result from repository
                var result = await jobOrderWorkGroupRepository.GetAllAsync(searchTerm, pageNumber, pageSize, startDate, endDate);

                // Assign response to modelResponse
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
                modelResponse.StatusCode = 500; // Internal Server Error

                return Ok(modelResponse);
            }
        }


        [Authorize]
        [HttpGet("{WorkGroupId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] string WorkGroupId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await jobOrderWorkGroupRepository.GetByIdAsync(WorkGroupId);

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
        public async Task<IActionResult> UpdateWorkGroup([FromBody] MasterJobOrderWorkGroup workGroupMaster)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Convert to string before assigning
                workGroupMaster.UpdateBy = decryptedUserId.ToString();

                var response = await jobOrderWorkGroupRepository.UpdateAsync(workGroupMaster);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                modelResponse.StatusCode = 500; // Internal Server Error

                return Ok(modelResponse);
            }
        }
    }
}