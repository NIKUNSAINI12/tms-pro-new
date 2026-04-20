using DocumentFormat.OpenXml.ExtendedProperties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository customerRepository;

        public CustomerController(ICustomerRepository _customerRepository)
        {
            customerRepository = _customerRepository;
        }

        [Authorize]
        [HttpGet("GetAutoCompleteCustomerList")]
        public async Task<IActionResult> GetAutoCompleteCustomerList([FromQuery] string customerCode)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);

                var result = await customerRepository.GetAutoCompleteCustomerList(customerCode, decryptedCompanyId);
                modelResponse.IsSuccess = true;
                modelResponse.Message = "Customer list fetched successfully.";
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

                var result = await customerRepository.GetAll(searchTerm, pageNumber, pageSize, startDate, endDate,decryptedCompanyId);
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
        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] MasterCustomer objMasterCustomer)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                objMasterCustomer.EntryBy = decryptedUserId.ToString();


                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                objMasterCustomer.CompanyId = decryptedCompanyId;

                var response = await customerRepository.Insert(objMasterCustomer);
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
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] short id) 
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                if (id <= 0)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid customer ID provided";
                    modelResponse.StatusCode = 400;
                    return BadRequest(modelResponse);
                }

                var result = await customerRepository.GetById(id);
                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.Data;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400; 
                return result.IsSuccessfull ? Ok(modelResponse) : NotFound(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred while retrieving customer: {ex.Message}";
                modelResponse.StatusCode = 500;
                return StatusCode(500, modelResponse);
            }
        }


        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] byte id, [FromBody] MasterCustomer masterCustomer)
        {
            ModelResponse modelResponse = new ModelResponse();
            if (id == null || masterCustomer.CustomerId == null || id != masterCustomer.CustomerId)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "CustomerId mismatched. Update failed.";
                return Ok(modelResponse);
            }
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterCustomer.UpdateBy = decryptedUserId.ToString();

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                masterCustomer.CompanyId = decryptedCompanyId;
                var response = await customerRepository.Update(masterCustomer);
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


        [Authorize]
        [HttpPost("CheckCustomerNameAvailability")]
        public async Task<IActionResult> IsCustomerNameAvailable([FromBody] CustomerNameCheckRequest request)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var isAvailable = await customerRepository.IsCustomerNameAvailableAsync(
                    request.CustomerName,
                    request.CustomerId
                );

                modelResponse.IsSuccess = true;
                modelResponse.StatusCode = 200;
                modelResponse.Message = isAvailable ? "Customer name is available" : "Customer name already exists";
                modelResponse.Data = isAvailable;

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
        [HttpPost("GetModuleRuleByIdAndRuleId")]
        public async Task<IActionResult> GetModuleRuleByIdAndRuleId(
          [FromQuery] byte moduleId,
          [FromQuery] short ruleId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var ruleValue = await customerRepository
                    .GetModuleRuleByIdAndRuleIdAsync(moduleId, ruleId);

                if (string.IsNullOrEmpty(ruleValue))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.StatusCode = 404;
                    modelResponse.Message = "Rule not found";
                }
                else
                {
                    modelResponse.IsSuccess = true;
                    modelResponse.StatusCode = 200;
                    modelResponse.Message = "Success";
                    modelResponse.Data = ruleValue;
                }

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                return StatusCode(500, modelResponse);
            }
        }


        [Authorize]
        [HttpGet("VendorList")]
        public async Task<IActionResult> GetVendorList()
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {

                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                var result = await customerRepository.VendorList(decryptedUserId);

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
        [HttpGet("CustomerGroupddl")]
        public async Task<IActionResult> GetCustomer()
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {

                var decryptedCompanyId = Convert.ToInt64(HttpContext.Items["DecryptedCompanyId"]);

                var result = await customerRepository.CustomerGrouplist(decryptedCompanyId);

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
        [HttpGet("View/{customerId}")]
        public async Task<IActionResult> GetByIdForView([FromRoute] int customerId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await customerRepository.GetByIdAsync(customerId);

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


    }
}
