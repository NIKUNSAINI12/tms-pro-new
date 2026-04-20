using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IPartRepository
    {
        Task<InsertResult> CreateAsync(MasterPart masterPart);
        Task<Result> UpdateAsync(MasterPart masterPart);
        Task<ResultById<MasterPart>> GetByIdAsync(string PartId);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);




    }
}
