using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IGstRepository
    {

        Task<InsertResult> CreateAsync(GstRegistration gstRegistration);
        Task<ResultList<dynamic>> GetAllByOwnerIdAsync(byte ownerType, long ownerId, string searchText = null, int pageNumber = 1, int pageSize = 10);
        //Task<ResultById<GstRegistration>> GetByIdAsync(long gstId);
        Task<ResultById<dynamic>> GetByIdAsync(long gstId);
        Task<InsertResult> UpdateAsync(GstRegistration gstRegistration);
        Task<ResultList<dynamic>> GetAutoCompleteCompanyList(string CompanyCode);
        Task<Result> ValidateGSTStateAsync(long gstId, long ownerId, long stateId, byte ownerType);
        Task<ResultList<dynamic>> GetAutoCompleteCityNameListByStateId(
             short StateId,
             string CityName);

        AutoCompleteResult IsCityNameExist(string cityName);

    

    }
}
