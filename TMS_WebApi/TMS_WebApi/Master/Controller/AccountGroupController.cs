using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AccountGroupController : ControllerBase
    {
        private readonly IAccountGroupRepository AccountGroupRepository;

        public AccountGroupController(IAccountGroupRepository _accountGroupRepository)
        {
            this.AccountGroupRepository = _accountGroupRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateAccountGroupAsync([FromBody] MasterAccountGroup accountGroup)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = HttpContext.Items["DecryptedUserId"] as long?;

                if (decryptedUserId == null)
                    throw new Exception("UserId not found in HttpContext");
                accountGroup.EntryBy = decryptedUserId.Value.ToString();
                //var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                //accountGroup.EntryBy = decryptedUserId.ToString();
                var response = await AccountGroupRepository.CreateAsync(accountGroup);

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
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync(string? SearchText = null, int pageNumber = 1, int pageSize = 10,
        [FromQuery] DateTime? startDate = null,
 [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await AccountGroupRepository.GetAllAsync(SearchText, pageNumber, pageSize, startDate, endDate);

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
        [HttpGet("{AccountGroupId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] short AccountGroupId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await AccountGroupRepository.GetByIdAsync(AccountGroupId);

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
        public async Task<IActionResult> UpdateAccountGroup([FromBody] MasterAccountGroup accountGroup)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                //var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                //accountGroup.UpdateBy = decryptedUserId.ToString();

                var decryptedUserId = HttpContext.Items["DecryptedUserId"] as long?;
                if (decryptedUserId == null)
                    throw new Exception("UserId not found in HttpContext");
                accountGroup.UpdateBy = decryptedUserId.Value.ToString();
                var response = await AccountGroupRepository.UpdateAsync(accountGroup);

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
