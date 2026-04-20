using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IConsignorConsigneeRepository
    {
        Task<ResultList<MasterConsignorConsigneeMapping>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<MasterConsignorConsigneeMapping>> GetById(short mappingId);
        Task<InsertResult> Insert(MasterConsignorConsigneeMapping objMapping);
        Task<Result> Update(MasterConsignorConsigneeMapping objMapping);
    }
}
