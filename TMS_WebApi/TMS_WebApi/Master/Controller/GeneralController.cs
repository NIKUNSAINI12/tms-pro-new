using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class GeneralController : ControllerBase
    {
        private readonly IGeneralRepository generalRepository;



        public GeneralController(IGeneralRepository _generalRepository)

        {
            generalRepository = _generalRepository;
        }


        [Authorize]
        [HttpGet("IsValueAvailable/{fieldName}")]
        public async Task<IActionResult> IsValueAvailableAsync([FromRoute] string fieldName, [FromQuery] string fieldValue, [FromQuery] string? generalId = null, [FromQuery] string? referenceId = null)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = HttpContext.Items["DecryptedUserId"]!.ToString(); // Retrieve the user ID
                var encryptedUserId = HttpContext.Items["EncryptedUserId"]?.ToString(); // Retrieve encryptedUserId-string


                var decryptedCompanyId = ((long)HttpContext.Items["DecryptedCompanyId"]!);


                if (string.IsNullOrWhiteSpace(fieldName) || string.IsNullOrWhiteSpace(fieldValue))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "FieldName and FieldValue are required.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }



                Result result = await generalRepository.IsValueAvailableAsync(decryptedUserId, fieldName, fieldValue, generalId, referenceId, decryptedCompanyId);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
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




        //[Authorize]
        //[HttpGet("IsValueAvailable/{fieldName}")]       
        //public async Task<IActionResult> IsValueAvailableAsync([FromRoute] string fieldName, [FromQuery] string fieldValue, [FromQuery] string? generalId = null)
        //{
        //    ModelResponse modelResponse = new ModelResponse();

        //    try
        //    {
        //        var decryptedUserId = HttpContext.Items["DecryptedUserId"]!.ToString(); // Retrieve the user ID
        //        var encryptedUserId = HttpContext.Items["EncryptedUserId"]?.ToString(); // Retrieve encryptedUserId-string



        //        if (string.IsNullOrWhiteSpace(fieldName) || string.IsNullOrWhiteSpace(fieldValue))
        //        {
        //            modelResponse.IsSuccess = false;
        //            modelResponse.Message = "FieldName and FieldValue are required.";
        //            modelResponse.StatusCode = 400;
        //            return Ok(modelResponse);
        //        }



        //        Result result = await generalRepository.IsValueAvailableAsync(decryptedUserId, fieldName, fieldValue, generalId);

        //        modelResponse.IsSuccess = result.IsSuccessfull;
        //        modelResponse.Message = result.Message;
        //        modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;

        //        return Ok(modelResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        modelResponse.IsSuccess = false;
        //        modelResponse.Message = ex.Message;
        //        modelResponse.StatusCode = 500;
        //        return Ok(modelResponse);
        //    }
        //}

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllCodeTypesAsync(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {


                var result = await generalRepository.GetCodeTypesListAsync(
                    pageNumber, pageSize, searchTerm, startDate, endDate);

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
                return StatusCode(500, modelResponse);
            }
        }


        [HttpGet("GetListBasedOnCodeType")]
        [Authorize]
        public async Task<IActionResult> GetListBasedOnCodeTypeAsync(
     [FromQuery] string codeTypeId,
     [FromQuery] int pageNumber = 1,
     [FromQuery] int pageSize = 10,
     [FromQuery] string? searchTerm = null,
     [FromQuery] DateTime? startDate = null,
     [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedCompanyId = ((long)HttpContext.Items["DecryptedCompanyId"]!);

                if (string.IsNullOrEmpty(codeTypeId))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "CodeTypeId is required.";
                    modelResponse.StatusCode = 400;
                    return BadRequest(modelResponse);
                }

                var result = await generalRepository.GetListBasedOnCodeTypeAsync(
                    codeTypeId, pageNumber, pageSize, searchTerm, startDate, endDate, decryptedCompanyId);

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
                return StatusCode(500, modelResponse);
            }
        }




        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateMasterGeneralAsync([FromBody] MasterGeneral masterGeneral)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]!);

                masterGeneral.CompanyId = decryptedCompanyId;
                // Convert to short before assigning
                masterGeneral.EntryBy = decryptedUserId.ToString();

                var response = await generalRepository.CreateMasterGeneralAsync(masterGeneral);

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
        [HttpPut("{codeId}")]
        public async Task<IActionResult> UpdateMasterGeneralAsync([FromRoute] string codeId, [FromBody] MasterGeneral masterGeneral)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]!);

                masterGeneral.CompanyId = decryptedCompanyId;
                // Check if codeId and masterGeneral.CodeId are valid and matching
                if (string.IsNullOrEmpty(codeId) || masterGeneral.CodeId == null || codeId != masterGeneral.CodeId.ToString())
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.StatusCode = 400;
                    modelResponse.Message = "CodeId mismatched. Update failed.";
                    return Ok(modelResponse);
                }

                if (string.IsNullOrEmpty(masterGeneral.CodeTypeId))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.StatusCode = 400;
                    modelResponse.Message = "CodeTypeId is required. Update failed.";
                    return Ok(modelResponse);
                }

                var decryptedUserId = HttpContext.Items["DecryptedUserId"]!.ToString(); // Retrieve the decrypted user ID from context
                masterGeneral.UpdateBy = decryptedUserId; // Assign UpdateBy with decryptedUserId

                var response = await generalRepository.UpdateMasterGeneralAsync(masterGeneral);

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


        [HttpGet("IsValueAvailableInLSPGeneral/{codeDescription}")]
        [Authorize]
        public async Task<IActionResult> IsValueAvailableInLSPGeneralAsync([FromRoute] string codeDescription, [FromQuery] string codeTypeId, [FromQuery] string? codeId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = HttpContext.Items["DecryptedUserId"]?.ToString();

                if (string.IsNullOrWhiteSpace(codeDescription) || string.IsNullOrWhiteSpace(codeTypeId))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "CodeDescription and CodeTypeId are required.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                Result result = await generalRepository.IsValueAvailableInLSPGeneralAsync(codeDescription, codeTypeId, codeId);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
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



        [HttpGet("{codeId}/{codeTypeId}")]
        [Authorize]
        public async Task<IActionResult> GetMasterGeneralByIdAsync([FromRoute] string codeId, [FromRoute] string codeTypeId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await generalRepository.GetMasterGeneralByIdAsync(codeId, codeTypeId);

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




        [HttpGet("GetDdlListBasedOnCodeType")]
        [Authorize]
        public async Task<IActionResult> GetDdlListBasedOnCodeTypeAsync([FromQuery] string codeTypeId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedCompanyId = ((long)HttpContext.Items["DecryptedCompanyId"]!);

                if (string.IsNullOrEmpty(codeTypeId))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "CodeTypeId is required.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                var result = await generalRepository.GetDdlListBasedOnCodeTypeAsync(codeTypeId, decryptedCompanyId);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.List;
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


        //[HttpGet("GetDdlList")]
        //[Authorize]
        //public async Task<IActionResult> GetDdlListAsync([FromQuery] string fieldName, [FromQuery] int? referenceId)
        //{
        //    ModelResponse modelResponse = new ModelResponse();

        //    try
        //    {
        //        // Validate the fieldName parameter
        //        if (string.IsNullOrEmpty(fieldName))
        //        {
        //            modelResponse.IsSuccess = false;
        //            modelResponse.Message = "FieldName is required.";
        //            modelResponse.StatusCode = 400;
        //            return Ok(modelResponse);
        //        }

        //        // Fetch the dropdown list data based on the fieldName and optional referenceId
        //        var result = await generalRepository.GetDdlListAsync(fieldName, referenceId);

        //        // Set the response model
        //        modelResponse.IsSuccess = result.IsSuccessfull;
        //        modelResponse.Message = result.Message;
        //        modelResponse.Data = result.Data;
        //        modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;

        //        return Ok(modelResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle any exception that occurs and return a failed response
        //        modelResponse.IsSuccess = false;
        //        modelResponse.Message = ex.Message;
        //        modelResponse.StatusCode = 500;
        //        return Ok(modelResponse);
        //    }
        //}


        [HttpGet("GetDdlList")]
        [Authorize]
        public async Task<IActionResult> GetDdlListAsync([FromQuery] string fieldName, [FromQuery] int? referenceId, [FromQuery] bool? extraColumnNeed = false)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {

                // NEW: Extract CompanyId from HttpContext
                var decryptedCompanyId = ((long)HttpContext.Items["DecryptedCompanyId"]!);
                //var companyId = Convert.ToInt32(decryptedCompanyId).ToString();


                // Validate the fieldName parameter
                if (string.IsNullOrEmpty(fieldName))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "FieldName is required.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Fetch the dropdown list data based on the fieldName and optional referenceId
                var result = await generalRepository.GetDdlListAsync(fieldName, referenceId, extraColumnNeed, decryptedCompanyId);

                // Set the response model
                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.Data;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                // Handle any exception that occurs and return a failed response
                modelResponse.IsSuccess = false;
                modelResponse.Message = ex.Message;
                modelResponse.StatusCode = 500;
                return Ok(modelResponse);
            }
        }




    }
}
