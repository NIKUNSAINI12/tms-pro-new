using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public interface IAddressRepository
    {
        Task<InsertResult> CreateAsync(MasterAddressMst addressMaster);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
      DateTime? endDate = null);
        Task<ResultById<MasterAddressMst>> GetByIdAsync(string AddressId);

         Task<InsertResult> UpdateAsync(MasterAddressMst addressMaster);

    }
}
