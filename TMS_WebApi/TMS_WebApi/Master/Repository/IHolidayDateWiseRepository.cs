using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IHolidayDateWiseRepository
    {
        Task<InsertResult> Create(MasterHolidayDateWise masterHoliday);
        Task<ResultList<MasterHolidayDateWise>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<MasterHolidayDateWise>> GetById(short holidayId);
        Task<Result> Update(MasterHolidayDateWise masterHoliday);
    }
}
