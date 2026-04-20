using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class FlightController : ControllerBase
    {
        private readonly IFlightRepository flightRepository;

        public FlightController(IFlightRepository _flightRepository)
        {
            this.flightRepository = _flightRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateFlightAsync([FromBody] MasterFlight flight)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                if (flight.FlightId <= 0)
                {
                    flight.EntryBy = decryptedUserId.ToString();
                    // assign TransitId same as old logic
                    short num = 0;
                    for (short i = 0; i < flight.Details.Count; i++)
                    {
                        flight.Details[i].TransitId = (short)(i + 1);
                    }

                    var response = await flightRepository.CreateAsync(flight);
                    modelResponse.IsSuccess = response.IsSuccessfull;
                    modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                    modelResponse.Message = response.Message;
                    modelResponse.DocumentId = response.IsSuccessfull ? response.Id.ToString() : null;
                }
                else
                {
                    flight.UpdateBy = decryptedUserId.ToString();

                    var response = await flightRepository.UpdateAsync(flight);
                    modelResponse.IsSuccess = response.IsSuccessfull;
                    modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                    modelResponse.Message = response.Message;
                    modelResponse.DocumentId = flight.FlightId.ToString();
                }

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
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync(string? SearchText = null,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await flightRepository.GetAllAsync(SearchText, pageIndex, pageSize);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;
                modelResponse.TotalCount = result.TotalCount;
                modelResponse.Data = result.List;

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
        [HttpGet("{FlightId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] short FlightId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await flightRepository.GetByIdAsync(FlightId);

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
        [HttpGet("GetFlightDetail/{FlightId}")]
        public async Task<IActionResult> GetFlightDetailAsync([FromRoute] short FlightId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await flightRepository.GetFlightDetailAsync(FlightId);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.List;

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
