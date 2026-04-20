using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ISupplierRepository
    {
        Task<ResultList<MasterSupplier>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<MasterSupplier>> GetById(byte id);
        Task<InsertResult> Insert(MasterSupplier objMasterSupplier);
        Task<Result> Update(MasterSupplier objMasterSupplier);
    }
}
