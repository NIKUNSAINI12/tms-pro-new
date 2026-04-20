using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ICustomerAddressRepository
    {
        Task<Result> SaveMappingAsync(MasterCustomerAddressMapping customerAddressMapping);
        //Task<ResultList<dynamic>> GetAllAsync(string searchText = null, int pageNumber = 1, int pageSize = 10);
        //Task<ResultById<dynamic>> GetMappingByCustomerIdCityIdAsync(short customerId, short cityId);
        Task<ResultById<dynamic>> GetMappingByCustomerIdCityIdAsync(short customerId, short StateId);

        Task<ResultList<dynamic>> GetAllAsync(string? searchTerm = null, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null, DateTime? endDate = null);

    }

}

