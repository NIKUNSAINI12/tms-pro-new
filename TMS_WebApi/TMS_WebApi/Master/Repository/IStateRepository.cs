using DocumentFormat.OpenXml.Office2010.Word;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IStateRepository
    {

        Task<InsertResult> Create(MasterState masterState);
        Task<ResultList<dynamic>> GetAll(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
      DateTime? endDate = null);
        Task<ResultById<MasterState>> GetById(string stateId);
        Task<Result> Update(MasterState masterState);

        CheckIsState CheckIsStateOrUnionTerritory(short stateId);


    }
}
