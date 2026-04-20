using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IPincodeRepository
    {
        //Task<ResultList<MasterPincode>> GetAll(string? searchText, string? cityId, string? pinCode, int pageIndex, int pageSize, DateTime? startDate = null,
        //DateTime? endDate = null);      
        Task<ResultList<MasterPincode>> GetAll(string? searchText, string? cityId,
            string? pinCode, int pageIndex, int pageSize, DateTime? startDate = null,
        DateTime? endDate = null);
        Task<ResultById<MasterPincode>> GetById(int pincodeId);
        Task<InsertResult> Insert(MasterPincode masterPincode);
        Task<InsertResult> Update(MasterPincode masterPincode);
    }
}
