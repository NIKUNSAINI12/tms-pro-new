using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IJobOrderTaskTypeRepository
    {
        Task<InsertResult> CreateAsync(MasterJobOrderTaskType jobOrderTaskTypeMaster);
        //Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
DateTime? endDate = null);
        Task<ResultById<MasterJobOrderTaskType>> GetByIdAsync(string TaskTypeId);
        Task<Result> UpdateAsync(MasterJobOrderTaskType jobOrderTaskTypeMaster);



    }
}
