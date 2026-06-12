using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using TMSWebAPI.Master.Repository;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController] 
    [AllowAnonymous]
    public class TmsReactAppController : ControllerBase
    {
        private readonly ITmsReactAppRepository _repository;

        public TmsReactAppController(ITmsReactAppRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingDeliveries()
            => await GetDeliveries(0, "PENDING");

        [HttpGet("deliveries")]
        public async Task<IActionResult> GetDeliveries(
            [FromQuery] int userId = 0, 
            [FromQuery] string status = "ALL", 
            [FromQuery] string searchText = "", 
            [FromQuery] int pageNumber = 1, 
            [FromQuery] int pageSize = 20,
            [FromQuery] string consignee = "",
            [FromQuery] string route = "")
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var (sUserId, _, _) = GetSessionContext();
                if (userId == 0) userId = (int)sUserId;

                var result = await _repository.GetDeliveryDocketsAsync(userId, status.ToUpper(), searchText, pageNumber, pageSize, consignee, route);
                modelResponse.IsSuccess  = result.IsSuccess;
                modelResponse.StatusCode = result.StatusCode;
                modelResponse.Message    = result.Message;
                modelResponse.Data       = result.Data;
                modelResponse.TotalCount = result.TotalCount;
                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess  = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message    = $"An error occurred: {ex.Message}";
                return StatusCode(500, modelResponse);
            }
        }

        [HttpGet("update-dockets")]
        public async Task<IActionResult> GetUpdateDockets(
            [FromQuery] int userId = 0, 
            [FromQuery] string status = "ALL", 
            [FromQuery] string searchText = "", 
            [FromQuery] int pageNumber = 1, 
            [FromQuery] int pageSize = 20,
            [FromQuery] string consignee = "",
            [FromQuery] string route = "")
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var (sUserId, _, _) = GetSessionContext();
                if (userId == 0) userId = (int)sUserId;

                var result = await _repository.GetUpdateDocketListAsync(userId, status.ToUpper(), searchText, pageNumber, pageSize, consignee, route);
                modelResponse.IsSuccess  = result.IsSuccess;
                modelResponse.StatusCode = result.StatusCode;
                modelResponse.Message    = result.Message;
                modelResponse.Data       = result.Data;
                modelResponse.TotalCount = result.TotalCount;
                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess  = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message    = $"An error occurred: {ex.Message}";
                return StatusCode(500, modelResponse);
            }
        }

        [HttpGet("dockets/all")]
        public async Task<IActionResult> GetAllDockets(
            [FromQuery] int userId = 0, 
            [FromQuery] string status = "ALL", 
            [FromQuery] string searchText = "", 
            [FromQuery] int pageNumber = 1, 
            [FromQuery] int pageSize = 20,
            [FromQuery] string consignee = "",
            [FromQuery] string route = "")
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var (sUserId, _, _) = GetSessionContext();
                if (userId == 0) userId = (int)sUserId;

                var result = await _repository.GetAllDocketsAsync(userId, status.ToUpper(), searchText, pageNumber, pageSize, consignee, route);
                modelResponse.IsSuccess  = result.IsSuccess;
                modelResponse.StatusCode = result.StatusCode;
                modelResponse.Message    = result.Message;
                modelResponse.Data       = result.Data;
                modelResponse.TotalCount = result.TotalCount;
                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess  = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message    = $"An error occurred: {ex.Message}";
                return StatusCode(500, modelResponse);
            }
        }

        [AllowAnonymous]
        [HttpGet("docket-status/{docketNo}")]
        public async Task<IActionResult> GetDocketStatus(string docketNo)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await _repository.GetDocketStatusAsync(docketNo);

                modelResponse.IsSuccess = result.IsSuccess;
                modelResponse.StatusCode = result.StatusCode;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.Data;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                return StatusCode(500, modelResponse);
            }
        }

        [AllowAnonymous]
        [HttpGet("dockets/search/{docketNo}")]
        public async Task<IActionResult> GetDocketDetailsByNo(string docketNo)
        {
            if (string.IsNullOrWhiteSpace(docketNo)) return BadRequest(new { IsSuccess = false, Message = "Docket No is required." });
            try
            {
                var result = await _repository.GetDocketDetailsByNoAsync(docketNo);
                if (result.IsSuccess) return Ok(result);
                return NotFound(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateDocketStatusRequest request)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var (userId, locId, compId) = GetSessionContext();
                request.DriverId = (int)userId; // Use logged in user Id as DriverId for history/tracking
                request.CompanyId = (int)compId;
                request.LocationId = locId;

                var result = await _repository.UpdateDocketStatusAsync(request);

                modelResponse.IsSuccess = result.IsSuccess;
                modelResponse.StatusCode = result.StatusCode;
                modelResponse.Message = result.Message;

                if (!result.IsSuccess)
                {
                    return BadRequest(modelResponse);
                }

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                return StatusCode(500, modelResponse);
            }
        }

        [AllowAnonymous]
        [HttpGet("statuses")]
        public async Task<IActionResult> GetDocketStatuses()
        {
            try
            {
                var statuses = await _repository.GetDocketStatusesAsync();
                return Ok(new { IsSuccess = true, Data = statuses });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }
        [AllowAnonymous]
        [HttpGet("locations/search")]
        public async Task<IActionResult> SearchLocations([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return BadRequest(new { IsSuccess = false, Message = "Search text is required." });
            try
            {
                var result = await _repository.SearchLocationsAsync(q);
                return Ok(new { IsSuccess = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("customers/search")]
        public async Task<IActionResult> SearchCustomers([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return BadRequest(new { IsSuccess = false, Message = "Search text is required." });
            try
            {
                var result = await _repository.SearchCustomersAsync(q);
                return Ok(new { IsSuccess = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("pincodes/search")]
        public async Task<IActionResult> SearchPincodes([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return BadRequest(new { IsSuccess = false, Message = "Search text is required." });
            try
            {
                var result = await _repository.SearchPincodesAsync(q);
                return Ok(new { IsSuccess = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("cities/search")]
        public async Task<IActionResult> SearchCities([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return BadRequest(new { IsSuccess = false, Message = "Search text is required." });
            try
            {
                var result = await _repository.SearchCitiesAsync(q);
                return Ok(new { IsSuccess = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("cities/by-pincode/{pincode}")]
        public async Task<IActionResult> GetCityByPincode(string pincode)
        {
            if (string.IsNullOrWhiteSpace(pincode)) return BadRequest(new { IsSuccess = false, Message = "Pincode is required." });
            try
            {
                var result = await _repository.GetCityByPincodeAsync(pincode);
                if (result == null) return NotFound(new { IsSuccess = false, Message = "Pincode not found" });
                return Ok(new { IsSuccess = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpGet("services")]
        public async Task<IActionResult> GetServices()
        {
            try
            {
                var result = await _repository.GetServicesAsync();
                return Ok(new ModelResponse { IsSuccess = true, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpGet("dockets/validate-manual-no")]
        public async Task<IActionResult> ValidateManualDocketNo([FromQuery] string docketNo)
        {
            if (string.IsNullOrWhiteSpace(docketNo))
            {
                return BadRequest(new ModelResponse { IsSuccess = false, StatusCode = 400, Message = "Manual docket number is required." });
            }

            try
            {
                var (_, locId, compId) = GetSessionContext();
                var result = await _repository.ValidateManualDocketNoAsync(docketNo, locId, compId);
                if (result.IsSuccess) return Ok(result);
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message });
            }
        }

        [HttpPost("dockets/quick-create")]
        public async Task<IActionResult> CreateQuickDocket([FromBody] QuickDocketRequest request)
        {
            var (userId, locId, compId) = GetSessionContext();
            request.EntryBy = userId;
            request.FromLocationId = locId;
            request.CompanyId = compId;

            Console.WriteLine($"[API] CreateQuickDocket request received for Customer {request?.CustomerId} from Location {request?.FromLocationId} by User {request?.EntryBy}");
            try
            {
                var result = await _repository.CreateQuickDocketAsync(request);
                Console.WriteLine($"[API] CreateQuickDocket result: Success={result.IsSuccess}, Message={result.Message}");
                if (result.IsSuccess) return Ok(result);
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[API] CreateQuickDocket Exception: {ex.Message}");
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }
        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats([FromQuery] int userId = 0, [FromQuery] string fromDate = "", [FromQuery] string toDate = "")
        {
            try
            {
                var (sessionUserId, _, compId) = GetSessionContext();
                if (userId == 0) userId = (int)sessionUserId;

                DateTime? from = string.IsNullOrEmpty(fromDate) ? (DateTime?)null : DateTime.Parse(fromDate);
                DateTime? to   = string.IsNullOrEmpty(toDate)   ? (DateTime?)null : DateTime.Parse(toDate);
                var result = await _repository.GetDashboardStatsAsync(userId, compId, from, to);
                if (result.IsSuccess) return Ok(result);
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }
        [HttpGet("menu-access-v2")]
        public async Task<IActionResult> GetMenuAccessV2([FromQuery] int userId = 0)
        {
            try
            {
                var (sessionUserId, _, compId) = GetSessionContext();
                if (userId == 0) userId = (int)sessionUserId;

                var result = await _repository.GetMenuAccessV2Async(userId, compId);
                if (result.IsSuccess) return Ok(result);
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }
        [HttpPut("dockets/update-docket")]
        public async Task<IActionResult> UpdateDocket([FromBody] UpdateDocketRequest request)
        {
            try
            {
                var (userId, _, compId) = GetSessionContext();
                request.UpdatedBy = userId;
                request.CompanyId = compId;

                var result = await _repository.UpdateDocketAsync(request);
                if (result.IsSuccess) return Ok(result);
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpGet("drs/list")]
        public async Task<IActionResult> GetDrsList([FromQuery] string drsNos = "", [FromQuery] string fromDate = "", [FromQuery] string toDate = "", [FromQuery] short locationId = 0, [FromQuery] byte companyId = 0)
        {
            try
            {
                var (sId, sLocId, sCompId) = GetSessionContext();
                if (locationId <= 0) locationId = sLocId;
                if (companyId <= 0) companyId = sCompId;

                DateTime parsedFromDate = string.IsNullOrEmpty(fromDate) ? new DateTime(2020, 1, 1) : DateTime.Parse(fromDate);
                DateTime parsedToDate   = string.IsNullOrEmpty(toDate) ? DateTime.Now.AddDays(1) : DateTime.Parse(toDate);

                var result = await _repository.GetDrsListAsync((int)sId, parsedFromDate, parsedToDate, drsNos ?? "", locationId, companyId);
                if (result.IsSuccess) return Ok(result);
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpGet("drs/dockets/{drsId}")]
        public async Task<IActionResult> GetDrsDocketList(long drsId, [FromQuery] short locationId = 0, [FromQuery] byte companyId = 0)
        {
            try
            {
                var (sId, sLocId, sCompId) = GetSessionContext();
                if (locationId <= 0) locationId = sLocId;
                if (companyId <= 0) companyId = sCompId;

                var result = await _repository.GetDrsDocketListByIdAsync((int)sId, drsId, locationId, companyId);
                if (result.IsSuccess) return Ok(result);
                return NotFound(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpPost("drs/update-status")]
        public async Task<IActionResult> UpdateDrsStatus([FromBody] DrsCloseRequestDto request)
        {
            try
            {
                var (userId, locId, compId) = GetSessionContext();
                request.UpdateBy = (int)userId;
                request.CompanyId = compId;
                request.LocationId = locId;

                var result = await _repository.CloseDrsAsync(request);
                if (result.IsSuccess) return Ok(result);
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("drs/reasons")]
        public async Task<IActionResult> GetDrsReasons()
        {
            try
            {
                var result = await _repository.GetDrsReasonsAsync();
                return Ok(new ModelResponse { IsSuccess = true, StatusCode = 200, Data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpGet("drs/parts/{docketId}")]
        public async Task<IActionResult> GetDocketParts(long docketId)
        {
            try
            {
                var result = await _repository.GetDocketPartsAsync(docketId);
                if (result.IsSuccess) return Ok(result);
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpGet("support-contact")]
        public async Task<IActionResult> GetSupportContact()
        {
            try
            {
                var (userId, locId, compId) = GetSessionContext();
                var result = await _repository.GetSupportContactAsync(compId);
                if (result.IsSuccess) return Ok(result);
                return NotFound(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpGet("label-config")]
        public async Task<IActionResult> GetLabelConfig()
        {
            try
            {
                var (userId, locId, compId) = GetSessionContext();
                var result = await _repository.GetLabelConfigAsync(userId, compId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpPost("label-config")]
        public async Task<IActionResult> SaveLabelConfig([FromBody] SaveLabelConfigRequest request)
        {
            try
            {
                var (userId, locId, compId) = GetSessionContext();
                request.UserId = userId;
                request.CompanyId = compId;

                var result = await _repository.SaveLabelConfigAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpGet("dockets/barcodes/{docketNo}")]
        public async Task<IActionResult> GetBarcodes(string docketNo)
        {
            try
            {
                var result = await _repository.GetBarcodesByDocketNoAsync(docketNo);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpPost("dockets/barcodes/mark-printed")]
        public async Task<IActionResult> MarkBarcodeAsPrinted([FromQuery] string barcode)
        {
            try
            {
                var result = await _repository.MarkBarcodeAsPrintedAsync(barcode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpGet("scanning/tripsheets")]
        public async Task<IActionResult> GetScanningTripsheets([FromQuery] string type = "PRS", [FromQuery] string searchText = "")
        {
            try
            {
                var (userId, locId, compId) = GetSessionContext();
                var result = await _repository.GetPendingTripsheetsForScanningAsync((int)userId, (int)compId, (int)locId, type, searchText);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpGet("scanning/barcodes/{id}")]
        public async Task<IActionResult> GetTripsheetBarcodes(long id, [FromQuery] string type = "PRS")
        {
            try
            {
                var result = await _repository.GetTripsheetBarcodesAsync(id, type);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpPost("scanning/submit")]
        public async Task<IActionResult> SubmitScanning([FromBody] BarcodeScanSubmitRequest request)
        {
            try
            {
                var (userId, _, _) = GetSessionContext();
                request.EntryBy = userId;
                var result = await _repository.SubmitTripsheetScanningAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpPost("delete-history-status")]
        public async Task<IActionResult> DeleteHistoryStatus([FromBody] DeleteHistoryStatusRequest request)
        {
            try
            {
                var (userId, _, _) = GetSessionContext();
                if (request.UserId == 0) request.UserId = (int)userId;
                var result = await _repository.DeleteHistoryStatusAsync(request);
                return Ok(result);
            }
            catch (Exception ex) { return StatusCode(500, new { IsSuccess = false, Message = ex.Message }); }
        }

        [HttpPost("delete-pod")]
        public async Task<IActionResult> DeletePod([FromBody] DeletePodRequest request)
        {
            try
            {
                var (userId, _, _) = GetSessionContext();
                if (request.UserId == 0) request.UserId = (int)userId;
                var result = await _repository.DeletePodAsync(request);
                return Ok(result);
            }
            catch (Exception ex) { return StatusCode(500, new { IsSuccess = false, Message = ex.Message }); }
        }

        [HttpPost("cbu/checksheet")]
        public async Task<IActionResult> UpsertCbuCheckSheet([FromBody] CbuCheckSheetRequest request)
        {
            try
            {
                if (request == null) return BadRequest(new { IsSuccess = false, Message = "Null Request Object" });
                var (userId, _, _) = GetSessionContext();
                if (request.UserId == 0) request.UserId = (int)userId;
                var result = await _repository.UpsertCbuCheckSheetAsync(request);
                return Ok(result);
            }
            catch (Exception ex) { return StatusCode(500, new { IsSuccess = false, Message = ex.Message }); }
        }

        [HttpGet("cbu/checksheet/{documentId}/{barcodeNo}")]
        public async Task<IActionResult> GetCbuCheckSheet(long documentId, string barcodeNo)
        {
            try
            {
                var result = await _repository.GetCbuCheckSheetAsync(documentId, barcodeNo);
                return Ok(result);
            }
            catch (Exception ex) { return StatusCode(500, new { IsSuccess = false, Message = ex.Message }); }
        }

        private (long UserId, short LocationId, byte CompanyId) GetSessionContext()
        {
            long userId = 1; 
            short locationId = 1;
            byte companyId = 1;

            // Manual extraction: Read from header directly (works even for expired/invalid tokens here)
            if (HttpContext.Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                try
                {
                    string token = authHeader.ToString();
                    if (token.StartsWith("Bearer "))
                    {
                        var tokenValue = token.Substring(7);
                        var handler = new JwtSecurityTokenHandler();
                        var jwtToken = handler.ReadJwtToken(tokenValue);

                        // Extract Encrypted IDs from claims
                        var sub = jwtToken.Subject ?? jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                        var encryptedComp = jwtToken.Claims.FirstOrDefault(c => c.Type == "DefaultCompanyId")?.Value;
                        var encryptedLoc = jwtToken.Claims.FirstOrDefault(c => c.Type == "LocationId")?.Value;

                        // Decrypt them
                        if (!string.IsNullOrEmpty(sub))
                        {
                            var (isValid, decId, _) = IdHelper.ValidateAndDecryptId(sub, "UserId");
                            if (isValid && decId.HasValue) userId = decId.Value;
                        }
                        if (!string.IsNullOrEmpty(encryptedComp))
                        {
                            var (isValid, decId, _) = IdHelper.ValidateAndDecryptId(encryptedComp, "DefaultCompanyId");
                            if (isValid && decId.HasValue) companyId = (byte)decId.Value;
                        }
                        if (!string.IsNullOrEmpty(encryptedLoc))
                        {
                            var (isValid, decId, _) = IdHelper.ValidateAndDecryptId(encryptedLoc, "LocationId");
                            if (isValid && decId.HasValue) locationId = (short)decId.Value;
                        }
                    }
                }
                catch { /* Fail silently, use defaults */ }
            }

            return (userId, locationId, companyId);
        }
    }
}
