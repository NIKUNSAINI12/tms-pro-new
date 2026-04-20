using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public interface IFuelSurchargeRevisionRepository
    {
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<dynamic>> GetByIdAsync(short id);
        Task<InsertResult> InsertAsync(FuelSurchargeRevision objFuelSurchargeRevision);
        Task<Result> UpdateAsync(FuelSurchargeRevision objFuelSurchargeRevision);
    }
}