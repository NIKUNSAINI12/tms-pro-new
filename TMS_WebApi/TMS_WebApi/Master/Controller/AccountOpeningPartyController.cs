//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TMSWebAPI.Master.Controller
//{
//    [Route("api/v1/[controller]")]
//    [ApiController]
//    public class AccountOpeningPartyController : ControllerBase
//    {
//    }
//}


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AccountOpeningPartyController : ControllerBase
    {
        private readonly IAccountOpeningPartyRepository accountOpeningPartyRepository;

        public AccountOpeningPartyController(IAccountOpeningPartyRepository _accountOpeningPartyRepository)
        {
            this.accountOpeningPartyRepository = _accountOpeningPartyRepository;
        }


        [Authorize]
        [HttpPost("insertandUpdate")]
        public async Task<IActionResult> CreateAsync([FromBody] MasterAccountOpeningParty accountOpeningParty)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);

                accountOpeningParty.EntryBy = decryptedUserId.ToString();
                accountOpeningParty.CompanyId = decryptedCompanyId;

                var response = await accountOpeningPartyRepository.CreateAsync(accountOpeningParty);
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
        [HttpPost("GetCreditDebit")]
        public async Task<IActionResult> GetAllAsync([FromBody] AccountOpeningPartyCreditDebitRequest request)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await accountOpeningPartyRepository.GetAllAsync(request);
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
        [HttpGet("GetAutoCompleteVendorList")]
        public async Task<IActionResult> GetAutoCompleteVendorList(
    [FromQuery] string vendorCode,
    [FromQuery] byte vendorTypeId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await accountOpeningPartyRepository.GetAutoCompleteVendorList(vendorCode, vendorTypeId);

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
        [HttpGet("GetAutoCompleteDriverList")]
        public async Task<IActionResult> GetAutoCompleteDriverList(
        [FromQuery] string drivername)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await accountOpeningPartyRepository.GetAutoCompleteDriverList(drivername);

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
        [HttpGet("GetAutoCompleteUserList")]
        public async Task<IActionResult> GetAutoCompleteUserList(
        [FromQuery] string UserCode,
        [FromQuery] string UserTypeId = null)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await accountOpeningPartyRepository.GetAutoCompleteUserList(UserCode, UserTypeId);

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
