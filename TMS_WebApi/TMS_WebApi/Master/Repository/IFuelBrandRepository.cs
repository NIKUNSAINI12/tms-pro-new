using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IFuelBrandRepository
    {
        Task<InsertResult> Create(MasterFuelBrand masterFuelBrand);
        //Task<ResultList<MasterFuelBrand>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultList<MasterFuelBrand>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10,
            DateTime? startDate = null,
     DateTime? endDate = null);
        Task<ResultById<MasterFuelBrand>> GetById(byte fuelBrandId);
        Task<Result> Update(MasterFuelBrand masterFuelBrand);
    }
}
