using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IJobOrderWorkGroupRepository
    { 
        Task<InsertResult> CreateAsync(MasterJobOrderWorkGroup workGroupMaster);
        //Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
DateTime? endDate = null);
        Task<ResultById<MasterJobOrderWorkGroup>> GetByIdAsync(string WorkGroupId);
        Task<Result> UpdateAsync(MasterJobOrderWorkGroup workGroupMaster);


    }
}
