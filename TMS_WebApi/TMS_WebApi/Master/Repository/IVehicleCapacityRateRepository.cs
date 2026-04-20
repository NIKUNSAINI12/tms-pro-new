using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public interface IVehicleCapacityRateRepository
    {
        Task<ResultList<MasterVehicleCapacityRate>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<MasterVehicleCapacityRate>> GetByIdAsync(short id);
        Task<InsertResult> InsertAsync(MasterVehicleCapacityRate objMasterVehicleCapacityRate);
    }
}
