using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DriverController : ControllerBase
    {
        private readonly IDriverRepository DriverRepository;



        public DriverController(IDriverRepository _DriverRepository)
        {
            this.DriverRepository = _DriverRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateDriverAsync([FromBody] MasterDriver masterDriver)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                if (string.IsNullOrWhiteSpace(masterDriver.VehicleNo))
                    masterDriver.VehicleId = 0;

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                masterDriver.CompanyId = decryptedCompanyId;


                var decryptedUserId = HttpContext.Items["DecryptedUserId"]!;
                masterDriver.EntryBy = decryptedUserId.ToString();
                masterDriver.DocumentDetails = null;

                var response = await DriverRepository.CreateAsync(masterDriver);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;
                modelResponse.DocumentId = response.documentId.ToString();
                modelResponse.DocumentNo = response.documentNo.ToString();

                // modelResponse.DocumentId = response.Id.ToString();   // ✅ DriverId

                return response.IsSuccessfull ? Ok(modelResponse) : BadRequest(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                modelResponse.StatusCode = 500;
                return StatusCode(500, modelResponse);
            }
        }

        [Authorize]
        [HttpPost("DocumentInsert")]
        public async Task<IActionResult> DocumentInsert([FromBody] DriverDocument driverDocument)
        {
            if (driverDocument.DriverId <= 0)
                return BadRequest("DriverId is required");

            if (driverDocument.DocumentTypeId <= 0)
                return BadRequest("Document type required");

            if (string.IsNullOrWhiteSpace(driverDocument.DocumentName))
                return BadRequest("Document name required");

            var response = await DriverRepository.DocumentInsertAsync(driverDocument);

            return Ok(new ModelResponse
            {
                IsSuccess = response.IsSuccessfull,
                StatusCode = 200,
                Message = response.Message
            });
        }


        [Authorize]
        [HttpPost("UploadDocument")]
        public async Task<IActionResult> UploadDocument(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "File missing" });

            try
            {
                var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                var directoryPath = "Storage/Driver";

                if (!Directory.Exists(directoryPath))
                    Directory.CreateDirectory(directoryPath);

                var path = Path.Combine(directoryPath, fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await file.CopyToAsync(stream);

                return Ok(new { fileName });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"File upload failed: {ex.Message}" });
            }
        }

        [Authorize]
        [HttpPut("DocumentUpdate")]
        public async Task<IActionResult> DocumentUpdate([FromBody] DriverDocument driverDocument)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                driverDocument.CompanyId = decryptedCompanyId;
                var driverId = await DriverRepository.DocumentUpdateAsync(driverDocument);

                modelResponse.IsSuccess = true;
                modelResponse.StatusCode = 200;
                modelResponse.Message = "Document updated successfully";
                modelResponse.DocumentId = driverId.ToString();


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
        [HttpGet("DriverGetAll")]
        public async Task<IActionResult> GetAllAsync(
            string searchTerm = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                //var decryptedCompanyId = Convert.ToInt64(HttpContext.Items["DecryptedCompanyId"]);

                var result = await DriverRepository.GetAllAsync(searchTerm, pageNumber, pageSize, startDate, endDate);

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
        [HttpPut]
        public async Task<IActionResult> UpdateDriver([FromBody] MasterDriver masterDriver)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = HttpContext.Items["DecryptedUserId"]!;
                masterDriver.UpdateBy = decryptedUserId.ToString();

                var response = await DriverRepository.UpdateAsync(masterDriver);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;
                modelResponse.DocumentId = response.documentId.ToString();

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
        [HttpGet("{DriverId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] short DriverId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await DriverRepository.GetByIdAsync(DriverId);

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
        [HttpPost("IsDriverNameAvailableByLocation")]
        public async Task<IActionResult> IsDriverNameAvailableByLocation([FromBody] DriverCheckRequest request)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var response = await DriverRepository.IsDriverNameExistByLocationAsync(request.DriverName, request.LocationId);

                modelResponse.IsSuccess = true;
                modelResponse.StatusCode = 200;
                modelResponse.Data = response;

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
        [HttpPost("IsDriverCodeAvailableByLocation")]
        public async Task<IActionResult> IsDriverCodeAvailableByLocation([FromBody] DriverCheckRequest request)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var response = await DriverRepository.IsDriverCodeExistByLocationAsync(request.DriverCode, request.LocationId);

                modelResponse.IsSuccess = true;
                modelResponse.StatusCode = 200;
                modelResponse.Data = response;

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
        [HttpPost("GetAutoCompleteDriverListByLocation")]
        public async Task<IActionResult> GetAutoCompleteDriverListByLocation([FromBody] DriverSearchRequest request)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedLocationId = (long)HttpContext.Items["DecryptedLocationId"]!;
                var response = await DriverRepository.GetAutoCompleteDriverListByLocationAsync(request.DriverName,decryptedLocationId);

                modelResponse.IsSuccess = true;
                modelResponse.StatusCode = 200;
                modelResponse.Data = response;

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
        [HttpPost("GetAutoCompleteDriverCodeListByLocation")]
        public async Task<IActionResult> GetAutoCompleteDriverCodeListByLocation([FromBody] DriverSearchRequest request)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedLocationId = (long)HttpContext.Items["DecryptedLocationId"]!;
                var response = await DriverRepository.GetAutoCompleteDriverCodeListByLocationAsync(request.DriverName, decryptedLocationId);

                modelResponse.IsSuccess = true;
                modelResponse.StatusCode = 200;
                modelResponse.Data = response;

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
        [HttpPost("GetDriverDetailByVehicleId")]
        public async Task<IActionResult> GetDriverDetailByVehicleId([FromBody] DriverVehicleRequest request)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedLocationId = (long)HttpContext.Items["DecryptedLocationId"]!;

                var response = await DriverRepository.GetDriverDetailByVehicleIdAsync(decryptedLocationId, request.VehicleId);

                modelResponse.IsSuccess = true;
                modelResponse.StatusCode = 200;
                modelResponse.Data = response;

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
        [HttpPost("GetLocationListByDriverId")]
        public async Task<IActionResult> GetLocationListByDriverId([FromBody] DriverLocationRequest request)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var response = await DriverRepository.GetLocationListByDriverIdAsync(request.DriverId);

                modelResponse.IsSuccess = true;
                modelResponse.StatusCode = 200;
                modelResponse.Data = response;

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
        [HttpPost("GetDriverListByLocation")]
        public async Task<IActionResult> GetDriverListByLocation()
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedLocationId = (long)HttpContext.Items["DecryptedLocationId"]!;
                // Get from session/context
                var response = await DriverRepository.GetDriverListByLocationAsync(decryptedLocationId);

                modelResponse.IsSuccess = true;
                modelResponse.StatusCode = 200;
                modelResponse.Data = response;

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
        [HttpPost("GetDriverListByTripSheetRule")]
        public async Task<IActionResult> GetDriverListByTripSheetRule([FromBody] TripSheetRuleRequest request)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var locationId = (long)HttpContext.Items["DecryptedLocationId"]!; // Get from session/context
                var response = await DriverRepository.GetDriverListByTripSheetRuleAsync(locationId, request.VehicleId);

                modelResponse.IsSuccess = true;
                modelResponse.StatusCode = 200;
                modelResponse.Data = response;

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
                [HttpPost("IsLocationCodeExist")]
                public IActionResult IsCityNameExist([FromBody] DriverSearchRequest request)
                {
                    var result = DriverRepository.IsLocationCodeExist(request.LocationCode);

                    return Ok(new
                    {
                        isSuccess = true,
                        data = result
                    });
        
                }



        [Authorize]
        [HttpGet("GetAutoCompleteCityList")]
        public async Task<IActionResult> GetAutoCompleteVehicleList(
       [FromQuery] string cityName
      )
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await DriverRepository.GetAutoCompleteCityList(cityName);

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
