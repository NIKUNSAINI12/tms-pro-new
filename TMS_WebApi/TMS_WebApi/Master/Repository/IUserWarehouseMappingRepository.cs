
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public interface IUserWarehouseMappingRepository
    {
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<List<UserWarehouseInfo>>> GetByIdAsync(short UserId);
        Task<UpdateResult> UpdateAsync(MasterUserWarehouseMapping userWarehouseMapping);
    }
}