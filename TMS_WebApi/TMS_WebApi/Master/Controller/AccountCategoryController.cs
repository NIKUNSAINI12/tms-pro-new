using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AccountCategoryController : ControllerBase
    {
        private readonly IAccountCategoryRepository AccountCategoryRepository;

        public AccountCategoryController(IAccountCategoryRepository _accountCategoryRepository)
        {
            this.AccountCategoryRepository = _accountCategoryRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateAccountCategoryAsync([FromBody] MasterAccountCategory accountCategory)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = HttpContext.Items["DecryptedUserId"] as long?;
                if (decryptedUserId == null)
                    throw new Exception("UserId not found in HttpContext");
                accountCategory.EntryBy = decryptedUserId.Value.ToString();

                var response = await AccountCategoryRepository.CreateAsync(accountCategory);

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
        public async Task<IActionResult> GetAllAsync(string? SearchText = null, int pageNumber = 1, int pageSize = 10)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await AccountCategoryRepository.GetAllAsync(SearchText, pageNumber, pageSize);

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
        [HttpGet("{AccountCategoryId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] short AccountCategoryId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await AccountCategoryRepository.GetByIdAsync(AccountCategoryId);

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
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAccountCategory([FromRoute] byte id, [FromBody] MasterAccountCategory accountCategory)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                if (id == null || accountCategory.AccountCategoryId == null || id != accountCategory.AccountCategoryId)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.StatusCode = 400;
                    modelResponse.Message = "AccountCategoryId mismatched. Update failed.";
                    return Ok(modelResponse);
                }

                var decryptedUserId = HttpContext.Items["DecryptedUserId"] as long?;
                if (decryptedUserId == null)
                    throw new Exception("UserId not found in HttpContext");
                accountCategory.UpdateBy = decryptedUserId.Value.ToString();

                var response = await AccountCategoryRepository.UpdateAsync(accountCategory);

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
