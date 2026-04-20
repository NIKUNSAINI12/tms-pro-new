// IVehicleRepository.cs
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public interface IVehicleRepository
    {
        Task<InsertResult> CreateAsync(MasterVehicle vehicleMaster);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
       DateTime? endDate = null, long? companyId = null);
        //Task<(ResultById<VehicleMasterMst> MasterData, ResultById<VehicleMasterDetail> DetailData)> GetByIdAsync(short VehicleId);
        Task<ResultById<MasterVehicle>> GetByIdAsync(short VehicleId);
        Task<Result> UpdateAsync(MasterVehicle vehicleMaster);
        Task<Result<bool>> IsVehicleNoAvailableAsync(string vehicleNo, short ?vehicleId);


        Task<ResultList<dynamic>> GetAutoCompleteVehicleList(string vehicleNo,long? companyId);
        AutoCompleteResult IsVehicleNoExist(string vehicleNo);
    }
}