using TMSWebAPI.Models;


namespace TMSWebAPI.Master.Repository
{
    public interface IAccountGroupRepository
    {
        Task<InsertResult> CreateAsync(MasterAccountGroup accountGroup);

        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
         DateTime? endDate = null);
        Task<ResultById<MasterAccountGroup>> GetByIdAsync(short AccountGroupId);
        Task<Result> UpdateAsync(MasterAccountGroup accountGroup);
    }
}
