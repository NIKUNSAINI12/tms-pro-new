using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IZoneRepository
    {
        Task<InsertResult> Create(MasterZone masterZone);
        Task<ResultList<MasterZone>> GetAll(string? searchText, long? companyId, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
DateTime? endDate = null);
        Task<ResultById<MasterZone>> GetById(byte zoneId);
        Task<Result> Update(MasterZone masterZone);
    }
}
