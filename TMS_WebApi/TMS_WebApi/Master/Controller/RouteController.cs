using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class RouteController : ControllerBase
    {
        private readonly IRouteRepository routeRepository;

        public RouteController(IRouteRepository _routeRepository)
        {
            this.routeRepository = _routeRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateRouteAsync([FromBody] MasterRoute route)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                route.CompanyId = decryptedCompanyId;
                // ✅ Old Validation Logic
                if (route.RouteDetailList.Count < 2)
                    return BadRequest(new { Message = "Please select minimum two locations" });

                if (!route.IsUseRouteContractAmount)
                {
                    route.FromAmount = 0;
                    route.ToAmount = 0;
                }

                byte index = 0;
                foreach (var detail in route.RouteDetailList)
                    detail.RouteIndex = index++;

                var decryptedUserId = HttpContext.Items["DecryptedUserId"] as long?;
                if (decryptedUserId == null)
                    throw new Exception("UserId not found in HttpContext");

                route.EntryBy = decryptedUserId.Value.ToString();

                var response = await routeRepository.CreateAsync(route);

                modelResponse.IsSuccess = response.IsSuccessfull;
                modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
                modelResponse.Message = response.Message;
                modelResponse.DocumentId = response.IsSuccessfull ? response.Id.ToString() : null;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                return Ok(new ModelResponse()
                {
                    IsSuccess = false,
                    Message = $"An error occurred: {ex.Message}",
                    StatusCode = 500
                });
            }
        }

        [Authorize]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync(string searchTerm = null, [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
            [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
        {

            var decryptedCompanyId = Convert.ToInt64(HttpContext.Items["DecryptedCompanyId"]);

            var result = await routeRepository.GetAllAsync(searchTerm, pageNumber, pageSize, startDate, endDate, decryptedCompanyId);

            return Ok(new ModelResponse()
            {
                IsSuccess = result.IsSuccessfull,
                Message = result.Message,
                Data = result.List,
                TotalCount = result.TotalCount,
                StatusCode = result.IsSuccessfull ? 200 : 400
            });
        }

        [Authorize]
        [HttpGet("{RouteId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] short RouteId)
        {
            var result = await routeRepository.GetByIdAsync(RouteId);

            return Ok(new ModelResponse()
            {
                IsSuccess = result.IsSuccessfull,
                Message = result.Message,
                Data = result.Data,
                StatusCode = result.IsSuccessfull ? 200 : 400
            });
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateRouteAsync([FromBody] MasterRoute route)
        {
            try
            {
                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]);
                route.CompanyId = decryptedCompanyId;

                if (route.RouteDetailList.Count < 2)
                    return BadRequest(new { Message = "Please select minimum two locations" });

                byte index = 0;
                foreach (var detail in route.RouteDetailList)
                    detail.RouteIndex = index++;

                var decryptedUserId = HttpContext.Items["DecryptedUserId"] as long?;
                if (decryptedUserId == null)
                    throw new Exception("UserId not found in HttpContext");

                route.UpdateBy = decryptedUserId.Value.ToString();

                var response = await routeRepository.UpdateAsync(route);

                return Ok(new ModelResponse()
                {
                    IsSuccess = response.IsSuccessfull,
                    Message = response.Message,
                    StatusCode = response.IsSuccessfull ? 200 : 400
                });
            }
            catch (Exception ex)
            {
                return Ok(new ModelResponse()
                {
                    IsSuccess = false,
                    Message = $"An error occurred: {ex.Message}",
                    StatusCode = 500
                });
            }
        }
    }
}
