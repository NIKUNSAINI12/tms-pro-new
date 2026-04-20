//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TMSWebAPI.Master.Controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AccountOpeningController : ControllerBase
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
    public class AccountOpeningController : ControllerBase
    {
        private readonly IAccountOpeningRepository accountOpeningRepository;

        public AccountOpeningController(IAccountOpeningRepository _accountOpeningRepository)
        {
            this.accountOpeningRepository = _accountOpeningRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateAccountOpeningAsync([FromBody] MasterAccountOpening accountOpening)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                accountOpening.Details[0].CompanyId = decryptedCompanyId;
                accountOpening.Details.ForEach((AccountOpeningDetail m) => m.EntryBy = decryptedUserId.ToString());

                var response = await accountOpeningRepository.CreateAsync(accountOpening);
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
        [HttpPut]
        public async Task<IActionResult> UpdateAccountOpeningAsync([FromBody] MasterAccountOpening accountOpening)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                accountOpening.UpdateBy = decryptedUserId.ToString();

                var response = await accountOpeningRepository.UpdateAsync(accountOpening);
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


        [Authorize]
        [HttpPost("AccountOpeningGetAll")]
        public async Task<IActionResult> GetAllAsync([FromBody] AccountOpeningRequest request)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                
                var result = await accountOpeningRepository.GetAllAsync(request);
                modelResponse.IsSuccess = true;
                modelResponse.Message = "Data retrieved successfully";
                modelResponse.Data = result;
                modelResponse.StatusCode = 200;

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
        [HttpGet("GetAutoCompleteLocationList")]
        public async Task<IActionResult> GetAutoCompleteLocationList(
        [FromQuery] string LocationCode,
        [FromQuery] string OwnershipTypeId = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await accountOpeningRepository.GetAutoCompleteLocationList(LocationCode, OwnershipTypeId);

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
        [HttpGet("GetAutoCompleteAccountList")]
        public async Task<IActionResult> GetAutoCompleteAccountList([FromQuery] string accountCode)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedLocationId = (long)HttpContext.Items["DecryptedLocationId"]!;

                var result = await accountOpeningRepository.GetAutoCompleteAccountList(
                    accountCode,
                    decryptedLocationId
                );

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


    }
}
