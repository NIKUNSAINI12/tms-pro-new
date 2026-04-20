using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class PincodeController : ControllerBase
    {
        private readonly IPincodeRepository pincodeRepository;

        public PincodeController(IPincodeRepository _pincodeRepository)
        {
            pincodeRepository = _pincodeRepository;
        }

        // 🔹 GET: api/v1/Pincode
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? searchText = null,
            [FromQuery] string? cityId = null,
            [FromQuery] string? pinCode = null,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
               [FromQuery] DateTime? startDate = null,
       [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                //var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                var result = await pincodeRepository.GetAll(searchText, cityId, pinCode, pageIndex, pageSize,startDate,endDate);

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

        // 🔹 GET: api/v1/Pincode/5
        [Authorize]
        [HttpGet("{pincodeId}")]
        public async Task<IActionResult> GetById([FromRoute] int pincodeId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await pincodeRepository.GetById(pincodeId);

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

        // 🔹 POST: api/v1/Pincode
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] MasterPincode masterPincode)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterPincode.EntryBy = decryptedUserId.ToString();

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                masterPincode.CompanyId = decryptedCompanyId;

                var response = await pincodeRepository.Insert(masterPincode);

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

        // 🔹 PUT: api/v1/Pincode/{id}
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] MasterPincode masterPincode)
        {
            ModelResponse modelResponse = new ModelResponse();

            if (id != masterPincode.PincodeId)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "Update failed: ID mismatch.";
                return Ok(modelResponse);
            }

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterPincode.UpdateBy = decryptedUserId.ToString();

                var response = await pincodeRepository.Update(masterPincode);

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
    }
}
