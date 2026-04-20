using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IRouteRepository
    {
        Task<InsertResult> CreateAsync(MasterRoute route);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1,
         int pageSize = 10,
         DateTime? startDate = null,
         DateTime? endDate = null, long? companyId = null);
        Task<ResultById<MasterRoute>> GetByIdAsync(short RouteId);
        Task<Result> UpdateAsync(MasterRoute route);
    }
}
