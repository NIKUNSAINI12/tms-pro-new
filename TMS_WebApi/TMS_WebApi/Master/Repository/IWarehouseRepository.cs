using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using System.Threading.Tasks;

namespace TMSWebAPI.Repository
{
    public interface IWarehouseRepository
    {
        //Task<ResultList<MasterWarehouse>> GetAllAsync();
        Task<ResultList<MasterWarehouse>>GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)


;        Task<ResultById<MasterWarehouse>> GetByIdAsync(short id);
        Task<InsertResult> InsertAsync(MasterWarehouse objMasterWarehouse);
        Task<Result> UpdateAsync(MasterWarehouse objMasterWarehouse);
    }
}