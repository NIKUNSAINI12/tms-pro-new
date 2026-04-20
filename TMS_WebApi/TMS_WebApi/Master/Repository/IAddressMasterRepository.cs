using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public interface IAddressMasterRepository
    {
        Task<InsertResult> CreateAsync(AddressMasterMst addressMaster);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
       DateTime? endDate = null);
        Task<ResultById<AddressMasterMst>> GetByIdAsync(string AddressId);

        Task<Result> UpdateAsync(AddressMasterMst addressMaster);

    }
}
