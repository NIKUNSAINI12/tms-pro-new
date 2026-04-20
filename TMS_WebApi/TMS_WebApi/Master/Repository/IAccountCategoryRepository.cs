using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IAccountCategoryRepository
    {
        Task<InsertResult> CreateAsync(MasterAccountCategory accountCategory);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<MasterAccountCategory>> GetByIdAsync(short AccountCategoryId);
        Task<Result> UpdateAsync(MasterAccountCategory accountCategory);
        
    }
}
