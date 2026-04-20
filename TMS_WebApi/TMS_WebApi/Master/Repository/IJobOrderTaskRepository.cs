using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IJobOrderTaskRepository
    {
        Task<InsertResult> Create(MasterJobOrderTask masterJobOrderTask);
        //Task<ResultList<MasterJobOrderTask>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultList<MasterJobOrderTask>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10,
             DateTime? startDate = null,
      DateTime? endDate = null);
        Task<ResultById<MasterJobOrderTask>> GetById(short taskId);
        Task<Result> Update(MasterJobOrderTask masterJobOrderTask);
    }
}
