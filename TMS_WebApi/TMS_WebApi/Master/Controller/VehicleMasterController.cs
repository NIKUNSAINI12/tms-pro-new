// VehicleController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class VehicleController : ControllerBase
    {
        private readonly IVehicleRepository VehicleRepository;

        public VehicleController(IVehicleRepository _VehicleRepository)
        {
            this.VehicleRepository = _VehicleRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateVehicleAsync([FromBody] MasterVehicle vehicleMaster)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                vehicleMaster.MasterVehicleDetail.EntryBy = decryptedUserId.ToString();

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                vehicleMaster.CompanyId = decryptedCompanyId;

                var response = await VehicleRepository.CreateAsync(vehicleMaster);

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
        [HttpGet("VehicleGetAll")]
        public async Task<IActionResult> GetAllAsync(
           string searchTerm = null,
           [FromQuery] int pageNumber = 1, // Default page number
           [FromQuery] int pageSize = 10,   // Default page size
           [FromQuery] DateTime? startDate = null,
           [FromQuery] DateTime? endDate = null,long?companyId=null)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {

                var decryptedCompanyId = Convert.ToInt64(HttpContext.Items["DecryptedCompanyId"]);

                // Fetch result from repository
                var result = await VehicleRepository.GetAllAsync(searchTerm, pageNumber, pageSize, startDate, endDate, decryptedCompanyId);

                // Assign response to modelResponse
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
                modelResponse.StatusCode = 500; // Internal Server Error

                return Ok(modelResponse);
            }
        }




        [Authorize]
        [HttpGet("{VehicleId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] short VehicleId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await VehicleRepository.GetByIdAsync(VehicleId);

                // Since GetByIdAsync returns both master and detail data, we'll combine them
                var combinedData = result.Data;


                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
                modelResponse.Data = combinedData;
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
        [HttpPut]
        public async Task<IActionResult> UpdateVehicle([FromBody] MasterVehicle vehicleMaster)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Convert to string before assigning
                vehicleMaster.MasterVehicleDetail.UpdateBy = decryptedUserId.ToString();

                var response = await VehicleRepository.UpdateAsync(vehicleMaster);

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

        [Authorize]
        [HttpPost("IsVehicleNoAvailable")]
        public async Task<IActionResult> IsVehicleNoAvailable([FromBody] VehicleCheckRequest request)
        {
            var response = await VehicleRepository.IsVehicleNoAvailableAsync(request.VehicleNo, request.VehicleId);
            return Ok(response);
        }





        [Authorize]
        [HttpGet("GetAutoCompleteVehicleList")]
        public async Task<IActionResult> GetAutoCompleteVehicleList(
      [FromQuery] string vehicleNo
     )
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {

                var decryptedCompanyId = Convert.ToInt64(HttpContext.Items["DecryptedCompanyId"]);

                var result = await VehicleRepository.GetAutoCompleteVehicleList(vehicleNo, decryptedCompanyId);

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
        [HttpPost("IsVehicleNoExist")]
        public IActionResult IsVehicleNoExist([FromBody] VehicleCheckRequest request)
        {
            var result = VehicleRepository.IsVehicleNoExist(request.VehicleNo);

            return Ok(new
            {
                isSuccess = true,
                data = result
            });
        }

        //[HttpPost("GetVehicleDetail")]
        //public IActionResult GetVehicleDetail([FromBody] VehicleCheckRequest request)
        //{
        //    var response = VehicleRepository.GetVehicleDetail(request.VehicleNo);
        //    return Ok(response);
        //}









    }
}