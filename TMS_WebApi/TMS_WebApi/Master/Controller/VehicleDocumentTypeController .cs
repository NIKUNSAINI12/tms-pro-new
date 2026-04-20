using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using TMSWebAPI.Master.Repository;

namespace TMSWebAPI.Master.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class VehicleDocumentController : ControllerBase
    {
        private readonly FileService fileService;
        private readonly IVehicleDocumentTypeRepository vehicleDocumentRepository;
        private readonly AppSettings appSettings;

        public VehicleDocumentController(
            IVehicleDocumentTypeRepository _vehicleDocumentRepository,
            FileService _fileService,
            IOptions<AppSettings> _appSettings)
        {
            fileService = _fileService;
            vehicleDocumentRepository = _vehicleDocumentRepository;
            appSettings = _appSettings.Value;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll(string searchTerm = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] DateTime? startDate = null,
         [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {


                var decryptedCompanyId = Convert.ToInt64(HttpContext.Items["DecryptedCompanyId"]);

                var result = await vehicleDocumentRepository.GetAll(searchTerm, pageNumber, pageSize, startDate, endDate ,decryptedCompanyId);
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
        [HttpGet("{vehicleDocumentId}")]
        public async Task<IActionResult> GetById([FromRoute] short vehicleDocumentId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await vehicleDocumentRepository.GetById(vehicleDocumentId);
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


        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] MasterVehicleDocumentType vehicleDocument)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                vehicleDocument.EntryBy = decryptedUserId.ToString();

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                vehicleDocument.CompanyId = decryptedCompanyId;

                if (vehicleDocument.DocumentAttachment != null && vehicleDocument.DocumentAttachment.Length > 0)
                {
                    if (!fileService.IsImageFile(vehicleDocument.DocumentAttachment))
                    {
                        return BadRequest(new { message = "Only image files (jpg, jpeg, png) are allowed." });
                    }
                    var savedFileName = await fileService.SaveFileAsync(vehicleDocument.DocumentAttachment);
                    vehicleDocument.UploadedDocumentName = savedFileName;
                }
                vehicleDocument.DocumentAttachment = null;
                var response = await vehicleDocumentRepository.create(vehicleDocument);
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
        [HttpPut("{vehicleDocumentId}")]
        public async Task<IActionResult> Update([FromRoute] short vehicleDocumentId, [FromForm] MasterVehicleDocumentType vehicleDocument)
        {
            ModelResponse modelResponse = new ModelResponse();
            if (vehicleDocumentId == null || vehicleDocument.VehicleDocumentId == null)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "VehicleDocumentId mismatched. Update failed.";
                return Ok(modelResponse);
            }
            try
            {
                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                vehicleDocument.CompanyId = decryptedCompanyId;

                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // ✅ FIX: Only update file if a NEW file is uploaded
                if (vehicleDocument.DocumentAttachment != null && vehicleDocument.DocumentAttachment.Length > 0)
                {
                    if (!fileService.IsImageFile(vehicleDocument.DocumentAttachment))
                    {
                        return BadRequest(new { message = "Only image files (jpg, jpeg, png) are allowed." });
                    }
                    var savedFileName = await fileService.SaveFileAsync(vehicleDocument.DocumentAttachment);
                    vehicleDocument.UploadedDocumentName = savedFileName;
                }
                // ✅ IMPORTANT: If no new file uploaded, keep the existing UploadedDocumentName
                // DO NOT set it to null

                vehicleDocument.DocumentAttachment = null;
                vehicleDocument.UpdateBy = decryptedUserId.ToString();
                var response = await vehicleDocumentRepository.Update(vehicleDocument);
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