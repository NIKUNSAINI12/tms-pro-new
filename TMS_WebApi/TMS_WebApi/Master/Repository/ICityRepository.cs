using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ICityRepository
    {

        Task<InsertResult> Create(MasterCity masterCity);
        Task<ResultList<dynamic>> GetAll(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
  DateTime? endDate = null);
        Task<ResultById<MasterCity>> GetById(string CityId);
        Task<Result> Update(MasterCity masterCity);
    }

}
