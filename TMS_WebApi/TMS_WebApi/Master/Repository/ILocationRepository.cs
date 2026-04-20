using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ILocationRepository
    {
        Task<InsertResult> Create(MasterLocation masterLocation);
        Task<ResultList<MasterLocation>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
     DateTime? endDate = null, long? loginCompanyId = null);
        Task<ResultById<MasterLocation>> GetById(short LocationId);
        Task<InsertResult> Update(MasterLocation masterLocation);

    }
}
