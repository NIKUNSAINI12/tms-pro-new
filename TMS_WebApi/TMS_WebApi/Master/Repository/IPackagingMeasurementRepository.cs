using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IPackagingMeasurementRepository
    {
        Task<InsertResult> CreateAsync(MasterPackagingMeasurement packagingMeasurement);
        Task<ResultById<MasterPackagingMeasurement>> GetByIdAsync(string packagingMeasurementId);
        Task<ResultList<MasterPackagingMeasurement>> GetAllAsync(string searchText, int pageNumber, int pageSize);
        Task<Result> UpdateAsync(MasterPackagingMeasurement packagingMeasurement);





    }
}
