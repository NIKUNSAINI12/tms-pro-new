using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class SacController : ControllerBase
    {
        private readonly ISacRepository sacRepository;

        public SacController(ISacRepository _sacRepository)
        {
            sacRepository = _sacRepository;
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
                var result = await sacRepository.GetAll(searchTerm, pageNumber, pageSize, startDate, endDate);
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
        public async Task<IActionResult> GetById([FromRoute] byte id)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await sacRepository.GetById(id);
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
        public async Task<IActionResult> Insert([FromBody] MasterSac masterSac)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {

                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterSac.EntryBy = decryptedUserId.ToString();

                if (!sacRepository.IsSacNameAvailable(masterSac.SacCode, masterSac.SacId))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.StatusCode = 400;
                    modelResponse.Message = "SAC code already exists.";
                    modelResponse.DocumentId = 0.ToString();

                    return BadRequest(modelResponse);
                }
                else if (!sacRepository.IsSacCodeAvailable(masterSac.SacName, masterSac.SacId))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.StatusCode = 400;
                    modelResponse.Message = "SAC name already exists.";
                    modelResponse.DocumentId = 0.ToString();

                    return BadRequest(modelResponse);

                }
                else
                {
                    var response = await sacRepository.Insert(masterSac);

                    modelResponse.IsSuccess = response.IsSuccessfull;
                    modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                    modelResponse.Message = response.Message;
                    modelResponse.DocumentId = response.IsSuccessfull ? response.Id.ToString() : null;

                    return Ok(modelResponse);
                }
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
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] byte id, [FromBody] MasterSac masterSac)
        {
            ModelResponse modelResponse = new ModelResponse();
            //if (id != masterSac.SacId)
            //{
            //    modelResponse.IsSuccess = false;
            //    modelResponse.StatusCode = 400;
            //    modelResponse.Message = "Update failed.";
            //    return Ok(modelResponse);
            //}
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterSac.UpdateBy = decryptedUserId.ToString();

                var response = await sacRepository.Update(masterSac);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;
                modelResponse.DocumentId = response.IsSuccessfull ? response.Id.ToString() : 0.ToString();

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
        [HttpPost("ServiceTypeToSacMapping")]
        public async Task<IActionResult> ServiceTypeToSacMapping([FromBody] IEnumerable<ServiceTypeToSacMapping> mappings)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Add UpdateBy for each mapping
                foreach (var mapping in mappings)
                {
                    mapping.UpdateBy = decryptedUserId.ToString();
                }

                

                var response = await sacRepository.ServiceTypeToSacMappingAsync(mappings);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;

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
        [HttpPost("TransportModeToServiceMapping")]
        public async Task<IActionResult> TransportModeToServiceMapping([FromBody] IEnumerable<TransportModeToServiceMapping> mappings)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Add UpdateBy for each mapping
                foreach (var mapping in mappings)
                {
                    mapping.UpdateBy = decryptedUserId.ToString();
                }

                var response = await sacRepository.TransportModeToServiceMappingAsync(mappings);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;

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


        // GET: api/ServiceTypeToSac
        [Authorize]
        [HttpGet("service-type-to-sac")]
        public async Task<IActionResult> GetServiceTypeToSacMapping()
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await sacRepository.GetServiceTypeToSacMappingg();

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


        // GET: api/TransmodeModeToServiceType
        [Authorize]
        [HttpGet("transportmode-to-service-type")]
        public async Task<IActionResult> GetTransportModeServiceTypeMapping()
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await sacRepository.GetTransportModeServiceTypeMapping();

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



    }
}
