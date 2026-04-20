using TMSWebAPI.Models;
using TMSWebAPI.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class RouteCityWiseController : ControllerBase
    {
        private readonly IRouteCityWiseRepository routeCityWiseRepository;

        public RouteCityWiseController(IRouteCityWiseRepository _routeCityWiseRepository)
        {
            this.routeCityWiseRepository = _routeCityWiseRepository;
        }

        [Authorize]
        [HttpGet("{RouteId?}")]
        public async Task<IActionResult> GetRouteForEdit([FromRoute] short? RouteId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                MasterRouteCityWise masterRouteCityWise = new MasterRouteCityWise();

                if (RouteId.HasValue && RouteId.Value > 0)
                {
                    var result = await routeCityWiseRepository.GetByIdAsync(RouteId.Value);
                    if (result.IsSuccessfull && result.Data != null)
                    {
                        masterRouteCityWise = result.Data;
                    }
                }

                // Ensure minimum two detail records (like your old controller)
                if (masterRouteCityWise.RouteDetailList.Count == 0)
                {
                    masterRouteCityWise.RouteDetailList.Add(new MasterRouteCityWiseDetail());
                    masterRouteCityWise.RouteDetailList.Add(new MasterRouteCityWiseDetail());
                }

                modelResponse.IsSuccess = true;
                modelResponse.Message = "Route data retrieved successfully";
                modelResponse.Data = masterRouteCityWise;
                modelResponse.StatusCode = 200;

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
        [HttpPost("Insert")]
        public async Task<IActionResult> InsertRoute([FromBody] MasterRouteCityWise routeMaster)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                

                // Apply business logic from your old controller
                routeMaster.DriverAdvanceAmount = 0;
                routeMaster.FuelQuantity = 0;

                // Validate minimum two locations
                if (routeMaster.RouteDetailList == null || routeMaster.RouteDetailList.Count < 2)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.StatusCode = 400;
                    modelResponse.Message = "Please select minimum two locations";
                    return Ok(modelResponse);
                }

                // Set RouteIndex for detail records
                byte routeIndex = 0;
                foreach (var routeDetail in routeMaster.RouteDetailList)
                {
                    routeDetail.RouteIndex = routeIndex++;
                }

                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Set audit fields based on operation type
                if (routeMaster.RouteId == 0)
                {
                    // Insert operation
                    routeMaster.EntryBy = decryptedUserId.ToString();
                    routeMaster.EntryDate = DateTime.Now;
                }
                else
                {
                    // Update operation
                    routeMaster.UpdateBy = decryptedUserId.ToString();
                    routeMaster.UpdateDate = DateTime.Now;
                }

                var response = await routeCityWiseRepository.InsertAsync(routeMaster);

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
        [HttpGet("RouteCityWiseGetAll")]
        public async Task<IActionResult> GetAllAsync(
            string SearchText = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10
        )
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await routeCityWiseRepository.GetAllAsync(SearchText, pageNumber, pageSize);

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









        [HttpGet("StandardRouteChargeView")]
        [Authorize]
        public async Task<IActionResult> StandardRouteChargeView(short routeId, int vehicleTypeId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await routeCityWiseRepository.StandardRouteChargeView(routeId, vehicleTypeId);

                if (result.Data == null)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Record not found.";
                    modelResponse.StatusCode = 404;
                    return Ok(modelResponse);
                }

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

        [HttpPost("StandardRouteCharge")]
        [ValidateModel]
        [Authorize]
        public async Task<IActionResult> StandardRouteCharge([FromBody] MasterStandardRouteCharge objStandardRouteCharge)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                if (!ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Invalid request data.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Get user info from context
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                objStandardRouteCharge.EntryBy = decryptedUserId.ToString();

                var result = await routeCityWiseRepository.StandardRouteChargeUpdate(objStandardRouteCharge);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;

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
