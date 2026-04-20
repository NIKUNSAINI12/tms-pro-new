using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IHsnRepository
    {
        Task<ResultList<MasterHsn>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10);

        Task<ResultById<MasterHsn>> GetById(byte id);

        Task<InsertResult> Insert(MasterHsn objMasterHsn);

        Task<InsertResult> Update(MasterHsn objMasterHsn);
    }
}
