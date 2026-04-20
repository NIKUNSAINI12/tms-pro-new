using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace TMSWebAPI.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class DcrController : ControllerBase
    {
        private readonly IDcrRepository dcrRepository;
        private readonly IUserRepository userRepository;

        public DcrController(IDcrRepository _dcrRepository, IUserRepository _userRepository)
        {
            this.dcrRepository = _dcrRepository;
            this.userRepository = _userRepository;
        }

        [HttpPost("InsertDarclDcr")]
        [ValidateModel]
        [Authorize]
        public async Task<IActionResult> InsertDarclDcrAsync([FromBody] List<MasterDcr> objList)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                //// Validate model state for each item in the list
                //for (int i = 0; i < objList.Count; i++)
                //{
                    
                //}

                if (!ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Inserted data is not valid.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Get user information from context
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
               
                // Set EntryBy and CompanyId for each item
                for (int i = 0; i < objList.Count; i++)
                {
                    // Clear specific model state errors as in old controller
                    if (ModelState.ContainsKey($"[{i}].AllotedToName"))
                        ModelState[$"[{i}].AllotedToName"].Errors.Clear();
                    if (ModelState.ContainsKey($"[{i}].DocumentNumber"))
                        ModelState[$"[{i}].DocumentNumber"].Errors.Clear();
                    objList[i].CompanyId =1;  //Here i send the cmpany
                    objList[i].EntryBy = decryptedUserId.ToString(); // Assuming EntryBy is short type
                }

                var result = await this.dcrRepository.DumtcoDcrInsertAsync(objList);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.IsSuccessfull ? "DCR records processed successfully" : null;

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



        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetDetailByDocumentTypeIdAndDocumentNumber([FromQuery] byte documentTypeId,[FromQuery] string seriesFrom)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await this.dcrRepository.GetDetailByDocumentTypeIdAndDocumentNumber(documentTypeId, seriesFrom);

                if (result.Data == null)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Record is not found.";
                    modelResponse.StatusCode = 404;
                    return Ok(modelResponse);
                }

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


        [HttpPost("Split")]
        [ValidateModel]
        [Authorize]
        public async Task<IActionResult> SplitAsync([FromBody] MasterDcr objMasterDcr)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid request data.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Get user info from context
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Set EntryBy, UpdateBy, Dates
                objMasterDcr.EntryBy = decryptedUserId.ToString();
                objMasterDcr.UpdateBy = decryptedUserId.ToString();
                objMasterDcr.AllotedDate = DateTime.Now;
                objMasterDcr.EntryDate = DateTime.Now;

                // Call repository
                var result = await this.dcrRepository.SplitAsync(objMasterDcr);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;
               // modelResponse.DocumentId = result.IsSuccessfull ? result.Id.ToString() : null;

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



        [HttpPost("Reallocate")]
        [ValidateModel]
        [Authorize]
        public async Task<IActionResult> ReallocateAsync([FromBody] MasterDcr objMasterDcr)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid request data.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Get user info from context
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Set update information
                objMasterDcr.UpdateBy = decryptedUserId.ToString();
                objMasterDcr.UpdateDate = DateTime.Now;

                // Call repository
                var result = await this.dcrRepository.ReallocateAsync(objMasterDcr);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;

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









        [HttpGet("GetManagementHistory")]
        [Authorize]
        public async Task<IActionResult> GetManagementHistoryByDocumentTypeIdAndDocumentNumber([FromQuery] byte documentTypeId, [FromQuery] string seriesFrom)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await this.dcrRepository.GetManagementHistoryByDocumentTypeIdAndDocumentNumber(documentTypeId, seriesFrom);

                if (result.Data == null)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "No record found.";
                    modelResponse.StatusCode = 404;
                    return Ok(modelResponse);
                }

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








    }
}