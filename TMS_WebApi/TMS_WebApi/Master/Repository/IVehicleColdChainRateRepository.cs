using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IVehicleColdChainRateRepository
    {
        Task<InsertResult> InsertUpdateAsync(MasterVehicleColdChainRate masterVehicleColdChainRate);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<MasterVehicleColdChainRate>> GetByIdAsync(string VehicleId);


    }
}
