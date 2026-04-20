using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IDriverRepository
    {
        Task<InsertResult> CreateAsync(MasterDriver masterDriver);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null, DateTime? endDate = null,long? companyId=null);
        Task<Result<MasterDriver>> GetByIdAsync(short driverId);
        Task<InsertResult> UpdateAsync(MasterDriver masterDriver);
        Task<InsertResult> DocumentInsertAsync(DriverDocument driverDocument);
        Task<short> DocumentUpdateAsync(DriverDocument driverDocument);
        Task<AutoCompleteResult> IsDriverNameExistByLocationAsync(string driverName, long locationId);
        Task<AutoCompleteResult> IsDriverCodeExistByLocationAsync(string driverCode, long locationId);
        Task<IEnumerable<AutoCompleteResult>> GetAutoCompleteDriverListByLocationAsync(string driverName, long locationId);
        Task<IEnumerable<AutoCompleteResult>> GetAutoCompleteDriverCodeListByLocationAsync(string driverName, long locationId);
        Task<MasterDriver> GetDriverDetailByVehicleIdAsync(long locationId, short vehicleId);
        Task<IEnumerable<AutoCompleteResult>> GetLocationListByDriverIdAsync(int driverId);
        Task<IEnumerable<AutoCompleteResult>> GetDriverListByLocationAsync(long locationId);
        Task<IEnumerable<AutoCompleteResult>> GetDriverListByTripSheetRuleAsync(long locationId, short? vehicleId);
      
        
        Task<IEnumerable<AutoCompleteResult>> GetAutoCompleteDriverListAsync(string driverName);
        Task<AutoCompleteResult> IsDriverNameExistAsync(string driverName);

        AutoCompleteResult IsLocationCodeExist(string locationCode);
        Task<ResultList<dynamic>> GetAutoCompleteCityList(string cityName);

    }
}
