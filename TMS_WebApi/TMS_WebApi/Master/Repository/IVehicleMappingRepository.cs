using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IVehicleMappingRepository
    {
         Task<ResultList<MasterUserVehicleMapping>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10);
         Task<ResultById<IEnumerable<dynamic>>> GetById(int userId);
         Task<Result> Update(MasterUserVehicleMapping masterUserVehicleMapping);
    }
}
