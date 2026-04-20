//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TMSWebAPI.Master.Controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AccountController : ControllerBase
//    {
//    }
//}


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountRepository masterAccountRepository;

        public AccountController(IAccountRepository _masterAccountRepository)
        {
            this.masterAccountRepository = _masterAccountRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateAccountAsync([FromBody] MasterAccount account)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                account.EntryBy = decryptedUserId.ToString();

                //var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                //account.CompanyId = decryptedCompanyId;



                var response = await masterAccountRepository.CreateAsync(account);
                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;
                modelResponse.DocumentId = response.IsSuccessfull ? response.Id.ToString() : null;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                return Ok(modelResponse);
            }
        }



        [Authorize]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(
        string? searchText = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await masterAccountRepository.GetAll(
                    searchText,
                    pageNumber,
                    pageSize,
                    startDate,
                    endDate
                );

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;
                modelResponse.TotalCount = result.TotalCount;
                modelResponse.Data = result.List;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                return Ok(modelResponse);
            }
        }


        [Authorize]
        [HttpGet("{AccountId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] string AccountId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await masterAccountRepository.GetByIdAsync(AccountId);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.Data;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message = ex.Message;
                return Ok(modelResponse);
            }
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateAccountAsync([FromBody] MasterAccount account)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                account.UpdateBy = decryptedUserId.ToString();

                var response = await masterAccountRepository.UpdateAsync(account);
                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                return Ok(modelResponse);
            }
        }

        //Chart Of Account

        [Authorize]
        [HttpGet("GetChartOfAccount")]
        public async Task<IActionResult> GetChartOfAccountAsync()
        {
            ModelResponse model = new ModelResponse();
            try
            {
                var list = await masterAccountRepository.GetChartOfAccountAsync();

                model.IsSuccess = true;
                model.StatusCode = 200;
                model.Message = "Chart of Account loaded";
                model.Data = list;   // important

                return Ok(model);
            }
            catch (Exception ex)
            {
                model.IsSuccess = false;
                model.StatusCode = 500;
                model.Message = $"An error occurred: {ex.Message}";
                return Ok(model);
            }
        }

    }
}
