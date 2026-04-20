using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class JobOrderTaskController : ControllerBase
    {
        private readonly IJobOrderTaskRepository jobOrderTaskRepository;

        public JobOrderTaskController(IJobOrderTaskRepository _jobOrderTaskRepository)
        {
            this.jobOrderTaskRepository = _jobOrderTaskRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MasterJobOrderTask masterJobOrderTask)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterJobOrderTask.EntryBy = decryptedUserId.ToString();
                var response = await jobOrderTaskRepository.Create(masterJobOrderTask);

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
        public async Task<IActionResult> GetAll([FromQuery] string? searchText, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10,
        [FromQuery] DateTime? startDate = null,
    [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await jobOrderTaskRepository.GetAll(searchText, pageNumber, pageSize, startDate, endDate);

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
        [HttpGet("{taskId}")]
        public async Task<IActionResult> GetById([FromRoute] short taskId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await jobOrderTaskRepository.GetById(taskId);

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

        [Authorize]
        [HttpPut("{taskId}")]
        public async Task<IActionResult> Update([FromRoute] short taskId, [FromBody] MasterJobOrderTask masterJobOrderTask)
        {
            ModelResponse modelResponse = new ModelResponse();

            if (taskId == 0 || masterJobOrderTask.TaskId == 0 || taskId != masterJobOrderTask.TaskId)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "TaskId mismatched. Update failed.";
                return Ok(modelResponse);
            }

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterJobOrderTask.UpdateBy = decryptedUserId.ToString();
                var response = await jobOrderTaskRepository.Update(masterJobOrderTask);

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
