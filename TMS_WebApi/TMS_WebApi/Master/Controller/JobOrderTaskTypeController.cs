//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TMSWebAPI.Master.Controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class JobOrderTaskTypeController : ControllerBase
//    {
//    }
//}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace FAMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class JobOrderTaskTypeController : ControllerBase
    {
        private readonly IJobOrderTaskTypeRepository jobOrderTaskTypeRepository;
        public JobOrderTaskTypeController(IJobOrderTaskTypeRepository _jobOrderTaskTypeRepository)
        {
            this.jobOrderTaskTypeRepository = _jobOrderTaskTypeRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateJobOrderTaskTypeAsync([FromBody] MasterJobOrderTaskType jobOrderTaskTypeMaster)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                jobOrderTaskTypeMaster.EntryBy = decryptedUserId.ToString();
                var response = await jobOrderTaskTypeRepository.CreateAsync(jobOrderTaskTypeMaster);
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
        [HttpGet("TaskTypeGetAll")]
        public async Task<IActionResult> GetAllAsync(string searchText = null,
        [FromQuery] int pageNumber = 1, // Default page number
        [FromQuery] int pageSize = 10, // Default page size
         [FromQuery] DateTime? startDate = null,
    [FromQuery] DateTime? endDate = null
    )
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                // Fetch result from repository
                var result = await jobOrderTaskTypeRepository.GetAllAsync(searchText, pageNumber, pageSize, startDate, endDate);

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
        [HttpGet("{TaskTypeId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] string TaskTypeId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await jobOrderTaskTypeRepository.GetByIdAsync(TaskTypeId);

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
        public async Task<IActionResult> UpdateJobOrderTaskType([FromBody] MasterJobOrderTaskType jobOrderTaskTypeMaster)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Convert to string before assigning
                jobOrderTaskTypeMaster.UpdateBy = decryptedUserId.ToString();

                var response = await jobOrderTaskTypeRepository.UpdateAsync(jobOrderTaskTypeMaster);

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
