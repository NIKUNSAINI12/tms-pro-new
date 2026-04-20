using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;


namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CustomerBillFormatController : ControllerBase
    {
        

        private readonly ICustomerBillFormatRepository customerBillFormatRepository;

        public CustomerBillFormatController(ICustomerBillFormatRepository _customerBillFormatRepository)
        {
            this.customerBillFormatRepository = _customerBillFormatRepository;
        }


        [Authorize]
        [HttpPost("Mapping")]
        public async Task<IActionResult>Mapping([FromBody] MasterCustomerBillFormat model)
        {
            ModelResponse response = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                model.EntryBy = decryptedUserId.ToString();
                var result = await customerBillFormatRepository.BillFormatMapping(model);

                response.IsSuccess = result.IsSuccessfull;
                response.StatusCode = result.IsSuccessfull ? 200 : 400;
                response.Message = result.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.StatusCode = 500;
                response.Message = $"An error occurred:{ex.Message}";
                return Ok(response);
            }
        }
    }
}
