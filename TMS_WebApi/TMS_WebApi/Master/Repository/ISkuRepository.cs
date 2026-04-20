using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ISkuRepository
    {
        Task<InsertResult> Create(MasterSku masterSku);
        Task<ResultList<MasterSku>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<MasterSku>> GetById(int skuId);
        Task<Result> Update(MasterSku masterSku);

    }
}
