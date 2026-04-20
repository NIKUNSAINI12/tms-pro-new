using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;
  namespace TMSWebAPI.Master.Controller
    {
        [Route("api/v1/[controller]")]
        [ApiController]
        public class CityController : ControllerBase
        {
            private readonly ICityRepository cityRepository;
            public CityController(ICityRepository _cityRepository)
            {
                this.cityRepository = _cityRepository;

            }


            [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MasterCity masterCity)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterCity.EntryBy = decryptedUserId.ToString();
                var response = await cityRepository.Create(masterCity);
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
        [HttpGet]
        public async Task<IActionResult> GetAll(string searchTerm = null, [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
            [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await cityRepository.GetAll(searchTerm, pageNumber, pageSize, startDate, endDate);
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
        [HttpGet("{cityId}")]
        public async Task<IActionResult> GetById([FromRoute] string cityId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await cityRepository.GetById(cityId);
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
        [HttpPut("{cityId}")]
        public async Task<IActionResult> Update([FromRoute] string cityId, [FromBody] MasterCity masterCity)
        {
            ModelResponse modelResponse = new ModelResponse();
            if (cityId == null || masterCity.CityId == null || cityId != masterCity.CityId)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 400;
                modelResponse.Message = "CityId mismatched.Update failed.";
                return Ok(modelResponse);
            }

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                masterCity.UpdateBy = decryptedUserId.ToString();
                var response = await cityRepository.Update(masterCity);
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



    }
}
