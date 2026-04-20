//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TMSWebAPI.Master.Controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class CustomerAddressController : ControllerBase
//    {
//    }
//}


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CustomerAddressMappingController : ControllerBase
    {
        private readonly ICustomerAddressRepository customerAddressRepository;

        public CustomerAddressMappingController(ICustomerAddressRepository repository)
        {
            this.customerAddressRepository = repository;
        }

        [Authorize]
        [HttpPost("SaveMapping")]
        public async Task<IActionResult> SaveMappingAsync([FromBody] MasterCustomerAddressMapping objMasterCustomerAddressMapping)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                // ✅ Validate
                if (!ModelState.IsValid || objMasterCustomerAddressMapping.CustomerId <= 0 )
                  //  objMasterCustomerAddressMapping.CountryId <= 0 ||
                  //  objMasterCustomerAddressMapping.CityId <= 0
                    
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid Customer Address Mapping request.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }
                objMasterCustomerAddressMapping.AddressList.RemoveAll(m => !m.IsActive);
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                objMasterCustomerAddressMapping.AddressList.ForEach(m =>
                {
                    m.CustomerId = objMasterCustomerAddressMapping.CustomerId;
                    m.EntryBy = decryptedUserId.ToString();
                });

                var response = await customerAddressRepository.SaveMappingAsync(objMasterCustomerAddressMapping);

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
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync(
    string searchTerm = null, [FromQuery] int pageNumber = 1,
   [FromQuery] int pageSize = 10,
   [FromQuery] DateTime? startDate = null,
   [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await customerAddressRepository.GetAllAsync(searchTerm, pageNumber, pageSize, startDate, endDate);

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
        [HttpGet("GetByCustomerIdStateId")]
        public async Task<IActionResult> GetMappingByCustomerIdCityIdAsync(
        [FromQuery] short customerId,
        [FromQuery] short stateId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await customerAddressRepository.GetMappingByCustomerIdCityIdAsync(customerId, stateId);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;

                // ✔ Here is the MAIN fix
                modelResponse.Data = result.Data;   // contains ddlDetails + addressList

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
