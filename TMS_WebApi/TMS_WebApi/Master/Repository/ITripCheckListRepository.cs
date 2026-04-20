using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ITripCheckListRepository
    {
        Task<InsertResult> Create(MasterTripCheckList masterTripCheckList);
        Task<ResultList<MasterTripCheckList>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<MasterTripCheckList>> GetById(byte checkListId);
        Task<Result> Update(MasterTripCheckList masterTripCheckList);
    }
}
