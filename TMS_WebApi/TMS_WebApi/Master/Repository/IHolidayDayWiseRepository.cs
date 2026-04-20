using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public interface IHolidayDayWiseRepository
    {
        Task<ResultList<MasterGenerals>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);
        Task<InsertResult> InsertAsync(MasterHolidayDayWise objMasterHolidayDayWise);

    }
}
