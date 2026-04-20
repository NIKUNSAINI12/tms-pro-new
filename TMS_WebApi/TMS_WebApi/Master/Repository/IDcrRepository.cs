using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface IDcrRepository
    {
        Task<InsertResult> DumtcoDcrInsertAsync(List<MasterDcr> objMasterDcr);
        Task<ResultById<MasterDcr>> GetDetailByDocumentTypeIdAndDocumentNumber(byte documentTypeId, string seriesFrom);
        Task<InsertResult> SplitAsync(MasterDcr objMasterDcr);
        Task<InsertResult> ReallocateAsync(MasterDcr objMasterDcr);
        Task<ResultById<List<DcrManagementHistory>>> GetManagementHistoryByDocumentTypeIdAndDocumentNumber(
           byte documentTypeId,
           string seriesFrom);
    }
}
