//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TMSWebAPI.Contract.Controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class CustomerContractController : ControllerBase
//    {

//    }
//}


using TMSWebAPI.Models; // Replace with your actual namespace
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TMSWebAPI.Contract.Repository;
using TMSWebAPI.Models;
using Microsoft.AspNetCore.Authorization;

namespace TMSWebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CustomerContractController : ControllerBase
    {
        private readonly ICustomerContractRepository _customerContractRepository;

        public CustomerContractController(ICustomerContractRepository customerContractRepository)
        {
            _customerContractRepository = customerContractRepository;
        }

        /// <summary>
        /// Get Rate Inquiry for a Customer
        /// </summary>
         [Authorize]
        [HttpGet("GetRateInquiry")]
        public async Task<IActionResult> GetRateInquiry([FromQuery] short customerId,
      [FromQuery] byte matrixTypeId,
      [FromQuery] short fromLocationId,
     [FromQuery] short toLocationId)
        {
          

            var result = await _customerContractRepository.GetRateInquiryAsync(customerId, matrixTypeId, fromLocationId, toLocationId);

            if (result == null)
                return NotFound("No rate inquiry found for given parameters.");

            return Ok(result);
        }
    }
}
