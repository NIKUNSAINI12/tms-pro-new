using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IAssetRepository
    {
        Task<InsertResult> Create(MasterAsset masterAsset);
        Task<ResultList<dynamic>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
        DateTime? endDate = null);
        Task<ResultById<MasterAsset>> GetById(short assetId);
        Task<Result> Update(MasterAsset masterAsset);
    }
}
