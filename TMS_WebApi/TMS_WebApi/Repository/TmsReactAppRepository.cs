using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using System.Linq;
using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using Microsoft.Extensions.Configuration;
using System.Xml;
using System.Xml.Serialization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;

namespace TMSWebAPI.Repository
{
    public class TmsReactAppRepository : ITmsReactAppRepository
    {
        private readonly IConfiguration _configuration;

        public TmsReactAppRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task<ModelResponse> GetPendingDeliveriesAsync(long driverId)
            => GetDeliveryDocketsAsync((int)driverId, "PENDING");

        public async Task<ModelResponse> GetDeliveryDocketsAsync(int userId, string statusFilter, string searchText = "", int pageNumber = 1, int pageSize = 20, string consigneeFilter = "", string routeFilter = "")
        {
            try
            {
                return await Task.Run(() =>
                {
                    var param = new DynamicParameters(); 
                    param.Add("@UserId",       userId,       DbType.Int32);
                    param.Add("@StatusFilter", statusFilter, DbType.String, size: 20);
                    param.Add("@SearchText",   searchText,   DbType.String, size: 100);
                    param.Add("@ConsigneeFilter", consigneeFilter, DbType.String, size: 100);
                    param.Add("@RouteFilter",  routeFilter,  DbType.String, size: 100);
                    param.Add("@PageNumber",   pageNumber,   DbType.Int32);
                    param.Add("@PageSize",     pageSize,     DbType.Int32);

                    var list = DataBaseFactory.QuerySP<DocketDeliveryDto>(
                        "Usp_Api_GetDeliveryDockets", param, "Get Delivery Dockets")?.ToList() ?? new List<DocketDeliveryDto>();

                    // POD URL Prepend and Fallback logic
                    string podBaseUrl = _configuration?.GetSection("AppSettings")?["PodBaseUrl"] ?? "";
                    string basePath = _configuration?.GetSection("AppSettings")?["UploadsFolderPath"] ?? "wwwroot/uploads";
                    string podDir = Path.Combine(basePath, "POD");

                    foreach (var d in list)
                    {
                        if (!string.IsNullOrEmpty(d.PodUrl))
                        {
                            // If it's already a full URL, we need to extract the filename part to apply local podBaseUrl
                            if (d.PodUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                            {
                                string fileName = Path.GetFileName(d.PodUrl);
                                d.PodUrl = podBaseUrl + fileName;
                            }
                            else
                            {
                                d.PodUrl = podBaseUrl + d.PodUrl;
                            }
                        }
                        else
                        {
                            // Fallback: check for {DocketNo}.jpg on disk
                            try
                            {
                                string fileName = $"{d.DocketNo}.jpg";
                                string filePath = Path.Combine(podDir, fileName);
                                if (System.IO.File.Exists(filePath))
                                {
                                    d.PodUrl = podBaseUrl + fileName;
                                }
                            }
                            catch { /* Ignore IO errors in loop */ }
                        }
                    }

                    int count = list.Count;
                    return new ModelResponse
                    {
                        IsSuccess  = true,
                        StatusCode = 200,
                        Message    = $"Fetched {count} docket(s) [{statusFilter}].",
                        Data       = list,
                        TotalCount = count
                    };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> GetUpdateDocketListAsync(int userId, string statusFilter, string searchText = "", int pageNumber = 1, int pageSize = 20, string consigneeFilter = "", string routeFilter = "")
        {
            try
            {
                return await Task.Run(() =>
                {
                    var param = new DynamicParameters(); 
                    param.Add("@UserId",       userId,       DbType.Int32);
                    param.Add("@StatusFilter", statusFilter, DbType.String, size: 20);
                    param.Add("@SearchText",   searchText,   DbType.String, size: 100);
                    param.Add("@ConsigneeFilter", consigneeFilter, DbType.String, size: 100);
                    param.Add("@RouteFilter",  routeFilter,  DbType.String, size: 100);
                    param.Add("@PageNumber",   pageNumber,   DbType.Int32);
                    param.Add("@PageSize",     pageSize,     DbType.Int32);

                    // Calling the NEW dedicated USP
                    var list = DataBaseFactory.QuerySP<DocketDeliveryDto>(
                        "Usp_Api_GetUpdateDocketList", param, "Get Update Docket List")?.ToList() ?? new List<DocketDeliveryDto>();

                    // POD URL Prepend and Fallback logic
                    string podBaseUrl = _configuration?.GetSection("AppSettings")?["PodBaseUrl"] ?? "";
                    string basePath = _configuration?.GetSection("AppSettings")?["UploadsFolderPath"] ?? "wwwroot/uploads";
                    string podDir = Path.Combine(basePath, "POD");

                    foreach (var d in list)
                    {
                        if (!string.IsNullOrEmpty(d.PodUrl))
                        {
                            if (d.PodUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                            {
                                string fileName = Path.GetFileName(d.PodUrl);
                                d.PodUrl = podBaseUrl + fileName;
                            }
                            else
                            {
                                d.PodUrl = podBaseUrl + d.PodUrl;
                            }
                        }
                        else
                        {
                            try
                            {
                                string fileName = $"{d.DocketNo}.jpg";
                                string filePath = Path.Combine(podDir, fileName);
                                if (System.IO.File.Exists(filePath))
                                {
                                    d.PodUrl = podBaseUrl + fileName;
                                }
                            }
                            catch { }
                        }
                    }

                    int count = list.Count;
                    return new ModelResponse
                    {
                        IsSuccess  = true,
                        StatusCode = 200,
                        Message    = $"Fetched {count} updateable docket(s).",
                        Data       = list,
                        TotalCount = count
                    };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> GetAllDocketsAsync(int userId, string statusFilter, string searchText = "", int pageNumber = 1, int pageSize = 20, string consigneeFilter = "", string routeFilter = "")
        {
            try
            {
                return await Task.Run(() =>
                {
                    var param = new DynamicParameters(); 
                    param.Add("@UserId",       userId,       DbType.Int32);
                    param.Add("@StatusFilter", statusFilter, DbType.String, size: 20);
                    param.Add("@SearchText",   searchText,   DbType.String, size: 100);
                    param.Add("@ConsigneeFilter", consigneeFilter, DbType.String, size: 100);
                    param.Add("@RouteFilter",  routeFilter,  DbType.String, size: 100);
                    param.Add("@PageNumber",   pageNumber,   DbType.Int32);
                    param.Add("@PageSize",     pageSize,     DbType.Int32);

                    var list = DataBaseFactory.QuerySP<DocketDeliveryDto>(
                        "Usp_Api_GetAllDockets", param, "Get All Dockets")?.ToList() ?? new List<DocketDeliveryDto>();

                    // POD URL Prepend and Fallback logic
                    string podBaseUrl = _configuration?.GetSection("AppSettings")?["PodBaseUrl"] ?? "";
                    string signatureBaseUrl = _configuration?.GetSection("AppSettings")?["SignatureBaseUrl"] ?? podBaseUrl;
                    string basePath = _configuration?.GetSection("AppSettings")?["UploadsFolderPath"] ?? "wwwroot/uploads";
                    string podDir = Path.Combine(basePath, "POD");

                    foreach (var d in list)
                    {
                        if (!string.IsNullOrEmpty(d.PodUrl))
                        {
                            if (d.PodUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                            {
                                string fileName = Path.GetFileName(d.PodUrl);
                                d.PodUrl = podBaseUrl + fileName;
                            }
                            else
                            {
                                d.PodUrl = podBaseUrl + d.PodUrl;
                            }
                        }
                        else
                        {
                            try
                            {
                                string fileName = $"{d.DocketNo}.jpg";
                                string filePath = Path.Combine(podDir, fileName);
                                if (System.IO.File.Exists(filePath))
                                {
                                    d.PodUrl = podBaseUrl + fileName;
                                }
                            }
                            catch { }
                        }

                        if (!string.IsNullOrEmpty(d.SigUrl))
                        {
                            if (d.SigUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                            {
                                string fileName = Path.GetFileName(d.SigUrl);
                                d.SigUrl = signatureBaseUrl + fileName;
                            }
                            else
                            {
                                d.SigUrl = signatureBaseUrl + d.SigUrl;
                            }
                        }
                    }

                    int count = list.Count;
                    return new ModelResponse
                    {
                        IsSuccess  = true,
                        StatusCode = 200,
                        Message    = $"Fetched {count} docket(s) [{statusFilter}].",
                        Data       = list,
                        TotalCount = count
                    };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }


        public Task<ModelResponse> MarkAsDeliveredAsync(MarkDeliveredRequest request)
        {
            return Task.FromResult(new ModelResponse
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = $"Docket {request.DocketId} marked as delivered successfully."
            });
        }

        public async Task<ModelResponse> GetDocketStatusAsync(string docketNo)
        {
            try
            {
                return await Task.Run(() =>
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@DocketNo", docketNo, DbType.String, size: 25);

                    // SP returns 5 result sets: Summary | InvoiceTotals | StatusHistory | Pods | DrsPartHistory
                    using var conn = (System.Data.SqlClient.SqlConnection)DataBaseFactory.ConnString();
                    using var multi = conn.QueryMultiple("Usp_Api_GetDocketStatus", parameters, commandType: CommandType.StoredProcedure);

                    var docketStatus  = multi.Read<DocketStatusDto>().FirstOrDefault();
                    var invoiceTotals = multi.Read<dynamic>().FirstOrDefault(); 
                    var statusHistory = multi.Read<DocketStatusHistoryDto>().ToList() ?? new List<DocketStatusHistoryDto>();
                    var pods          = multi.Read<DocketPodDto>().ToList() ?? new List<DocketPodDto>();
                    
                    List<DrsPartHistoryDto> drsParts = new List<DrsPartHistoryDto>();
                    if (!multi.IsConsumed)
                    {
                        drsParts = multi.Read<DrsPartHistoryDto>().ToList() ?? new List<DrsPartHistoryDto>();
                    }

                    // Prepend full URL to POD filenames
                    string podBaseUrl = _configuration?.GetSection("AppSettings")?["PodBaseUrl"] ?? "";
                    string signatureBaseUrl = _configuration?.GetSection("AppSettings")?["SignatureBaseUrl"] ?? podBaseUrl;
                    foreach (var h in statusHistory)
                    {
                        if (!string.IsNullOrEmpty(h.StatusPhotoName))
                        {
                            string folderName = "delivered-photos";
                            if (h.StatusPhotoType == "Partial" || h.StatusPhotoType == "PartDelivery")
                            {
                                folderName = "part-delivery-photos";
                            }
                            else if (h.StatusPhotoType == "Undelivered")
                            {
                                folderName = "undelivered-photos";
                            }
                            string typeBaseUrl = podBaseUrl.Replace("/pod-images/", $"/{folderName}/");
                            h.StatusPhotoUrl = typeBaseUrl + h.StatusPhotoName;
                        }
                    }
                    Console.WriteLine($"[GET_DEBUG] podBaseUrl: {podBaseUrl}, sigBaseUrl: {signatureBaseUrl}, docketNo: {docketNo}");
                    
                    foreach (var p in pods)
                    {
                        if (!string.IsNullOrEmpty(p.PodUrl))
                        {
                            p.PodUrl = podBaseUrl + p.PodUrl;
                        }

                        if (!string.IsNullOrEmpty(p.ESignature))
                        {
                            p.SigUrl = signatureBaseUrl + p.ESignature;
                        }
                    }

                    // Convention-based fallback: Check for {docketNo}.jpg on disk if no pods in DB
                    bool alreadyFound = pods.Any(p => !string.IsNullOrEmpty(p.PodUrl) && p.PodUrl.Contains(docketNo));
                    Console.WriteLine($"[GET_DEBUG] pods count: {pods.Count}, alreadyFound in DB: {alreadyFound}");

                    if (false) /* !alreadyFound */
                    {
                        try
                        {
                            string basePath = _configuration?.GetSection("AppSettings")?["UploadsFolderPath"] ?? "wwwroot/uploads";
                            string podDir = Path.Combine(basePath, "POD");
                            string fileName = $"{docketNo}.jpg";
                            string filePath = Path.Combine(podDir, fileName);
                            
                            Console.WriteLine($"[GET_DEBUG] Checking disk at: {filePath}");

                            if (System.IO.File.Exists(filePath))
                            {
                                Console.WriteLine($"[GET_DEBUG] File FOUND on disk. Adding to pods list.");
                                pods.Add(new DocketPodDto
                                {
                                    PodId = 0,
                                    PodUrl = podBaseUrl + fileName,
                                    DocumentName = fileName,
                                    UploadedOn = System.IO.File.GetCreationTime(filePath)
                                });
                            }
                            else
                            {
                                Console.WriteLine($"[GET_DEBUG] File NOT found on disk.");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[GET_DEBUG] Fallback error: {ex.Message}");
                        }
                    }

                    if (docketStatus != null)
                    {
                        docketStatus.PdfUrl = podBaseUrl.Replace("/pod-images/", "/docket-pdfs/") + $"{docketStatus.DocketNo}.pdf";
                        
                        // Merge invoice totals into the summary
                        // Note: If you want to keep them in summary, they must be properties of DocketStatusDto
                        // I will check if they are. If not, I'll keep the anonymous object but make it more robust.
                        
                        return new ModelResponse
                        {
                            IsSuccess  = true,
                            StatusCode = 200,
                            Message    = "Docket status fetched successfully.",
                            Data       = new
                            {
                                Summary = new
                                {
                                    docketStatus.DocketId,
                                    docketStatus.DocketNo,
                                    docketStatus.DocketDateTime,
                                    docketStatus.DocketStatus,
                                    docketStatus.StatusId,
                                    docketStatus.StockTypeId,
                                    docketStatus.IsDelivered,
                                    docketStatus.Origin,
                                    docketStatus.Destination,
                                    docketStatus.CurrentLocation,
                                    docketStatus.ConsignorName,
                                    docketStatus.ConsigneeName,
                                    docketStatus.DeliveryDateTime,
                                    docketStatus.EDD,
                                    docketStatus.ReceiverName,
                                    TotalPackages    = (int)(invoiceTotals?.TotalPackages    ?? 0),
                                    TotalActualWeight  = (double)(invoiceTotals?.TotalActualWeight  ?? 0),
                                    TotalChargedWeight = (double)(invoiceTotals?.TotalChargedWeight ?? 0),
                                    PodUrl = pods.FirstOrDefault()?.PodUrl,
                                    PdfUrl = docketStatus.PdfUrl
                                },
                                History  = statusHistory,
                                Pods     = pods,
                                DrsParts = drsParts
                            }
                        };
                    }

                    return new ModelResponse
                    {
                        IsSuccess  = false,
                        StatusCode = 404,
                        Message    = "Docket not found."
                    };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> GetDocketDetailsByNoAsync(string docketNo)
        {
            try
            {
                return await Task.Run(() =>
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@DocketNo", docketNo);
                    var result = DataBaseFactory.QuerySP<dynamic>("Usp_Api_GetDocketDetailsByNo", parameters, "Quick Docket Search");
                    var docketInfo = result?.FirstOrDefault();

                    if (docketInfo != null)
                    {
                        string pdfBaseUrl = _configuration?.GetSection("AppSettings")?["PodBaseUrl"]?.ToString().Replace("/pod-images/", "/docket-pdfs/") ?? "";
                        var data = (IDictionary<string, object>)docketInfo;
                        data["PdfUrl"] = pdfBaseUrl + $"{docketNo}.pdf";

                        return new ModelResponse
                        {
                            IsSuccess = true,
                            StatusCode = 200,
                            Message = "Docket found",
                            Data = data
                        };
                    }

                    return new ModelResponse
                    {
                        IsSuccess = false,
                        StatusCode = 404,
                        Message = "Docket not found or inactive."
                    };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> UpdateDocketStatusAsync(UpdateDocketStatusRequest request)
        {
            try
            {
                return await Task.Run(() =>
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@DocketNo", request.DocketNo);
                    parameters.Add("@StatusId", request.StatusId);
                    parameters.Add("@Remarks", request.Remarks ?? "");
                    parameters.Add("@ArrivalPackages", request.DeliveredPackages);
                    parameters.Add("@DriverId", request.DriverId);
                    parameters.Add("@PodDocumentBase64", request.PodDocumentBase64);
                    parameters.Add("@Latitude", request.Latitude);
                    parameters.Add("@Longitude", request.Longitude);

                    // Reusing QueryMultipleSP or Execute based on your DataBaseFactory implementation
                    // Assuming QuerySP returns a list of dynamic containing IsSuccessfull DocumentId etc
                    var result = DataBaseFactory.QuerySP<dynamic>("Usp_Api_UpdateDocketStatus", parameters, "Update Docket Status");
                    var firstRow = result?.FirstOrDefault();

                        if (firstRow != null && firstRow.IsSuccessfull == 1)
                        {
                            // ----- POD & Signature Upload Logic -----
                            if ((!string.IsNullOrEmpty(request.PodDocumentBase64) || !string.IsNullOrEmpty(request.SignatureDocumentBase64)) && firstRow.DocumentId != null)
                            {
                                try
                                {
                                    long documentId = Convert.ToInt64(firstRow.DocumentId);
                                    string podFileName = null;
                                    string sigFileName = null;
                                    string basePath = _configuration?.GetSection("AppSettings")?["UploadsFolderPath"] ?? "wwwroot/uploads";

                                    // Handle POD
                                    if (!string.IsNullOrEmpty(request.PodDocumentBase64))
                                    {
                                        podFileName = $"{request.DocketNo}.jpg";
                                        string podDir = Path.Combine(basePath, "POD");
                                        if (!Directory.Exists(podDir)) Directory.CreateDirectory(podDir);
                                        SaveCompressedImage(request.PodDocumentBase64, Path.Combine(podDir, podFileName));
                                    }

                                    // Handle Signature
                                    if (!string.IsNullOrEmpty(request.SignatureDocumentBase64))
                                    {
                                        sigFileName = $"{request.DocketNo}_sig.jpg";
                                        string sigDir = Path.Combine(basePath, "SIGNATURE");
                                        if (!Directory.Exists(sigDir)) Directory.CreateDirectory(sigDir);
                                        SaveCompressedImage(request.SignatureDocumentBase64, Path.Combine(sigDir, sigFileName));
                                    }

                                    DynamicParameters podParam = new DynamicParameters();
                                    podParam.Add("@DocumentId", documentId, DbType.Int64);
                                    podParam.Add("@DocumentName", podFileName, DbType.String);
                                    podParam.Add("@SignatureName", sigFileName, DbType.String);
                                    podParam.Add("@EntryBy", request.DriverId, DbType.Int64);
                                    podParam.Add("@CompanyId", request.CompanyId, DbType.Int32);
                                    podParam.Add("@LocationId", request.LocationId, DbType.Int64);

                                    DataBaseFactory.QuerySP<dynamic>("Usp_Docket_ScanPOD_Insert", podParam, "POD & Signature Upload");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"[UPLOAD_ERROR] {ex}");
                                    return new ModelResponse
                                    {
                                        IsSuccess = true,
                                        StatusCode = 200,
                                        Message = (firstRow.ErrorMessage ?? "Status updated.") + " However, file upload failed: " + ex.Message
                                    };
                                }
                            }
                        // ----------------------------

                        return new ModelResponse
                        {
                            IsSuccess = true,
                            StatusCode = 200,
                            Message = firstRow.ErrorMessage ?? $"Docket {request.DocketNo} status updated to {request.StatusId} successfully."
                        };
                    }

                    return new ModelResponse
                    {
                        IsSuccess = false,
                        StatusCode = 400,
                        Message = firstRow?.ErrorMessage ?? "Failed to update docket status."
                    };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<List<TmsStatusModel>> GetDocketStatusesAsync()
        {
            return await Task.Run(() =>
            {
                var result = DataBaseFactory.QuerySP<TmsStatusModel>(
                    "Usp_Api_GetDocketStatuses",
                    null,
                    "GetDocketStatuses"
                );
                return result?.ToList() ?? new List<TmsStatusModel>();
            });
        }

        public async Task<List<LocationDto>> SearchLocationsAsync(string searchText)
        {
            return await Task.Run(() =>
            {
                var parameters = new DynamicParameters();
                parameters.Add("@SearchText", searchText, DbType.String, size: 100);
                var result = DataBaseFactory.QuerySP<LocationDto>("Usp_Api_SearchLocations", parameters, "Search Locations");
                return result?.ToList() ?? new List<LocationDto>();
            });
        }

        public async Task<List<CustomerDto>> SearchCustomersAsync(string searchText)
        {
            return await Task.Run(() =>
            {
                var parameters = new DynamicParameters();
                parameters.Add("@SearchText", searchText, DbType.String, size: 100);
                var result = DataBaseFactory.QuerySP<CustomerDto>("Usp_Api_SearchCustomers", parameters, "Search Customers");
                return result?.ToList() ?? new List<CustomerDto>();
            });
        }

        public async Task<List<PincodeDto>> SearchPincodesAsync(string searchText)
        {
            return await Task.Run(() =>
            {
                var parameters = new DynamicParameters();
                parameters.Add("@SearchText", searchText, DbType.String, size: 100);
                var result = DataBaseFactory.QuerySP<PincodeDto>("Usp_Api_SearchPincodes", parameters, "Search Pincodes");
                return result?.ToList() ?? new List<PincodeDto>();
            });
        }

        public async Task<List<CityDto>> SearchCitiesAsync(string searchText)
        {
            return await Task.Run(() =>
            {
                var parameters = new DynamicParameters();
                parameters.Add("@SearchText", searchText, DbType.String, size: 100);
                var result = DataBaseFactory.QuerySP<CityDto>("Usp_Api_SearchCities", parameters, "Search Cities");
                return result?.ToList() ?? new List<CityDto>();
            });
        }

        public async Task<CityDto> GetCityByPincodeAsync(string pincode)
        {
            return await Task.Run(() =>
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Pincode", pincode, DbType.String, size: 10);
                var result = DataBaseFactory.QuerySP<CityDto>("Usp_Api_GetCityByPincode", parameters, "Get City By Pincode");
                return result?.FirstOrDefault();
            });
        }

        public async Task<IEnumerable<dynamic>> GetServicesAsync()
        {
            return await Task.Run(() =>
            {
                var result = DataBaseFactory.QuerySP<dynamic>("Usp_Api_GetServices", null, "Get Services");
                return result ?? new List<dynamic>();
            });
        }

        private ModelResponse ValidateManualDocketNoInternal(string docketNo, short locationId, byte companyId)
        {
            var manualDocketNo = (docketNo ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(manualDocketNo))
            {
                return new ModelResponse
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "Manual docket number is required."
                };
            }

            if (!Regex.IsMatch(manualDocketNo, "^[A-Z0-9./-]+$"))
            {
                return new ModelResponse
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = "Manual docket number format is invalid."
                };
            }

            var dcrValidationParams = new DynamicParameters();
            dcrValidationParams.Add("@DocumentTypeId", 1, DbType.Byte); // 1 = Docket
            dcrValidationParams.Add("@DocumentNo", manualDocketNo, DbType.String);
            dcrValidationParams.Add("@LocationId", locationId, DbType.Int16);
            dcrValidationParams.Add("@CompanyId", companyId, DbType.Byte);

            var dcrValidationRow = DataBaseFactory.QuerySP<dynamic>(
                "Usp_MasterDcrDumptco_IsDocumentNoExist",
                dcrValidationParams,
                "Manual Docket DCR Validation"
            )?.FirstOrDefault();

            string dcrValidationMessage = string.Empty;
            if (dcrValidationRow is IDictionary<string, object> rowDict)
            {
                if (rowDict.TryGetValue("rMessage", out var rm) || rowDict.TryGetValue("RMessage", out rm))
                {
                    dcrValidationMessage = Convert.ToString(rm) ?? string.Empty;
                }
            }

            if (string.IsNullOrWhiteSpace(dcrValidationMessage) && dcrValidationRow != null)
            {
                try { dcrValidationMessage = Convert.ToString(dcrValidationRow.rMessage) ?? string.Empty; } catch { }
            }

            if (!string.IsNullOrWhiteSpace(dcrValidationMessage))
            {
                return new ModelResponse
                {
                    IsSuccess = false,
                    StatusCode = 400,
                    Message = dcrValidationMessage
                };
            }

            return new ModelResponse
            {
                IsSuccess = true,
                StatusCode = 200,
                Message = "Manual docket number is valid."
            };
        }

        public async Task<ModelResponse> ValidateManualDocketNoAsync(string docketNo, short locationId, byte companyId)
        {
            try
            {
                return await Task.Run(() => ValidateManualDocketNoInternal(docketNo, locationId, companyId));
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }


        public async Task<ModelResponse> CreateQuickDocketAsync(QuickDocketRequest request)
        {
            try
            {
                return await Task.Run(() =>
                {
                    var docketType = (request.DocketType ?? string.Empty).Trim().ToUpperInvariant();
                    var manualDocketNo = (request.DocketNo ?? string.Empty).Trim().ToUpperInvariant();

                    if (docketType == "MANUAL")
                    {
                        var manualValidation = ValidateManualDocketNoInternal(
                            manualDocketNo,
                            Convert.ToInt16(request.FromLocationId),
                            Convert.ToByte(request.CompanyId)
                        );
                        if (!manualValidation.IsSuccess) return manualValidation;
                    }

                    var docketNoForXml = docketType == "MANUAL" ? manualDocketNo : "System Generated";

                    // Generate XML ModelMainApi
                    var xmlStr = $@"<ModelMainApi xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"">
  <IsSuccess>false</IsSuccess>
  <UserId>{request.EntryBy}</UserId>
  <LocationId>{request.FromLocationId}</LocationId>
  <CompanyId>{request.CompanyId}</CompanyId>
  <DocumentId>0</DocumentId>
  <ScanedPkt>0.0</ScanedPkt>
  <Pkt>0.0</Pkt>
  <ConsignorName>{request.ConsignorName}</ConsignorName>
  <ConsignorAddress1>{request.ConsignorAddress1}</ConsignorAddress1>
  <ConsignorPincode>{request.ConsignorPincode}</ConsignorPincode>
  <ConsignorCityId>{request.ConsignorCityId}</ConsignorCityId>
  
  <ConsigneeName>{request.ConsigneeName}</ConsigneeName>
  <ConsigneeAddress1>{request.ConsigneeAddress1}</ConsigneeAddress1>
  <ConsigneePincode>{request.ConsigneePincode}</ConsigneePincode>
  <ConsigneeCityId>{request.ConsigneeCityId}</ConsigneeCityId>
  <InvoiceValue>0.0</InvoiceValue>
  <NoOfPackages>0.0</NoOfPackages>
  <Weight>0.0</Weight>
  <Deliveredpkgs>0.0</Deliveredpkgs>
  <TollTaxCharges>0.0</TollTaxCharges>
  <ParkingCharges>0.0</ParkingCharges>
  <DetentionNightCharges>0.0</DetentionNightCharges>
  <UnloadingCharges>0.0</UnloadingCharges>
  <SundayHolidayCharges>0.0</SundayHolidayCharges>
  <DocketNo>{docketNoForXml}</DocketNo>
  <EntryBy>{request.EntryBy}</EntryBy>
  <IsStarted>false</IsStarted>
  <InCompleted>false</InCompleted>
  <TotalTrip>0</TotalTrip>
  <CompleteTrip>0</CompleteTrip>
  <PendingTrip>0</PendingTrip>
  <DocumentList />
  <CustomerId>{request.CustomerId}</CustomerId>
  <ConsigneeId>{request.ConsigneeId}</ConsigneeId>
  <ConsignorId>{request.ConsignorId}</ConsignorId>
  <FromLocationId>{request.FromLocationId}</FromLocationId>
  <ToLocationId>{request.ToLocationId}</ToLocationId>
  <FromCityId>{request.FromCityId}</FromCityId>
  <ToCityId>{request.ToCityId}</ToCityId>
  <ToPincodeId>{request.ToPincodeId}</ToPincodeId>
  <FromPincodeId>{request.FromPincodeId}</FromPincodeId>
  <PaybasId>{request.PaybasId}</PaybasId>
  <TransportModeId>{request.TransportModeId}</TransportModeId>
  <ServiceTypeId>{request.ServiceTypeId}</ServiceTypeId>
  <NoofPkt>{request.NoofPkt}</NoofPkt>
  <ActualWeight>{request.ActualWeight}</ActualWeight>
  <DocketType>{request.DocketType}</DocketType>
  <IsConsignorWalking>{request.IsConsignorWalking.ToString().ToLower()}</IsConsignorWalking>
  <IsConsigneeWalking>{request.IsConsigneeWalking.ToString().ToLower()}</IsConsigneeWalking>
</ModelMainApi>";

                    Console.WriteLine($"[Repository] XML Payload for Quick Docket:\n{xmlStr}");
                    var param = new DynamicParameters();
                    param.Add("@XmlTripsheet", xmlStr, DbType.Xml);

                    var dbResult = DataBaseFactory.QuerySP<dynamic>("Usp_Docket_InsertforQuickDocket", param, "Quick Docket Insert");
                    var firstRow = dbResult?.FirstOrDefault();

                    if (firstRow != null && (Convert.ToInt32(firstRow.IsSuccessfull) == 1 || Convert.ToInt32(firstRow.isSuccessfull) == 1))
                    {
                        string docNo = firstRow.DocumentNo ?? firstRow.documentNo;
                        
                        // NEW: Generate PDF (Background)
                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                var detailsRes = await GetDocketDetailsByNoAsync(docNo);
                                if (detailsRes.IsSuccess && detailsRes.Data != null)
                                {
                                    string basePath = _configuration.GetSection("AppSettings:UploadsFolderPath").Value ?? "wwwroot/uploads";
                                    string pdfDir = Path.Combine(basePath, "DOCKET_PDFS");
                                    PdfGenerator.GenerateDocketPdf(detailsRes.Data, pdfDir);
                                }
                            }
                            catch (Exception ex) { Console.WriteLine($"[PDF_ERROR] {ex.Message}"); }
                        });

                        return new ModelResponse
                        {
                            IsSuccess = true,
                            StatusCode = 200,
                            Message = $"Docket {docNo} created successfully.",
                            Data = new { DocumentId = firstRow.DocumentId ?? firstRow.documentId, DocumentNo = docNo }
                        };
                    }

                    // Failure case
                    string dbError = "No response from DB.";
                    if (firstRow != null)
                    {
                        var rowDict = (IDictionary<string, object>)firstRow;
                        if (rowDict.ContainsKey("ErrorMessage") && rowDict["ErrorMessage"] != null) dbError = rowDict["ErrorMessage"].ToString();
                        else if (rowDict.ContainsKey("errorMessage") && rowDict["errorMessage"] != null) dbError = rowDict["errorMessage"].ToString();
                        else dbError = "DB side failure (IsSuccessfull=0)";
                    }

                    Console.WriteLine($"[Repository] Quick Docket DB Error: {dbError}");
                    return new ModelResponse
                    {
                        IsSuccess = false,
                        StatusCode = 400,
                        Message = dbError
                    };
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Repository] CreateQuickDocket Critical Exception: {ex.Message}\n{ex.StackTrace}");
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = "Internal Server Error: " + ex.Message };
            }
        }

        public async Task<ModelResponse> GetDashboardStatsAsync(int userId, int companyId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                return await Task.Run(() =>
                {
                    var param = new DynamicParameters();
                    param.Add("@UserId",   userId, DbType.Int32);
                    param.Add("@FromDate", fromDate ?? DateTime.Today, DbType.Date);
                    param.Add("@ToDate",   toDate   ?? DateTime.Today, DbType.Date);
                    param.Add("@CompanyId", companyId, DbType.Int32);

                    var multi = DataBaseFactory.QueryMultipleSP<DashboardStatsDto, DashboardAlertDto, DrsStatsDto, MenuAccessDto>(
                        "Usp_Api_GetDashboardStats", param, "Get Dashboard Stats");

                    var stats      = multi.Item1?.FirstOrDefault() ?? new DashboardStatsDto();
                    var alerts     = multi.Item2?.ToList() ?? new List<DashboardAlertDto>();
                    var drsStats   = multi.Item3?.FirstOrDefault() ?? new DrsStatsDto();
                    var menuAccess = multi.Item4?.ToList() ?? new List<MenuAccessDto>();

                    return new ModelResponse
                    {
                        IsSuccess  = true,
                        StatusCode = 200,
                        Message    = "Dashboard stats fetched successfully",
                        Data       = new DashboardDataDto 
                        { 
                            Stats = stats, 
                            Alerts = alerts,
                            DrsStats = drsStats,
                            MenuAccess = menuAccess
                        }
                    };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }
        public async Task<ModelResponse> UpdateDocketAsync(UpdateDocketRequest request)
        {
            try
            {
                return await Task.Run(() =>
                {
                    var param = new DynamicParameters();
                    param.Add("@DocketNo",        request.DocketNo,        DbType.String);
                    param.Add("@ConsignorId",     request.ConsignorId,     DbType.Int64);
                    param.Add("@ConsignorName",   request.ConsignorName,   DbType.String);
                    param.Add("@ConsigneeId",     request.ConsigneeId,     DbType.Int64);
                    param.Add("@ConsigneeName",   request.ConsigneeName,   DbType.String);
                    param.Add("@FromLocationId",  request.FromLocationId,  DbType.Int64);
                    param.Add("@FromCityId",      request.FromCityId,      DbType.Int64);
                    param.Add("@ToLocationId",    request.ToLocationId,    DbType.Int64);
                    param.Add("@ToCityId",        request.ToCityId,        DbType.Int64);
                    param.Add("@NoofPkt",         request.NoofPkt,         DbType.Int32);
                    param.Add("@ActualWeight",    request.ActualWeight,    DbType.Decimal);
                    param.Add("@PaybasId",        request.PaybasId,        DbType.Int64);
                    param.Add("@TransportModeId", request.TransportModeId, DbType.Int64);
                    param.Add("@UpdatedBy",       request.UpdatedBy,       DbType.Int64);
                    
                    param.Add("@ConsignorAddress1", request.ConsignorAddress1, DbType.String);
                    param.Add("@ConsignorPincode",  request.ConsignorPincode,  DbType.String);
                    param.Add("@ConsignorCityId",   request.ConsignorCityId,   DbType.Int64);
                    
                    param.Add("@ConsigneeAddress1", request.ConsigneeAddress1, DbType.String);
                    param.Add("@ConsigneePincode",  request.ConsigneePincode,  DbType.String);
                    param.Add("@ConsigneeCityId",   request.ConsigneeCityId,   DbType.Int64);

                    var result = DataBaseFactory.QuerySP<dynamic>("Usp_Api_UpdateDocket", param, "Update Docket");
                    var row = result?.FirstOrDefault();

                    if (row != null && row.IsSuccessfull == 1)
                        return new ModelResponse { IsSuccess = true, StatusCode = 200, Message = row.ErrorMessage ?? "Docket updated." };

                    return new ModelResponse { IsSuccess = false, StatusCode = 400, Message = row?.ErrorMessage ?? "Failed to update docket." };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> GetDrsListAsync(int userId, DateTime fromDate, DateTime toDate, string drsNos, short locationId, byte companyId)
        {
            try
            {
                return await Task.Run(() =>
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@FromDate", fromDate, DbType.Date);
                    parameters.Add("@ToDate", toDate, DbType.Date);
                    parameters.Add("@DrsNos", drsNos, DbType.String);
                    parameters.Add("@LocationId", locationId, DbType.Int16);
                    parameters.Add("@CompanyId", companyId, DbType.Byte);
                    parameters.Add("@FEUserId", userId, DbType.Int32);

                    var result = DataBaseFactory.QuerySP<DrsDto>("Usp_DrsUpdate_GetDrsList", parameters, "Get Drs List");                    
                    return new ModelResponse
                    {
                        IsSuccess = true,
                        StatusCode = 200,
                        Message = "DRS List fetched successfully.",
                        Data = result?.ToList() ?? new List<DrsDto>()
                    };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> GetDrsDocketListByIdAsync(int userId, long drsId, short locationId, byte companyId)
        {
            try
            {
                return await Task.Run(() =>
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@DrsId", drsId, DbType.Int64);
                    parameters.Add("@LocationId", locationId, DbType.Int16);
                    parameters.Add("@CompanyId", companyId, DbType.Byte);
                    parameters.Add("@FEUserId", userId, DbType.Int32);

                    var tuple = DataBaseFactory.QueryMultipleSP<DrsDto, DrsDocketDto>("Usp_DrsUpdate_GetDrsDocketListById", parameters, "Get Drs Docket List By Id");

                    var drsHeader = tuple?.Item1?.FirstOrDefault();
                    var docketList = tuple?.Item2?.ToList() ?? new List<DrsDocketDto>();

                    // The SP 'Usp_DrsUpdate_GetDrsDocketListById' should ideally return these columns now.
                    // But to be safe and avoid breaking existing SP, we could update the Repository to call a new version if needed.
                    // For now, let's assume we want to keep most logic in SP.

                    if (drsHeader != null)
                    {
                        return new ModelResponse
                        {
                            IsSuccess = true,
                            StatusCode = 200,
                            Message = "DRS Docket List fetched successfully.",
                            Data = new
                            {
                                Header = drsHeader,
                                Dockets = docketList
                            }
                        };
                    }

                    return new ModelResponse
                    {
                        IsSuccess = false,
                        StatusCode = 404,
                        Message = "DRS not found."
                    };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> CloseDrsAsync(DrsCloseRequestDto request)
        {
            try
            {
                return await Task.Run(() =>
                {
                    try
                    {
                        // 1. Filter out unchecked dockets
                        request.DocketDetails?.RemoveAll(m => !m.IsChecked);

                        if (request.DocketDetails == null || request.DocketDetails.Count == 0)
                            return new ModelResponse { IsSuccess = false, StatusCode = 400, Message = "No docket details provided." };

                        // 2. Building XML for the SP (Clean XML without namespaces for easier SQL parsing)
                        var xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(DrsCloseRequestDto));
                        var namespaces = new System.Xml.Serialization.XmlSerializerNamespaces();
                        namespaces.Add(string.Empty, string.Empty);

                        string xmlStr = "";
                        using (var sw = new StringWriter())
                        {
                            xmlSerializer.Serialize(sw, request, namespaces);
                            xmlStr = sw.ToString();
                        }

                        var parameters = new DynamicParameters();
                        parameters.Add("@DrsId", request.DrsId);
                        parameters.Add("@EndKm", request.EndKm ?? 0);
                        parameters.Add("@UpdateBy", request.UpdateBy);
                        parameters.Add("@XmlDocketDetails", xmlStr, DbType.Xml);

                        var dbResult = DataBaseFactory.QuerySP<dynamic>("Usp_Api_CloseDrs", parameters, "Close DRS SP Logic");
                        var row = dbResult?.FirstOrDefault();

                        if (row != null && (row.IsSuccess == 1 || row.isSuccess == 1))
                        {
                            // Success handled by SP
                        }
                        else
                        {
                            throw new Exception(row?.Message ?? row?.ErrorMessage ?? "DB Stored Procedure failed to close DRS.");
                        }

                        // 3. POD & Signature Upload
                        foreach (var docket in request.DocketDetails)
                        {
                            if (!string.IsNullOrEmpty(docket.DocumentBase64) || !string.IsNullOrEmpty(docket.SignatureBase64) || !string.IsNullOrEmpty(docket.ActionPhotoBase64))
                            {
                                try
                                {
                                    string podFileName = null;
                                    string sigFileName = null;
                                    string basePath = _configuration.GetSection("AppSettings:UploadsFolderPath").Value ?? "wwwroot/uploads";

                                    // Handle POD & Signature if present
                                    if (!string.IsNullOrEmpty(docket.DocumentBase64) || !string.IsNullOrEmpty(docket.SignatureBase64))
                                    {
                                        if (!string.IsNullOrEmpty(docket.DocumentBase64))
                                        {
                                            podFileName = $"{docket.DocketNo}.jpg";
                                            string podDir = Path.Combine(basePath, "POD");
                                            if (!Directory.Exists(podDir)) Directory.CreateDirectory(podDir);
                                            SaveCompressedImage(docket.DocumentBase64, Path.Combine(podDir, podFileName));
                                        }

                                        if (!string.IsNullOrEmpty(docket.SignatureBase64))
                                        {
                                            sigFileName = $"{docket.DocketNo}_sig.jpg";
                                            string sigDir = Path.Combine(basePath, "SIGNATURE");
                                            if (!Directory.Exists(sigDir)) Directory.CreateDirectory(sigDir);
                                            SaveCompressedImage(docket.SignatureBase64, Path.Combine(sigDir, sigFileName));
                                        }

                                        DynamicParameters podParam = new DynamicParameters();
                                        podParam.Add("@DocumentId", docket.DocketId, DbType.Int64);
                                        podParam.Add("@DocumentName", podFileName, DbType.String);
                                        podParam.Add("@SignatureName", sigFileName, DbType.String);
                                        podParam.Add("@EntryBy", request.UpdateBy ?? 0, DbType.Int64);
                                        podParam.Add("@CompanyId", request.CompanyId, DbType.Int32);
                                        podParam.Add("@LocationId", request.LocationId, DbType.Int64);
                                        DataBaseFactory.QuerySP<dynamic>("Usp_Docket_ScanPOD_Insert", podParam, "POD & Signature Insert");
                                    }

                                    // Handle Action Photo (Delivered / Partial / Undelivered)
                                    if (!string.IsNullOrEmpty(docket.ActionPhotoBase64))
                                    {
                                        try
                                        {
                                            string folderName = "DELIVERED_PHOTOS";
                                            if (docket.ActionPhotoType == "Partial" || docket.ActionPhotoType == "PartDelivery")
                                            {
                                                folderName = "PART_DELIVERY_PHOTOS";
                                            }
                                            else if (docket.ActionPhotoType == "Undelivered")
                                            {
                                                folderName = "UNDELIVERED_PHOTOS";
                                            }

                                            string statusPhotosDir = Path.Combine(basePath, folderName);
                                            if (!Directory.Exists(statusPhotosDir)) Directory.CreateDirectory(statusPhotosDir);

                                            string actionPhotoFileName = $"{docket.DocketNo}.jpg";
                                            string fullPath = Path.Combine(statusPhotosDir, actionPhotoFileName);
                                            SaveCompressedImage(docket.ActionPhotoBase64, fullPath);

                                            int statusId = 6; // default Delivered
                                            if (docket.ActionPhotoType == "Partial" || docket.ActionPhotoType == "PartDelivery") statusId = 7;
                                            else if (docket.ActionPhotoType == "Undelivered") statusId = 9;

                                            using (var conn = (System.Data.SqlClient.SqlConnection)DataBaseFactory.ConnString())
                                            {
                                                conn.Open();
                                                string trnQuery = @"
                                                    SELECT TOP 1 StatusTrnId 
                                                    FROM dbo.CL_Docket_Status 
                                                    WHERE DocketId = @DocketId AND StatusId = @StatusId 
                                                    ORDER BY StatusTrnId DESC";
                                                
                                                var statusTrnId = conn.Query<long?>(trnQuery, new { DocketId = docket.DocketId, StatusId = statusId }).FirstOrDefault();
                                                
                                                if (statusTrnId.HasValue)
                                                {
                                                    string insertQuery = @"
                                                        INSERT INTO dbo.CL_Docket_Status_Photos 
                                                            (StatusTrnId, DocketId, DocketNo, StatusId, PhotoType, FileName, EntryBy, EntryDate, CompanyId)
                                                        VALUES 
                                                            (@StatusTrnId, @DocketId, @DocketNo, @StatusId, @PhotoType, @FileName, @EntryBy, GETDATE(), @CompanyId)";
                                                    
                                                    conn.Execute(insertQuery, new {
                                                        StatusTrnId = statusTrnId.Value,
                                                        DocketId = docket.DocketId,
                                                        DocketNo = docket.DocketNo,
                                                        StatusId = statusId,
                                                        PhotoType = docket.ActionPhotoType,
                                                        FileName = actionPhotoFileName,
                                                        EntryBy = request.UpdateBy ?? 0,
                                                        CompanyId = request.CompanyId
                                                    });
                                                }
                                                else
                                                {
                                                    Console.WriteLine($"[ACTION_PHOTO_ERROR] Could not find status transition for DocketId {docket.DocketId}, StatusId {statusId}");
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"Action photo upload error for {docket.DocketNo}: {ex.Message}");
                                        }
                                    }
                                }
                                catch (Exception ex) { Console.WriteLine($"Upload error for {docket.DocketNo}: {ex.Message}"); }
                            }
                        }

                        return new ModelResponse { IsSuccess = true, StatusCode = 200, Message = "DRS closed/updated successfully.", Data = request };
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[DrsClose] Inner Error: {ex.Message}");
                        return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
                    }
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> GetDocketPartsAsync(long docketId)
        {
            try
            {
                return await Task.Run(() =>
                {
                    var param = new DynamicParameters();
                    param.Add("@DocketId", docketId, DbType.Int64);
                    var parts = DataBaseFactory.QuerySP<DrsPartDto>("Usp_Drs_GetDocketParts", param, "Get Docket Parts")?.ToList()
                                ?? new List<DrsPartDto>();
                    return new ModelResponse { IsSuccess = true, StatusCode = 200, Message = $"{parts.Count} part(s) found.", Data = parts };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<List<DrsReasonModel>> GetDrsReasonsAsync()
        {
            try
            {
                return await Task.Run(() =>
                {
                    return DataBaseFactory.QuerySP<DrsReasonModel>("Usp_Api_GetDrsReasons", null, "DRS Reasons").ToList();
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetDrsReasonsAsync] Error: {ex.Message}");
                return new List<DrsReasonModel>();
            }
        }
        public async Task<ModelResponse> GetSupportContactAsync(int companyId)
        {
            try
            {
                return await Task.Run(() =>
                {
                    var param = new DynamicParameters();
                    param.Add("@CompanyId", companyId, DbType.Int32);
                    var result = DataBaseFactory.QuerySP<SupportContactDto>("USP_GetSupportContact", param, "Get Support Contact");
                    var contact = result?.FirstOrDefault();

                    if (contact != null)
                    {
                        return new ModelResponse { IsSuccess = true, StatusCode = 200, Message = "Support contact fetched successfully.", Data = contact };
                    }

                    return new ModelResponse { IsSuccess = false, StatusCode = 404, Message = "Support contact not found." };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        private void SaveCompressedImage(string base64Data, string filePath)
        {
            if (string.IsNullOrEmpty(base64Data)) return;
            
            var prefix = "base64,";
            if (base64Data.Contains(prefix)) 
                base64Data = base64Data.Substring(base64Data.IndexOf(prefix) + prefix.Length);
            
            byte[] imageBytes = Convert.FromBase64String(base64Data);
            using (var image = Image.Load(imageBytes))
            {
                if (image.Width > 600 || image.Height > 600)
                    image.Mutate(x => x.Resize(new ResizeOptions { Size = new Size(600, 600), Mode = ResizeMode.Max }));

                int quality = 80;
                using (var ms = new MemoryStream())
                {
                    do { ms.SetLength(0); image.Save(ms, new JpegEncoder { Quality = quality }); quality -= 5; }
                    while (ms.Length > 39 * 1024 && quality >= 5);
                    File.WriteAllBytes(filePath, ms.ToArray());
                }
            }
        }

        public async Task<ModelResponse> GetLabelConfigAsync(long userId, int companyId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@UserId", userId);
                param.Add("@CompanyId", companyId);
                var config = DataBaseFactory.QuerySP<LabelConfigDto>("Usp_Api_GetLabelConfig", param, "Get Label Config")?.FirstOrDefault();

                return new ModelResponse { IsSuccess = true, StatusCode = 200, Data = config };
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> SaveLabelConfigAsync(SaveLabelConfigRequest request)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@UserId", request.UserId);
                param.Add("@CompanyId", request.CompanyId);
                param.Add("@LogoSpace", request.LogoSpace);
                param.Add("@BarcodeX", request.BarcodeX);
                param.Add("@BarcodeY", request.BarcodeY);
                param.Add("@BarcodeHeight", request.BarcodeHeight);
                param.Add("@BarcodeWidth", request.BarcodeWidth);
                param.Add("@BarcodeTextX", request.BarcodeTextX);
                param.Add("@BarcodeTextY", request.BarcodeTextY);
                param.Add("@DateX", request.DateX);
                param.Add("@DateY", request.DateY);
                param.Add("@PkgsX", request.PkgsX);
                param.Add("@PkgsY", request.PkgsY);
                param.Add("@ModeX", request.ModeX);
                param.Add("@ModeY", request.ModeY);
                param.Add("@CityOriginX", request.CityOriginX);
                param.Add("@CityOriginY", request.CityOriginY);
                param.Add("@CityDestX", request.CityDestX);
                param.Add("@CityDestY", request.CityDestY);
                param.Add("@CnorX", request.CnorX);
                param.Add("@CnorY", request.CnorY);
                param.Add("@CneeX", request.CneeX);
                param.Add("@CneeY", request.CneeY);
                param.Add("@BoxX", request.BoxX);
                param.Add("@BoxY", request.BoxY);
                param.Add("@BoxWidth", request.BoxWidth);
                param.Add("@BoxHeight", request.BoxHeight);
                param.Add("@GlobalX", request.GlobalX);
                param.Add("@GlobalY", request.GlobalY);
                param.Add("@FooterX", request.FooterX);
                param.Add("@FooterY", request.FooterY);
                param.Add("@FooterText", request.FooterText);

                DataBaseFactory.QuerySP("Usp_Api_SaveLabelConfig", param, "Save Label Config");
                return new ModelResponse { IsSuccess = true, StatusCode = 200, Message = "Configuration saved successfully." };
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> GetBarcodesByDocketNoAsync(string docketNo)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@DocketNo", docketNo);
                var result = await DataBaseFactory.QuerySPAsync<dynamic>("Usp_Api_GetBarcodesByDocketNo", param);
                return new ModelResponse { IsSuccess = true, StatusCode = 200, Data = result };
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> MarkBarcodeAsPrintedAsync(string barcode)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@BarCode", barcode);
                await DataBaseFactory.QuerySPAsync("Usp_Api_MarkBarcodeAsPrinted", param);
                return new ModelResponse { IsSuccess = true, StatusCode = 200, Message = "Status updated." };
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> GetPendingTripsheetsForScanningAsync(int userId, int companyId, int locationId, string documentType, string searchText = "")
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@UserId", userId);
                param.Add("@CompanyId", companyId);
                param.Add("@LocationId", locationId);
                param.Add("@DocumentType", documentType);
                param.Add("@SearchText", searchText);
                var result = await DataBaseFactory.QuerySPAsync<PendingScanningTripsheet>("Usp_Api_GetPendingTripsheetsForScanning", param);
                return new ModelResponse { IsSuccess = true, StatusCode = 200, Data = result?.ToList() ?? new List<PendingScanningTripsheet>() };
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> GetTripsheetBarcodesAsync(long documentId, string documentType)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@DocumentId", documentId);
                param.Add("@DocumentType", documentType);
                var result = await DataBaseFactory.QuerySPAsync<BarcodeScanItem>("Usp_Api_GetTripsheetBarcodes", param);
                return new ModelResponse 
                { 
                    IsSuccess = true, 
                    StatusCode = 200, 
                    Data = new BarcodeScanListResponse { Barcodes = result?.ToList() ?? new List<BarcodeScanItem>() } 
                };
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> SubmitTripsheetScanningAsync(BarcodeScanSubmitRequest request)
        {
            try
            {
                return await Task.Run(() =>
                {
                    var param = new DynamicParameters();
                    param.Add("@DocumentId", request.DocumentId);
                    param.Add("@DocumentType", request.DocumentType);
                    param.Add("@EntryBy", request.EntryBy);

                    var xml = $@"<Barcodes>{string.Join("", (request.ScannedBarcodes ?? new List<ScannedBarcodeDto>()).Select(b => $"<Item><BarCode>{b.BarCode}</BarCode><DocketId>{b.DocketId}</DocketId></Item>"))}</Barcodes>";
                    param.Add("@XmlBarcodes", xml, DbType.Xml);

                    var result = DataBaseFactory.QuerySP<dynamic>("Usp_Api_ScannedBarcode_Insert", param, "Submit Scanning");
                    var firstRow = result?.FirstOrDefault();

                    if (firstRow != null && (firstRow.IsSuccessfull == 1 || firstRow.isSuccessfull == 1))
                        return new ModelResponse { IsSuccess = true, StatusCode = 200, Message = firstRow.ErrorMessage ?? "Scanning submitted." };

                    return new ModelResponse { IsSuccess = false, StatusCode = 400, Message = firstRow?.ErrorMessage ?? "Failed to submit scanning." };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> DeleteHistoryStatusAsync(DeleteHistoryStatusRequest request)
        {
            try
            {
                return await Task.Run(() =>
                {
                    Console.WriteLine($"[Repository] DeleteHistoryStatus: DocketNo={request.DocketNo}, HistoryId={request.HistoryId}, UserId={request.UserId}");
                    var param = new DynamicParameters();
                    param.Add("@HistoryId", request.HistoryId);
                    param.Add("@UserId", request.UserId);
                    param.Add("@DocketNo", request.DocketNo);
                    var result = DataBaseFactory.QuerySP<dynamic>("Usp_Api_DeleteDocketHistoryStatus", param, "Delete History Status");
                    var row = result?.FirstOrDefault();
                    if (row != null && (row.IsSuccessfull == 1 || row.isSuccessfull == 1))
                        return new ModelResponse { IsSuccess = true, StatusCode = 200, Message = row.ErrorMessage ?? "Status removed." };
                    return new ModelResponse { IsSuccess = false, StatusCode = 400, Message = row?.ErrorMessage ?? "Failed to delete status." };
                });
            }
            catch (Exception ex) { return new ModelResponse { IsSuccess = false, Message = ex.Message }; }
        }

        public async Task<ModelResponse> DeletePodAsync(DeletePodRequest request)
        {
            try
            {
                return await Task.Run(() =>
                {
                    Console.WriteLine($"[Repository] DeletePod: PodId={request.PodId}, UserId={request.UserId}");
                    
                    // 1. Get filename and delete physical file first
                    try {
                        using var conn = (System.Data.SqlClient.SqlConnection)DataBaseFactory.ConnString();
                        string? fileName = conn.QueryFirstOrDefault<string>("SELECT DocumentName FROM CL_Pod WHERE PodId = @PodId", new { PodId = request.PodId });
                        if (!string.IsNullOrEmpty(fileName)) {
                            string basePath = _configuration?.GetSection("AppSettings")?["UploadsFolderPath"] ?? "wwwroot/uploads";
                            string filePath = Path.Combine(basePath, "POD", fileName);
                            if (System.IO.File.Exists(filePath)) {
                                System.IO.File.Delete(filePath);
                                Console.WriteLine($"[Repository] Deleted physical POD file: {filePath}");
                            }
                        }
                    } catch (Exception ex) { Console.WriteLine($"[Repository] Physical file delete error: {ex.Message}"); }

                    // 2. Delete from DB
                    var param = new DynamicParameters();
                    param.Add("@PodId", request.PodId);
                    param.Add("@UserId", request.UserId);
                    var result = DataBaseFactory.QuerySP<dynamic>("Usp_Api_DeleteDocketPOD", param, "Delete POD");
                    var row = result?.FirstOrDefault();
                    if (row != null && (row.IsSuccessfull == 1 || row.isSuccessfull == 1))
                        return new ModelResponse { IsSuccess = true, StatusCode = 200, Message = row.ErrorMessage ?? "POD deleted." };
                    return new ModelResponse { IsSuccess = false, StatusCode = 400, Message = row?.ErrorMessage ?? "Failed/Unauthorized deletion." };
                });
            }
            catch (Exception ex) { return new ModelResponse { IsSuccess = false, Message = ex.Message }; }
        }

        public async Task<ModelResponse> UpsertCbuCheckSheetAsync(CbuCheckSheetRequest request)
        {
            if (request == null) return new ModelResponse { IsSuccess = false, StatusCode = 400, Message = "Invalid request data." };
            
            try
            {
                return await Task.Run(() =>
                {
                    string photoFileName = null;
                    if (!string.IsNullOrEmpty(request.PhotoBase64))
                    {
                        try
                        {
                            string basePath = _configuration?.GetSection("AppSettings")?["UploadsFolderPath"] ?? "wwwroot/uploads";
                            string photoDir = Path.Combine(basePath, "CBU_PHOTOS");
                            if (!Directory.Exists(photoDir)) Directory.CreateDirectory(photoDir);
                            
                            photoFileName = $"{request.BarcodeNo}.jpg";
                            SaveCompressedImage(request.PhotoBase64, Path.Combine(photoDir, photoFileName));
                        }
                        catch (Exception ex) { /* Log error */ }
                    }

                    var param = new DynamicParameters();
                    param.Add("@DocumentId", request.DocumentId);
                    param.Add("@BarcodeNo", request.BarcodeNo);
                    param.Add("@ModelVariant", request.ModelVariant);
                    param.Add("@ModelColor", request.ModelColor);
                    param.Add("@ChassisNoMatch", request.ChassisNoMatch);
                    param.Add("@ChassisNoRemark", request.ChassisNoRemark);
                    param.Add("@EngineNoMatch", request.EngineNoMatch);
                    param.Add("@EngineNoRemark", request.EngineNoRemark);
                    param.Add("@MfgDate", request.MfgDate);
                    param.Add("@OdometerReading", request.OdometerReading);

                    // Section 2: Physical Condition
                    param.Add("@HasScratches", request.HasScratches);
                    param.Add("@ScratchesRemark", request.ScratchesRemark);
                    param.Add("@HasDents", request.HasDents);
                    param.Add("@DentsRemark", request.DentsRemark);
                    param.Add("@HasBrokenParts", request.HasBrokenParts);
                    param.Add("@BrokenPartsRemark", request.BrokenPartsRemark);
                    param.Add("@HasPaintDamage", request.HasPaintDamage);
                    param.Add("@PaintDamageRemark", request.PaintDamageRemark);
                    param.Add("@HasSeatIssues", request.HasSeatIssues);
                    param.Add("@SeatIssuesRemark", request.SeatIssuesRemark);
                    param.Add("@HasRust", request.HasRust);
                    param.Add("@RustRemark", request.RustRemark);
                    param.Add("@HasOilLeakage", request.HasOilLeakage);
                    param.Add("@OilLeakageRemark", request.OilLeakageRemark);
                    param.Add("@ConditionRemarks", request.ConditionRemarks);

                    param.Add("@HasHorn", request.HasHorn);
                    param.Add("@HornRemark", request.HornRemark);
                    param.Add("@HasLights", request.HasLights);
                    param.Add("@LightsRemark", request.LightsRemark);
                    param.Add("@HasProtectiveCovers", request.HasProtectiveCovers);
                    param.Add("@ProtectiveCoversRemark", request.ProtectiveCoversRemark);
                    param.Add("@HasMissingPackaging", request.HasMissingPackaging);
                    param.Add("@MissingPackagingRemark", request.MissingPackagingRemark);
                    param.Add("@HasTyrePressure", request.HasTyrePressure);
                    param.Add("@TyrePressureRemark", request.TyrePressureRemark);
                    param.Add("@HasTyreConditionCuts", request.HasTyreConditionCuts);
                    param.Add("@TyreConditionCutsRemark", request.TyreConditionCutsRemark);
                    param.Add("@HasSareeGuardLegGuard", request.HasSareeGuardLegGuard);
                    param.Add("@SareeGuardLegGuardRemark", request.SareeGuardLegGuardRemark);

                    // Section 3: Accessories
                    param.Add("@HasMirrors", request.HasMirrors);
                    param.Add("@MirrorsRemark", request.MirrorsRemark);
                    param.Add("@HasToolKit", request.HasToolKit);
                    param.Add("@ToolKitRemark", request.ToolKitRemark);
                    param.Add("@HasOwnerManual", request.HasOwnerManual);
                    param.Add("@OwnerManualRemark", request.OwnerManualRemark);
                    param.Add("@HasSpareKey", request.HasSpareKey);
                    param.Add("@SpareKeyRemark", request.SpareKeyRemark);
                    param.Add("@HasPlateBracket", request.HasPlateBracket);
                    param.Add("@PlateBracketRemark", request.PlateBracketRemark);
                    param.Add("@HasIndicators", request.HasIndicators);
                    param.Add("@IndicatorsRemark", request.IndicatorsRemark);

                    // Section 4: Documentation
                    param.Add("@HasInvoice", request.HasInvoice);
                    param.Add("@InvoiceRemark", request.InvoiceRemark);
                    param.Add("@HasEwayBill", request.HasEwayBill);
                    param.Add("@EwayBillRemark", request.EwayBillRemark);
                    param.Add("@HasDespatchList", request.HasDespatchList);
                    param.Add("@DespatchListRemark", request.DespatchListRemark);
                    param.Add("@HasPdiClearance", request.HasPdiClearance);
                    param.Add("@PdiClearanceRemark", request.PdiClearanceRemark);

                    // Confirmation & Meta
                    param.Add("@DamageRecorded", request.DamageRecorded);
                    param.Add("@DamageDetails", request.DamageDetails);
                    param.Add("@PhotoPath", photoFileName);
                    param.Add("@UserId", request.UserId);

                    var result = DataBaseFactory.QuerySP<dynamic>("Usp_Api_UpsertCbuCheckSheet", param, "CBU Check Sheet Upsert");
                    var row = result?.FirstOrDefault();

                    if (row != null && (row.IsSuccessfull == 1 || row.isSuccessfull == 1))
                        return new ModelResponse { IsSuccess = true, StatusCode = 200, Message = row.ErrorMessage ?? "Check sheet saved successfully." };
                    
                    return new ModelResponse { IsSuccess = false, StatusCode = 400, Message = row?.ErrorMessage ?? "Failed to save check sheet." };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> GetCbuCheckSheetAsync(long documentId, string barcodeNo)
        {
            try
            {
                return await Task.Run(() =>
                {
                    var param = new DynamicParameters();
                    param.Add("@DocumentId", documentId);
                    param.Add("@BarcodeNo", barcodeNo);
                    
                    var result = DataBaseFactory.QuerySP<dynamic>("Usp_Api_GetCbuCheckSheet", param, "Get CBU Check Sheet");
                    var row = result?.FirstOrDefault();

                    if (row != null)
                    {
                        var data = (IDictionary<string, object>)row;
                        // Use the existing POD base URL logic but point to CBU_PHOTOS
                        string photoBaseUrl = _configuration?.GetSection("AppSettings")?["PodBaseUrl"]?.ToString().Replace("/pod-images/", "/cbu-photos/") ?? "";
                        if (data.ContainsKey("PhotoPath") && data["PhotoPath"] != null)
                        {
                            data["PhotoUrl"] = photoBaseUrl + data["PhotoPath"].ToString();
                        }

                        if (data.ContainsKey("ConditionRemarks"))
                        {
                            data["ConditionRemarks"] = data["ConditionRemarks"]?.ToString() ?? "";
                        }
                        
                        return new ModelResponse { IsSuccess = true, StatusCode = 200, Data = data };
                    }
                    return new ModelResponse { IsSuccess = false, StatusCode = 404, Message = "Check sheet not found." };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }

        public async Task<ModelResponse> GetMenuAccessV2Async(int userId, int companyId)
        {
            try
            {
                return await Task.Run(() =>
                {
                    var param = new DynamicParameters();
                    param.Add("@UserId", userId, DbType.Int32);
                    param.Add("@CompanyId", companyId, DbType.Int32);

                    var menuAccess = DataBaseFactory.QuerySP<MenuAccessDto>(
                        "Usp_Api_GetMenuAccess_v2", param, "Get Menu Access V2").ToList();

                    return new ModelResponse
                    {
                        IsSuccess = true,
                        StatusCode = 200,
                        Message = "Menu access v2 fetched successfully",
                        Data = menuAccess
                    };
                });
            }
            catch (Exception ex)
            {
                return new ModelResponse { IsSuccess = false, StatusCode = 500, Message = ex.Message };
            }
        }
    }
}


