using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IAccountRepository
    {

        Task<InsertResult> CreateAsync(MasterAccount account);
        Task<ResultList<dynamic>> GetAll(
          string? searchText,
          int pageNumber = 1,
          int pageSize = 10,
          DateTime? startDate = null,
          DateTime? endDate = null);
        Task<ResultById<MasterAccount>> GetByIdAsync(string AccountId);
        Task<Result> UpdateAsync(MasterAccount account);

        Task<IEnumerable<ChartOfAccount>> GetChartOfAccountAsync();
    }
}
