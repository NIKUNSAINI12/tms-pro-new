using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/V1/[controller]")]
    [ApiController]
    public class CustomerGroupController : ControllerBase
    {
        private readonly ICustomerGroupRepository customerGroupRepository;

        public CustomerGroupController(ICustomerGroupRepository _customerGroupRepository)
        {
            this.customerGroupRepository = _customerGroupRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] MasterCustomerGroup masterCustomerGroup)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterCustomerGroup.EntryBy = decryptedUserId.ToString();

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                masterCustomerGroup.CompanyId = decryptedCompanyId;



                var response = await customerGroupRepository.Insert(masterCustomerGroup);
                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;
                modelResponse.DocumentId = response.IsSuccessfull ? response.Id?.ToString() : null;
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
        public async Task<IActionResult> GetAll(string searchTerm = null, [FromQuery] int pageNumber = 1,
      [FromQuery] int pageSize = 10,
      [FromQuery] DateTime? startDate = null,
      [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedCompanyId = Convert.ToInt32(HttpContext.Items["DecryptedCompanyId"]);


                var result = await customerGroupRepository.GetAll(searchTerm, pageNumber, pageSize, startDate, endDate, decryptedCompanyId);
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
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] string id)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await customerGroupRepository.GetById(id);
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
        public async Task<IActionResult> Update([FromRoute] string id, [FromBody] MasterCustomerGroup masterCustomerGroup)
        {
            ModelResponse modelResponse = new ModelResponse();
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(masterCustomerGroup.GroupCode) || id != masterCustomerGroup.GroupCode)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "GroupCode mismatched. Update failed.";
                return Ok(modelResponse);
            }

            try
            {
                     var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                masterCustomerGroup.CompanyId = decryptedCompanyId;

                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterCustomerGroup.UpdateBy = decryptedUserId.ToString();
                var response = await customerGroupRepository.Update(masterCustomerGroup);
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
