using System.Collections.Generic;
using System.Threading.Tasks;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ITmsReactAppRepository
    {
        Task<ModelResponse> GetPendingDeliveriesAsync(long driverId);
        Task<ModelResponse> GetDeliveryDocketsAsync(int userId, string statusFilter, string searchText = "", int pageNumber = 1, int pageSize = 20, string consigneeFilter = "", string routeFilter = "");
        Task<ModelResponse> GetAllDocketsAsync(int userId, string statusFilter, string searchText = "", int pageNumber = 1, int pageSize = 20, string consigneeFilter = "", string routeFilter = "");
        Task<ModelResponse> MarkAsDeliveredAsync(MarkDeliveredRequest request);
        Task<ModelResponse> GetDocketStatusAsync(string docketNo);
        Task<ModelResponse> UpdateDocketStatusAsync(UpdateDocketStatusRequest request);
        Task<List<TmsStatusModel>> GetDocketStatusesAsync(); // Fetches from CL_Master_General where CodeTypeId=77

        // New Endpoints for Standalone Scan POD Flow
        Task<ModelResponse> GetDocketDetailsByNoAsync(string docketNo);

        // New Endpoints for Quick Docket Entry
        Task<List<LocationDto>> SearchLocationsAsync(string searchText);
        Task<List<CustomerDto>> SearchCustomersAsync(string searchText);
        Task<List<PincodeDto>> SearchPincodesAsync(string searchText);
        Task<List<CityDto>> SearchCitiesAsync(string searchText);
        Task<CityDto> GetCityByPincodeAsync(string pincode);
        Task<IEnumerable<dynamic>> GetServicesAsync();
        Task<ModelResponse> ValidateManualDocketNoAsync(string docketNo, short locationId, byte companyId);
        Task<ModelResponse> CreateQuickDocketAsync(QuickDocketRequest request);

        // Dashboard
        Task<ModelResponse> GetDashboardStatsAsync(int userId, int companyId, DateTime? fromDate = null, DateTime? toDate = null);

        // Update Docket
        Task<ModelResponse> GetUpdateDocketListAsync(int userId, string statusFilter, string searchText = "", int pageNumber = 1, int pageSize = 20, string consigneeFilter = "", string routeFilter = "");
        Task<ModelResponse> UpdateDocketAsync(UpdateDocketRequest request);

        // Dedicated DRS Flow
        Task<ModelResponse> GetDrsListAsync(int userId, DateTime fromDate, DateTime toDate, string drsNos, short locationId, byte companyId);
        Task<ModelResponse> GetDrsDocketListByIdAsync(int userId, long drsId, short locationId, byte companyId);
        Task<ModelResponse> CloseDrsAsync(DrsCloseRequestDto request);
        Task<ModelResponse> GetDocketPartsAsync(long docketId);
        Task<List<DrsReasonModel>> GetDrsReasonsAsync();
        Task<ModelResponse> GetSupportContactAsync(int companyId);
        
        // Label Configuration
        Task<ModelResponse> GetLabelConfigAsync(long userId, int companyId);
        Task<ModelResponse> SaveLabelConfigAsync(SaveLabelConfigRequest request);

        // Labels & Barcodes
        Task<ModelResponse> GetBarcodesByDocketNoAsync(string docketNo);
        Task<ModelResponse> MarkBarcodeAsPrintedAsync(string barcode);

        // New Scanning Logic
        Task<ModelResponse> GetPendingTripsheetsForScanningAsync(int userId, int companyId, int locationId, string documentType, string searchText = "");
        Task<ModelResponse> GetTripsheetBarcodesAsync(long documentId, string documentType);
        Task<ModelResponse> SubmitTripsheetScanningAsync(BarcodeScanSubmitRequest request);

        // Deletion Endpoints
        Task<ModelResponse> DeleteHistoryStatusAsync(DeleteHistoryStatusRequest request);
        Task<ModelResponse> DeletePodAsync(DeletePodRequest request);

        // CBU Check Sheet
        Task<ModelResponse> UpsertCbuCheckSheetAsync(CbuCheckSheetRequest request);
        Task<ModelResponse> GetCbuCheckSheetAsync(long documentId, string barcodeNo);
        Task<ModelResponse> GetMenuAccessV2Async(int userId, int companyId);
    }
}
