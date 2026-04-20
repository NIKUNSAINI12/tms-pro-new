using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {   
        private readonly IDashboardRepository dashboardRepository;

        public DashboardController(IDashboardRepository _dashboardRepository)
        {
            this.dashboardRepository = _dashboardRepository;
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> masterDashboard(
      [FromQuery] DateTime? fromDate = null,
      [FromQuery] DateTime? toDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var decryptedCompanyId = (long)HttpContext.Items["DecryptedCompanyId"]!;
                var decryptedLocationId = (long)HttpContext.Items["DecryptedLocationId"]!;
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                var result = await dashboardRepository.GetMasterDashboardStats(
                    decryptedCompanyId,
                    decryptedLocationId,
                    decryptedUserId,
                    fromDate,
                    toDate
                );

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

    }
}
